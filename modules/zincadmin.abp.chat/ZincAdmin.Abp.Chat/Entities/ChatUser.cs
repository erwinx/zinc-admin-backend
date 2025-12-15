using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace ZincAdmin.Abp.Chat.Entities;

public class ChatUser : FullAuditedAggregateRoot<Guid>
{
    public string UserName { get; set; }
    public string Name { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }
    public string? AvatarUrl { get; set; }
    
    protected ChatUser() 
    {
        UserName = null!;
        Name = null!;
    }

    public ChatUser(Guid id, string userName, string name, string? surname = null, string? email = null, string? avatarUrl = null)
        : base(id)
    {
        UserName = userName;
        Name = name;
        Surname = surname;
        Email = email;
        AvatarUrl = avatarUrl;
    }
}
