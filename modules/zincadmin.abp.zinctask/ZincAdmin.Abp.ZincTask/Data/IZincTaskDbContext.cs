using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace ZincAdmin.Abp.ZincTask.Data;

[ConnectionStringName(ZincTaskDbProperties.ConnectionStringName)]
public interface IZincTaskDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
     Microsoft.EntityFrameworkCore.DbSet<ZincTask> ZincTasks { get; }
     Microsoft.EntityFrameworkCore.DbSet<ZincTaskFavorite> ZincTaskFavorites { get; }
}

