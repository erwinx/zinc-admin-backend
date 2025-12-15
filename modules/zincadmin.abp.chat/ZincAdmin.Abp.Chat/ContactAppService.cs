using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using ZincAdmin.Abp.Chat.Dtos;
using ZincAdmin.Abp.Chat.Entities;

namespace ZincAdmin.Abp.Chat;

[Authorize]
public class ContactAppService : ChatAppService, IContactAppService
{
    private readonly IRepository<ChatUser, Guid> _chatUserRepository;
    private readonly IRepository<Message, Guid> _messageRepository;
    private readonly IChatOnlineUserTracker _onlineUserTracker;

    public ContactAppService(
        IRepository<ChatUser, Guid> chatUserRepository,
        IRepository<Message, Guid> messageRepository,
        IChatOnlineUserTracker onlineUserTracker)
    {
        _chatUserRepository = chatUserRepository;
        _messageRepository = messageRepository;
        _onlineUserTracker = onlineUserTracker;
    }

    public async Task<PagedResultDto<ChatUserDto>> GetListAsync(GetContactsInput input)
    {
        var query = await _chatUserRepository.GetQueryableAsync();
        
        if (!input.Filter.IsNullOrWhiteSpace())
        {
            query = query.Where(u => u.Name.Contains(input.Filter) || 
                                     u.UserName.Contains(input.Filter) || 
                                     (u.Email != null && u.Email.Contains(input.Filter)));
        }
        
        var totalCount = await AsyncExecuter.CountAsync(query);
        
        var users = await AsyncExecuter.ToListAsync(
            query.OrderBy(u => u.Name)
                 .PageBy(input));
                 
        var dtos = ObjectMapper.Map<List<ChatUser>, List<ChatUserDto>>(users);
        var currentUserId = CurrentUser.Id;

        foreach (var dto in dtos)
        {
            dto.IsOnline = _onlineUserTracker.IsOnline(dto.Id);

            if (currentUserId.HasValue)
            {
                var messageQuery = await _messageRepository.GetQueryableAsync();
                var lastMessage = await AsyncExecuter.FirstOrDefaultAsync(
                    messageQuery.Where(m => 
                        (m.SenderId == currentUserId && m.ReceiverId == dto.Id) ||
                        (m.SenderId == dto.Id && m.ReceiverId == currentUserId))
                    .OrderByDescending(m => m.CreationTime));
                
                if (lastMessage != null)
                {
                    dto.LastMessage = lastMessage.Content;
                    dto.LastMessageDate = lastMessage.CreationTime;
                }
            }
        }

        return new PagedResultDto<ChatUserDto>(
            totalCount,
            dtos
        );
    }
}
