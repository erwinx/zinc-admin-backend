using Xunit;

namespace ZincAdmin.EntityFrameworkCore;

[CollectionDefinition(ZincAdminTestConsts.CollectionDefinitionName)]
public class ZincAdminEntityFrameworkCoreCollection : ICollectionFixture<ZincAdminEntityFrameworkCoreFixture>
{

}
