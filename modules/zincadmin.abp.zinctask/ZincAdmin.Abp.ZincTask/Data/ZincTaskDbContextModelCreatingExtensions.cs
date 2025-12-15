using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;
using ZincTaskEntity = ZincAdmin.Abp.ZincTask.ZincTask;

namespace ZincAdmin.Abp.ZincTask.Data;

public static class ZincTaskDbContextModelCreatingExtensions
{
    public static void ConfigureZincTask(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        /* Configure all entities here. Example:

        builder.Entity<Question>(b =>
        {
            //Configure table & schema name
            b.ToTable(ZincTaskDbProperties.DbTablePrefix + "Questions", ZincTaskDbProperties.DbSchema);

            b.ConfigureByConvention();

            //Properties
            b.Property(q => q.Title).IsRequired().HasMaxLength(QuestionConsts.MaxTitleLength);

            //Relations
            b.HasMany(question => question.Tags).WithOne().HasForeignKey(qt => qt.QuestionId);

            //Indexes
            b.HasIndex(q => q.CreationTime);
        });
        */
        builder.Entity<ZincTaskEntity>(b =>
        {
            //Configure table & schema name
            b.ToTable(ZincTaskDbProperties.DbTablePrefix + "ZincTasks", ZincTaskDbProperties.DbSchema);

            b.ConfigureByConvention();

            //Properties
            b.Property(t => t.Title).IsRequired().HasMaxLength(256);
            b.Property(t => t.Label).IsRequired().HasMaxLength(64);
            b.Property(t => t.Status).IsRequired().HasMaxLength(64);
            b.Property(t => t.Priority).IsRequired().HasMaxLength(64);
        });

        builder.Entity<ZincTaskFavorite>(b =>
        {
            b.ToTable(ZincTaskDbProperties.DbTablePrefix + "ZincTaskFavorites", ZincTaskDbProperties.DbSchema);
            b.ConfigureByConvention();
            b.HasKey(x => new { x.UserId, x.TaskId });
            b.HasIndex(x => new { x.UserId, x.TaskId });
        });
    }
}

