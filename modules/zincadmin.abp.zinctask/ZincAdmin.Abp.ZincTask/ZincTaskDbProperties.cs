namespace ZincAdmin.Abp.ZincTask;

public static class ZincTaskDbProperties
{
    public static string DbTablePrefix { get; set; } = "Abp";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "ZincTask";
}

