using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace ZincAdmin.Abp.Chat.Entities;

public class Message : AuditedAggregateRoot<Guid>
{
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public string Content { get; set; } = string.Empty;
    public Guid? ConversationId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadTime { get; set; }

    protected Message() { }

    public Message(Guid id, Guid senderId, Guid receiverId, string content, Guid? conversationId = null)
        : base(id)
    {
        SenderId = senderId;
        ReceiverId = receiverId;
        Content = content;
        ConversationId = conversationId;
        IsRead = false;
    }
}
