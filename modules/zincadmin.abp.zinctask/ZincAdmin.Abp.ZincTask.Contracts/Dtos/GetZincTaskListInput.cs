using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace ZincAdmin.Abp.ZincTask.Dtos;

public class GetZincTaskListInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public List<TaskStatus>? Statuses { get; set; }
    public List<TaskPriority>? Priorities { get; set; }
    public List<Guid>? Ids { get; set; }
}

