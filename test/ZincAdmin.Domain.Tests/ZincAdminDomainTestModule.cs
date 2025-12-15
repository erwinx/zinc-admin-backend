using Volo.Abp.Modularity;

namespace ZincAdmin;

[DependsOn(
    typeof(ZincAdminDomainModule),
    typeof(ZincAdminTestBaseModule)
)]
public class ZincAdminDomainTestModule : AbpModule
{

}
