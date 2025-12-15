using System;
using System.Threading.Tasks;
using ZincAdmin.Abp.ZincTask.Dtos;
using Shouldly;
using Volo.Abp.Application.Dtos;
using Xunit;

namespace ZincAdmin.Abp.ZincTask.Tests.ApplicationServices;

public class ZincTaskAppService_Tests : ZincTaskIntegrationTestBase
{
    private readonly IZincTaskAppService _taskAppService;

    public ZincTaskAppService_Tests()
    {
        _taskAppService = GetRequiredService<IZincTaskAppService>();
    }

    [Fact]
    public async Task Should_Create_A_Valid_Task()
    {
        // Arrange
        var input = new CreateUpdateZincTaskDto
        {
            Title = "Test Task 1",
            Label = TaskLabel.Feature,
            Status = TaskStatus.Todo,
            Priority = TaskPriority.High
        };

        // Act
        var result = await _taskAppService.CreateAsync(input);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldNotBe(Guid.Empty);
        result.Title.ShouldBe(input.Title);
        result.Label.ShouldBe(input.Label);
    }

    [Fact]
    public async Task Should_Get_List_Of_Tasks()
    {
        // Arrange
        await _taskAppService.CreateAsync(new CreateUpdateZincTaskDto
        {
            Title = "Task A",
            Label = TaskLabel.Bug,
            Status = TaskStatus.Todo,
            Priority = TaskPriority.Medium
        });

        await _taskAppService.CreateAsync(new CreateUpdateZincTaskDto
        {
            Title = "Task B",
            Label = TaskLabel.Documentation,
            Status = TaskStatus.InProgress,
            Priority = TaskPriority.Low
        });

        await _taskAppService.CreateAsync(new CreateUpdateZincTaskDto
        {
            Title = "Task C",
            Label = TaskLabel.Feature,
            Status = TaskStatus.Done,
            Priority = TaskPriority.High
        });

        // Act
        var result = await _taskAppService.GetListAsync(new GetZincTaskListInput
        {
            Statuses = new System.Collections.Generic.List<TaskStatus> { TaskStatus.Todo, TaskStatus.InProgress },
            Priorities = new System.Collections.Generic.List<TaskPriority> { TaskPriority.Low, TaskPriority.Medium }
        });

        // Assert
        result.TotalCount.ShouldBe(2);
        result.Items.ShouldContain(t => t.Title == "Task A");
        result.Items.ShouldContain(t => t.Title == "Task B");
        result.Items.ShouldNotContain(t => t.Title == "Task C");
    }

    [Fact]
    public async Task Should_Update_A_Task()
    {
        // Arrange
        var task = await _taskAppService.CreateAsync(new CreateUpdateZincTaskDto
        {
            Title = "Original Title",
            Label = TaskLabel.Bug,
            Status = TaskStatus.Todo,
            Priority = TaskPriority.Low
        });

        var updateInput = new CreateUpdateZincTaskDto
        {
            Title = "Updated Title",
            Label = TaskLabel.Feature, // Changed
            Status = TaskStatus.InProgress, // Changed
            Priority = TaskPriority.High // Changed
        };

        // Act
        var result = await _taskAppService.UpdateAsync(task.Id, updateInput);

        // Assert
        result.Title.ShouldBe("Updated Title");
        result.Label.ShouldBe(TaskLabel.Feature);
        result.Status.ShouldBe(TaskStatus.InProgress);
    }

    [Fact]
    public async Task Should_Delete_A_Task()
    {
        // Arrange
        var task = await _taskAppService.CreateAsync(new CreateUpdateZincTaskDto
        {
            Title = "To be deleted",
            Label = TaskLabel.Bug,
            Status = TaskStatus.Todo,
            Priority = TaskPriority.Low
        });

        // Act
        await _taskAppService.DeleteAsync(task.Id);

        // Assert
        var exception = await Assert.ThrowsAnyAsync<Volo.Abp.Domain.Entities.EntityNotFoundException>(async () =>
        {
            await _taskAppService.GetAsync(task.Id);
        });
    }
}

