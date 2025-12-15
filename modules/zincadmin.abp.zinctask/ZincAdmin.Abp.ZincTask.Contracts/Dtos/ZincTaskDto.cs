using System;
using Volo.Abp.Application.Dtos;

namespace ZincAdmin.Abp.ZincTask.Dtos;

public class ZincTaskDto : AuditedEntityDto<Guid>
{
    public Guid? TenantId { get; set; }
    public string Title { get; set; } = string.Empty;
    public TaskLabel Label { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public bool IsFavorite { get; set; }
}

