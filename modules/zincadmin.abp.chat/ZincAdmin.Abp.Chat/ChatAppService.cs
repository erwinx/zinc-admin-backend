using ZincAdmin.Abp.Chat.Localization;
using Volo.Abp.Application.Services;

namespace ZincAdmin.Abp.Chat;

public abstract class ChatAppService : ApplicationService
{
    protected ChatAppService()
    {
        LocalizationResource = typeof(ChatResource);
        ObjectMapperContext = typeof(ChatModule);
    }
}
