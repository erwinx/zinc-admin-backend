using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace ZincAdmin.Abp.Chat.Entities;

public class Conversation : AuditedAggregateRoot<Guid>
{
    public Guid User1Id { get; set; }
    public Guid User2Id { get; set; }

    protected Conversation() { }

    public Conversation(Guid id, Guid user1Id, Guid user2Id)
        : base(id)
    {
        User1Id = user1Id;
        User2Id = user2Id;
    }
}
