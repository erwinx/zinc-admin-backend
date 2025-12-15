using System.Threading.Tasks;

namespace ZincAdmin.Data;

public interface IZincAdminDbSchemaMigrator
{
    Task MigrateAsync();
}
