using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZincAdmin.Data;
using ZincAdmin.Abp.ZincTask.Data;
using Volo.Abp.DependencyInjection;

namespace ZincAdmin.DbMigrator;

public class ZincTaskDbSchemaMigrator : IZincAdminDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ZincTaskDbSchemaMigrator> _logger;

    public ZincTaskDbSchemaMigrator(
        IServiceProvider serviceProvider,
        ILogger<ZincTaskDbSchemaMigrator> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task MigrateAsync()
    {
        _logger.LogInformation("Starting ZincTaskDbContext migration...");

        var dbContext = _serviceProvider.GetRequiredService<ZincTaskDbContext>();
        var connectionString = dbContext.Database.GetConnectionString();
        _logger.LogInformation($"ZincTaskDbContext Connection String: {connectionString}");

        try 
        {
            await dbContext.Database.MigrateAsync();
            _logger.LogInformation("ZincTaskDbContext migration completed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ZincTaskDbContext migration failed.");
            throw;
        }
    }
}
