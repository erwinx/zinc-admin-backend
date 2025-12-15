using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
using ZincAdmin.Abp.Chat.Entities;

namespace ZincAdmin.Abp.Chat.Data;

[ConnectionStringName(ChatDbProperties.ConnectionStringName)]
public interface IChatDbContext : IEfCoreDbContext
{
    DbSet<Message> Messages { get; }
    DbSet<Conversation> Conversations { get; }
    DbSet<ChatUser> ChatUsers { get; }
}
