using Volo.Abp.Content;

namespace ZincAdmin.Abp.ZincTask.Dtos;

public class ImportZincTasksInput
{
    public IRemoteStreamContent File { get; set; }
}
