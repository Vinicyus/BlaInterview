using BlaInterview.Domain.Entities;
using BlaInterview.Domain.Enums;

namespace BlaInterview.Domain.Tests.Entities;

public class TaskItemTests
{
    [Fact]
    public void TaskItem_DefaultStatus_IsPending()
    {
        var task = new TaskItem();
        Assert.Equal(TaskItemStatus.Pending, task.Status);
    }

    [Fact]
    public void TaskItem_CanSetAllProperties()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var task = new TaskItem
        {
            Id = id,
            Title = "Test Task",
            Description = "A description",
            Status = TaskItemStatus.InProgress,
            DueDate = now.AddDays(7),
            UserId = userId,
            CreatedAt = now,
            UpdatedAt = now
        };

        Assert.Equal(id, task.Id);
        Assert.Equal("Test Task", task.Title);
        Assert.Equal("A description", task.Description);
        Assert.Equal(TaskItemStatus.InProgress, task.Status);
        Assert.Equal(userId, task.UserId);
    }
}
