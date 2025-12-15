using ZincAdmin.Samples;
using Xunit;

namespace ZincAdmin.EntityFrameworkCore.Applications;

[Collection(ZincAdminTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<ZincAdminEntityFrameworkCoreTestModule>
{

}
