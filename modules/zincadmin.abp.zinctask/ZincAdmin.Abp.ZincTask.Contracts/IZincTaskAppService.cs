using System;
using System.Threading.Tasks;
using ZincAdmin.Abp.ZincTask.Dtos;
using Volo.Abp.Application.Services;

using Volo.Abp.Content;

namespace ZincAdmin.Abp.ZincTask;

public interface IZincTaskAppService : ICrudAppService<
    ZincTaskDto,
    Guid,
    GetZincTaskListInput,
    CreateUpdateZincTaskDto>
{
    Task ImportAsync(ImportZincTasksInput input);
    Task<IRemoteStreamContent> ExportAsync(GetZincTaskListInput input);
    Task AddFavoriteAsync(Guid id);
    Task RemoveFavoriteAsync(Guid id);
}

