using ZincAdmin.Abp.ZincTask.Localization;
using Volo.Abp.Application.Services;

namespace ZincAdmin.Abp.ZincTask;

public abstract class ZincTaskModuleAppService : ApplicationService
{
    protected ZincTaskModuleAppService()
    {
        LocalizationResource = typeof(ZincTaskResource);
        ObjectMapperContext = typeof(ZincTaskModule);
    }
}

