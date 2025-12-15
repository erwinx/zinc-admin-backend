using System;
using Volo.Abp.Application.Dtos;

namespace ZincAdmin.Abp.Chat.Dtos;

public class GetMessagesInput : PagedAndSortedResultRequestDto
{
    public Guid? TargetUserId { get; set; }
    public Guid? ConversationId { get; set; }
}
