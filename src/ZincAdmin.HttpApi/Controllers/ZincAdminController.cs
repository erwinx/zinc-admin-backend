using ZincAdmin.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace ZincAdmin.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class ZincAdminController : AbpControllerBase
{
    protected ZincAdminController()
    {
        LocalizationResource = typeof(ZincAdminResource);
    }
}
