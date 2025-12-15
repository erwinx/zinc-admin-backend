using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ZincAdmin.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class ZincAdminDbContextFactory : IDesignTimeDbContextFactory<ZincAdminDbContext>
{
    public ZincAdminDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        ZincAdminEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<ZincAdminDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new ZincAdminDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../ZincAdmin.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
