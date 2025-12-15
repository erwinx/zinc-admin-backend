using Volo.Abp.Settings;

namespace ZincAdmin.Settings;

public class ZincAdminSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(ZincAdminSettings.MySetting1));
    }
}
