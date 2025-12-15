using ZincAdmin.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using ZincAdmin.Abp.ZincTask;
using ZincAdmin.Abp.Chat;
using Microsoft.Extensions.DependencyInjection;
using ZincAdmin.Data;
using Volo.Abp.EntityFrameworkCore;
using ZincAdmin.Abp.Chat.Data;

namespace ZincAdmin.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(ZincAdminEntityFrameworkCoreModule),
    typeof(ZincAdminApplicationContractsModule),
    typeof(ZincTaskModule),
    typeof(ChatModule)
)]
public class ZincAdminDbMigratorModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddTransient<IZincAdminDbSchemaMigrator, ZincTaskDbSchemaMigrator>();
        context.Services.AddTransient<IZincAdminDbSchemaMigrator, ChatDbSchemaMigrator>();
    }
}
