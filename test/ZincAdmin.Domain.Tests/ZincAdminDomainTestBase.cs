using Volo.Abp.Modularity;

namespace ZincAdmin;

/* Inherit from this class for your domain layer tests. */
public abstract class ZincAdminDomainTestBase<TStartupModule> : ZincAdminTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
