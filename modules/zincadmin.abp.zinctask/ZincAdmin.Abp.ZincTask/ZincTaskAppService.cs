using System;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;
using CsvHelper;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using ZincAdmin.Abp.ZincTask.Dtos;
using ZincAdmin.Abp.ZincTask.Localization;
using ZincAdmin.Abp.ZincTask.Permissions;
using Microsoft.AspNetCore.Mvc;

using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;
using System.Text;

namespace ZincAdmin.Abp.ZincTask;

public class ZincTaskAppService : CrudAppService<
    ZincTask,
    ZincTaskDto,
    Guid,
    GetZincTaskListInput,
    CreateUpdateZincTaskDto>, IZincTaskAppService
{
    private readonly IZincTaskRepository _repository;
    private readonly IRepository<ZincTaskFavorite> _favoriteRepository;

    public ZincTaskAppService(
        IZincTaskRepository repository,
        IRepository<ZincTaskFavorite> favoriteRepository) : base(repository)
    {
        _repository = repository;
        _favoriteRepository = favoriteRepository;

        LocalizationResource = typeof(ZincTaskResource);
        ObjectMapperContext = typeof(ZincTaskModule);

        GetPolicyName = ZincTaskPermissions.Tasks.Default;
        GetListPolicyName = ZincTaskPermissions.Tasks.Default;
        CreatePolicyName = ZincTaskPermissions.Tasks.Create;
        UpdatePolicyName = ZincTaskPermissions.Tasks.Update;
        DeletePolicyName = ZincTaskPermissions.Tasks.Delete;
    }

    public override async Task<ZincTaskDto> GetAsync(Guid id)
    {
        var result = await base.GetAsync(id);

        if (CurrentUser.Id.HasValue)
        {
            result.IsFavorite = await _favoriteRepository.AnyAsync(x => x.UserId == CurrentUser.Id.Value && x.TaskId == id);
        }

        return result;
    }

    public override async Task<PagedResultDto<ZincTaskDto>> GetListAsync(GetZincTaskListInput input)
    {
        var result = await base.GetListAsync(input);

        if (CurrentUser.Id.HasValue && result.Items.Any())
        {
            var taskIds = result.Items.Select(x => x.Id).ToList();
            var favorites = await _favoriteRepository.GetListAsync(x => x.UserId == CurrentUser.Id.Value && taskIds.Contains(x.TaskId));
            var favoriteTaskIds = favorites.Select(x => x.TaskId).ToHashSet();

            foreach (var item in result.Items)
            {
                item.IsFavorite = favoriteTaskIds.Contains(item.Id);
            }
        }

        return result;
    }

    [Microsoft.AspNetCore.Authorization.Authorize(ZincTaskPermissions.Tasks.Import)]
    public async Task ImportAsync([FromForm] ImportZincTasksInput input)
    {
        using var stream = input.File.GetStream();
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var records = csv.GetRecords<CreateUpdateZincTaskDto>();
        var entities = new System.Collections.Generic.List<ZincTask>();

        foreach (var record in records)
        {
            entities.Add(await MapToEntityAsync(record));
        }

        await _repository.InsertManyAsync(entities);
    }

    [Microsoft.AspNetCore.Authorization.Authorize(ZincTaskPermissions.Tasks.Export)]
    public async Task<IRemoteStreamContent> ExportAsync(GetZincTaskListInput input)
    {
        var query = await CreateFilteredQueryAsync(input);
        var entities = await AsyncExecuter.ToListAsync(query);
        var dtos = ObjectMapper.Map<System.Collections.Generic.List<ZincTask>, System.Collections.Generic.List<ZincTaskDto>>(entities);

        var memoryStream = new MemoryStream();
        var writer = new StreamWriter(memoryStream, Encoding.UTF8);
        var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        
        await csv.WriteRecordsAsync(dtos);
        await writer.FlushAsync();
        
        memoryStream.Seek(0, SeekOrigin.Begin);

        return new RemoteStreamContent(memoryStream, "ZincTasks.csv", "text/csv");
    }

    [Microsoft.AspNetCore.Authorization.Authorize(ZincTaskPermissions.Tasks.Favorite)]
    public async Task AddFavoriteAsync(Guid id)
    {
        var userId = CurrentUser.Id;
        if (!userId.HasValue)
        {
            throw new UserFriendlyException("User must be logged in to favorite a task.");
        }

        var exists = await _favoriteRepository.AnyAsync(x => x.TaskId == id && x.UserId == userId.Value);
        if (!exists)
        {
            await _favoriteRepository.InsertAsync(new ZincTaskFavorite(userId.Value, id, CurrentTenant.Id));
        }
    }

    [Microsoft.AspNetCore.Authorization.Authorize(ZincTaskPermissions.Tasks.Favorite)]
    public async Task RemoveFavoriteAsync(Guid id)
    {
        var userId = CurrentUser.Id;
        if (!userId.HasValue)
        {
            throw new UserFriendlyException("User must be logged in to unfavorite a task.");
        }

        var favorite = await _favoriteRepository.FindAsync(x => x.TaskId == id && x.UserId == userId.Value);
        if (favorite != null)
        {
            await _favoriteRepository.DeleteAsync(favorite);
        }
    }

    protected override async Task<ZincTask> MapToEntityAsync(CreateUpdateZincTaskDto createInput)
    {
        return new ZincTask(
            GuidGenerator.Create(),
            CurrentTenant.Id,
            createInput.Title,
            createInput.Label,
            createInput.Status,
            createInput.Priority
        );
    }

    protected override async Task MapToEntityAsync(CreateUpdateZincTaskDto updateInput, ZincTask entity)
    {
        entity.SetTitle(updateInput.Title);
        entity.SetLabel(updateInput.Label);
        entity.SetStatus(updateInput.Status);
        entity.SetPriority(updateInput.Priority);
        
        await Task.CompletedTask;
    }

    protected override async Task<IQueryable<ZincTask>> CreateFilteredQueryAsync(GetZincTaskListInput input)
    {
        return (await base.CreateFilteredQueryAsync(input))
            .WhereIf(CurrentUser.Id.HasValue, t => t.CreatorId == CurrentUser.Id)
            .WhereIf(!input.Filter.IsNullOrWhiteSpace(), t => t.Title.Contains(input.Filter!))
            .WhereIf(input.Statuses != null && input.Statuses.Any(), t => input.Statuses!.Contains(t.Status))
            .WhereIf(input.Priorities != null && input.Priorities.Any(), t => input.Priorities!.Contains(t.Priority))
            .WhereIf(input.Ids != null && input.Ids.Any(), t => input.Ids!.Contains(t.Id));
    }
}

