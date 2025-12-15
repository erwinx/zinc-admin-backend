using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;
using ZincAdmin.Abp.Chat.Entities;

namespace ZincAdmin.Abp.Chat.Data;

public static class ChatDbContextModelCreatingExtensions
{
    public static void ConfigureChat(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<Message>(b =>
        {
            b.ToTable(ChatDbProperties.DbTablePrefix + "Messages", ChatDbProperties.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Content).IsRequired().HasMaxLength(1024); // Reasonable limit
            b.HasIndex(x => x.SenderId);
            b.HasIndex(x => x.ReceiverId);
            b.HasIndex(x => x.ConversationId);
        });

        builder.Entity<Conversation>(b =>
        {
            b.ToTable(ChatDbProperties.DbTablePrefix + "Conversations", ChatDbProperties.DbSchema);
            b.ConfigureByConvention();
            b.HasIndex(x => x.User1Id);
            b.HasIndex(x => x.User2Id);
        });

        builder.Entity<ChatUser>(b =>
        {
            b.ToTable(ChatDbProperties.DbTablePrefix + "Users", ChatDbProperties.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.UserName).IsRequired().HasMaxLength(256);
            b.Property(x => x.Name).HasMaxLength(64);
            b.Property(x => x.Surname).HasMaxLength(64);
            b.Property(x => x.Email).HasMaxLength(256);
        });
    }
}
