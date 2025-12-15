using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
using ZincTaskEntity = ZincAdmin.Abp.ZincTask.ZincTask;

namespace ZincAdmin.Abp.ZincTask.Data;

[ConnectionStringName(ZincTaskDbProperties.ConnectionStringName)]
public class ZincTaskDbContext : AbpDbContext<ZincTaskDbContext>, IZincTaskDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */
     public DbSet<ZincTaskEntity> ZincTasks { get; set; }
     public DbSet<ZincTaskFavorite> ZincTaskFavorites { get; set; }

    public ZincTaskDbContext(DbContextOptions<ZincTaskDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureZincTask();
    }
}

