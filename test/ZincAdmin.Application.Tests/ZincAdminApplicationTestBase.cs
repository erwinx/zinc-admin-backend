using Volo.Abp.Modularity;

namespace ZincAdmin;

public abstract class ZincAdminApplicationTestBase<TStartupModule> : ZincAdminTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
