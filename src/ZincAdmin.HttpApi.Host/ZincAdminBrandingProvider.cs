using Microsoft.Extensions.Localization;
using ZincAdmin.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace ZincAdmin;

[Dependency(ReplaceServices = true)]
public class ZincAdminBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ZincAdminResource> _localizer;

    public ZincAdminBrandingProvider(IStringLocalizer<ZincAdminResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
