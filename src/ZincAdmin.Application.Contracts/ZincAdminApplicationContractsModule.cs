using Volo.Abp.Account;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using ZincAdmin.Abp.ZincTask;
using ZincAdmin.Abp.Chat;

namespace ZincAdmin;

[DependsOn(
    typeof(ZincAdminDomainSharedModule),
    typeof(AbpFeatureManagementApplicationContractsModule),
    typeof(AbpSettingManagementApplicationContractsModule),
    typeof(AbpIdentityApplicationContractsModule),
    typeof(AbpAccountApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationContractsModule),
    typeof(ZincTaskContractsModule),
    typeof(ChatContractsModule)
)]
public class ZincAdminApplicationContractsModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        ZincAdminDtoExtensions.Configure();
    }
}
