using ZincAdmin.Samples;
using Xunit;

namespace ZincAdmin.EntityFrameworkCore.Domains;

[Collection(ZincAdminTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<ZincAdminEntityFrameworkCoreTestModule>
{

}
