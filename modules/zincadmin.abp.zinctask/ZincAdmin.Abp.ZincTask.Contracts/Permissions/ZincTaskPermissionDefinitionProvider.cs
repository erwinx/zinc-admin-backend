using ZincAdmin.Abp.ZincTask.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace ZincAdmin.Abp.ZincTask.Permissions;

public class ZincTaskPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ZincTaskPermissions.GroupName, L("Permission:ZincTask"));

        var tasksPermission = myGroup.AddPermission(ZincTaskPermissions.Tasks.Default, L("Permission:Tasks"));
        tasksPermission.AddChild(ZincTaskPermissions.Tasks.Create, L("Permission:Tasks.Create"));
        tasksPermission.AddChild(ZincTaskPermissions.Tasks.Update, L("Permission:Tasks.Update"));
        tasksPermission.AddChild(ZincTaskPermissions.Tasks.Delete, L("Permission:Tasks.Delete"));
        tasksPermission.AddChild(ZincTaskPermissions.Tasks.Import, L("Permission:Tasks.Import"));
        tasksPermission.AddChild(ZincTaskPermissions.Tasks.Export, L("Permission:Tasks.Export"));
        tasksPermission.AddChild(ZincTaskPermissions.Tasks.Favorite, L("Permission:Tasks.Favorite"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ZincTaskResource>(name);
    }
}

