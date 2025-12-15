using ZincAdmin.Localization;
using Volo.Abp.Application.Services;

namespace ZincAdmin;

/* Inherit your application services from this class.
 */
public abstract class ZincAdminAppService : ApplicationService
{
    protected ZincAdminAppService()
    {
        LocalizationResource = typeof(ZincAdminResource);
    }
}
