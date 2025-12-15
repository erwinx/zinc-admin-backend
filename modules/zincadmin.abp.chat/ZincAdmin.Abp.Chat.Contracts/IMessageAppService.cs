using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using ZincAdmin.Abp.Chat.Dtos;

namespace ZincAdmin.Abp.Chat;

public interface IMessageAppService : IApplicationService
{
    Task<MessageDto> SendMessageAsync(SendMessageInput input);
    Task<PagedResultDto<MessageDto>> GetMessagesAsync(GetMessagesInput input);
    Task MarkAsReadAsync(MarkAsReadInput input);
    Task<int> GetTotalUnreadMessageCountAsync();
}
