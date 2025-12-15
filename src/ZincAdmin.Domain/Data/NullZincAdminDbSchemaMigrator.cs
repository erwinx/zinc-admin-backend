using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace ZincAdmin.Data;

/* This is used if database provider does't define
 * IZincAdminDbSchemaMigrator implementation.
 */
public class NullZincAdminDbSchemaMigrator : IZincAdminDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
