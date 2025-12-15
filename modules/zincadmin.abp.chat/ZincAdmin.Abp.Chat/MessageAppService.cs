using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;
using ZincAdmin.Abp.Chat.Dtos;
using ZincAdmin.Abp.Chat.Entities;
using ZincAdmin.Abp.Chat.Hubs;

namespace ZincAdmin.Abp.Chat;

[Authorize]
public class MessageAppService : ChatAppService, IMessageAppService
{
    private readonly IRepository<Message, Guid> _messageRepository;
    private readonly IUserLookupService<IUser> _userLookupService;
    private readonly IHubContext<ChatHub> _chatHubContext;

    public MessageAppService(
        IRepository<Message, Guid> messageRepository,
        IUserLookupService<IUser> userLookupService,
        IHubContext<ChatHub> chatHubContext)
    {
        _messageRepository = messageRepository;
        _userLookupService = userLookupService;
        _chatHubContext = chatHubContext;
    }

    public async Task<MessageDto> SendMessageAsync(SendMessageInput input)
    {
        var senderId = CurrentUser.GetId();
        var message = new Message(GuidGenerator.Create(), senderId, input.ReceiverId, input.Content);
        
        await _messageRepository.InsertAsync(message);
        
        var dto = ObjectMapper.Map<Message, MessageDto>(message);
        
        var sender = await _userLookupService.FindByIdAsync(senderId);
        if (sender != null)
        {
            dto.SenderName = sender.Name;
        }

        await _chatHubContext.Clients.User(input.ReceiverId.ToString()).SendAsync("ReceiveMessage", dto);
        
        return dto;
    }

    public async Task<PagedResultDto<MessageDto>> GetMessagesAsync(GetMessagesInput input)
    {
        var currentUserId = CurrentUser.GetId();
        
        var query = await _messageRepository.GetQueryableAsync();
        
        if (input.TargetUserId.HasValue)
        {
            query = query.Where(m => (m.SenderId == currentUserId && m.ReceiverId == input.TargetUserId) ||
                                     (m.SenderId == input.TargetUserId && m.ReceiverId == currentUserId));
        }
        
        var totalCount = await AsyncExecuter.CountAsync(query);
        
        var messages = await AsyncExecuter.ToListAsync(
            query.OrderByDescending(m => m.CreationTime)
                 .PageBy(input));
                 
        var dtos = ObjectMapper.Map<List<Message>, List<MessageDto>>(messages);
        
        // In a real scenario, we should cache users or use a bulk lookup if available.
        foreach (var dto in dtos)
        {
             var user = await _userLookupService.FindByIdAsync(dto.SenderId);
             if (user != null)
             {
                 dto.SenderName = user.Name;
             }
        }
        
        return new PagedResultDto<MessageDto>(totalCount, dtos);
    }

    public async Task MarkAsReadAsync(MarkAsReadInput input)
    {
        var currentUserId = CurrentUser.GetId();
        
        var query = await _messageRepository.GetQueryableAsync();
        
        var messages = await AsyncExecuter.ToListAsync(
            query.Where(m => m.ReceiverId == currentUserId && 
                             m.SenderId == input.SenderId && 
                             !m.IsRead));

        if (messages.Any())
        {
            foreach (var message in messages)
            {
                message.IsRead = true;
                message.ReadTime = Clock.Now;
            }
            
            await _messageRepository.UpdateManyAsync(messages);
            
            await _chatHubContext.Clients.User(input.SenderId.ToString()).SendAsync("MessagesRead", new 
            {
                ReaderId = currentUserId,
                ReadTime = Clock.Now
            });
        }
    }

    public async Task<int> GetTotalUnreadMessageCountAsync()
    {
        var currentUserId = CurrentUser.GetId();
        var query = await _messageRepository.GetQueryableAsync();
        
        return await AsyncExecuter.CountAsync(
            query.Where(m => m.ReceiverId == currentUserId && !m.IsRead)
        );
    }
}
