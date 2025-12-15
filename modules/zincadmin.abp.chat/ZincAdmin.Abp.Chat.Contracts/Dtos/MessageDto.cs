using System;
using Volo.Abp.Application.Dtos;

namespace ZincAdmin.Abp.Chat.Dtos;

public class MessageDto : AuditedEntityDto<Guid>
{
    public Guid SenderId { get; set; }
    public string SenderName { get; set; } = null!;
    public string? SenderAvatar { get; set; }
    public Guid ReceiverId { get; set; }
    public string Content { get; set; } = null!;
    public Guid? ConversationId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadTime { get; set; }
}
