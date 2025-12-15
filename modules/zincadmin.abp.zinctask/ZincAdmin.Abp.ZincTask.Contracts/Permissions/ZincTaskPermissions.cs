using Volo.Abp.Reflection;

namespace ZincAdmin.Abp.ZincTask.Permissions;

public class ZincTaskPermissions
{
    public const string GroupName = "ZincTask";

    public static class Tasks
    {
        public const string Default = GroupName + ".Tasks";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
        public const string Import = Default + ".Import";
        public const string Export = Default + ".Export";
        public const string Favorite = Default + ".Favorite";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(ZincTaskPermissions));
    }
}

