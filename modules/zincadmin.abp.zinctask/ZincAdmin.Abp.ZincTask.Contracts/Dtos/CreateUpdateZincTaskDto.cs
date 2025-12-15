using System.ComponentModel.DataAnnotations;

namespace ZincAdmin.Abp.ZincTask.Dtos;

public class CreateUpdateZincTaskDto
{
    [Required]
    [MaxLength(256)]
    public required string Title { get; set; }

    public TaskLabel Label { get; set; }

    public TaskStatus Status { get; set; }

    public TaskPriority Priority { get; set; }
}

