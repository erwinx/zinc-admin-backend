using ZincAdmin.Abp.ZincTask.Dtos;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace ZincAdmin.Abp.ZincTask;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class ZincTaskMappers : MapperBase<ZincTask, ZincTaskDto>
{
    public override partial ZincTaskDto Map(ZincTask source);

    public override partial void Map(ZincTask source, ZincTaskDto destination);
}

