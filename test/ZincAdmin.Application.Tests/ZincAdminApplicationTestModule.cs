using Volo.Abp.Modularity;

namespace ZincAdmin;

[DependsOn(
    typeof(ZincAdminApplicationModule),
    typeof(ZincAdminDomainTestModule)
)]
public class ZincAdminApplicationTestModule : AbpModule
{

}
