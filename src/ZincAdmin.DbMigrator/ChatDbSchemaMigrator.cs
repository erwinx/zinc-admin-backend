using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZincAdmin.Data;
using ZincAdmin.Abp.Chat.Data;
using Volo.Abp.DependencyInjection;

namespace ZincAdmin.DbMigrator;

public class ChatDbSchemaMigrator : IZincAdminDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ChatDbSchemaMigrator> _logger;

    public ChatDbSchemaMigrator(
        IServiceProvider serviceProvider,
        ILogger<ChatDbSchemaMigrator> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task MigrateAsync()
    {
        _logger.LogInformation("Starting ChatDbContext migration...");

        var dbContext = _serviceProvider.GetRequiredService<ChatDbContext>();
        var connectionString = dbContext.Database.GetConnectionString();

        _logger.LogInformation($"ChatDbContext connection string: {connectionString}");

        await dbContext.Database.MigrateAsync();

        _logger.LogInformation("ChatDbContext migration completed.");
    }
}
