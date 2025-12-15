using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ZincAdmin.Data;
using Volo.Abp.DependencyInjection;

namespace ZincAdmin.EntityFrameworkCore;

public class EntityFrameworkCoreZincAdminDbSchemaMigrator
    : IZincAdminDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreZincAdminDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the ZincAdminDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<ZincAdminDbContext>()
            .Database
            .MigrateAsync();
    }
}
