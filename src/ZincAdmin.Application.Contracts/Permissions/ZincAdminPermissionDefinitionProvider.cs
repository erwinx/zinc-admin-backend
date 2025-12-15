using ZincAdmin.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace ZincAdmin.Permissions;

public class ZincAdminPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ZincAdminPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(ZincAdminPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ZincAdminResource>(name);
    }
}
