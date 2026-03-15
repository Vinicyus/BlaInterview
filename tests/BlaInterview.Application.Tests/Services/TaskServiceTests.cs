using BlaInterview.Application.DTOs;
using BlaInterview.Application.Services;
using BlaInterview.Domain.Entities;
using BlaInterview.Domain.Enums;
using BlaInterview.Domain.Interfaces;
using Moq;

namespace BlaInterview.Application.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repoMock = new();
    private readonly TaskService _service;
    private readonly Guid _userId = Guid.NewGuid();

    public TaskServiceTests()
    {
        _service = new TaskService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllTasksAsync_ReturnsTasksForUser()
    {
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), Title = "Task 1", UserId = _userId, Status = TaskItemStatus.Pending, DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Title = "Task 2", UserId = _userId, Status = TaskItemStatus.InProgress, DueDate = DateTime.UtcNow.AddDays(2), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllByUserIdAsync(_userId)).ReturnsAsync(tasks);

        var result = await _service.GetAllTasksAsync(_userId);

        Assert.Equal(2, result.Count());
        _repoMock.Verify(r => r.GetAllByUserIdAsync(_userId), Times.Once);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TaskItem?)null);

        var result = await _service.GetTaskByIdAsync(Guid.NewGuid(), _userId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenTaskBelongsToDifferentUser()
    {
        var task = new TaskItem { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Title = "Task", Status = TaskItemStatus.Pending, DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(task.Id)).ReturnsAsync(task);

        var result = await _service.GetTaskByIdAsync(task.Id, _userId);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateTaskAsync_CreatesTask_WithValidData()
    {
        var dto = new CreateTaskDto { Title = "New Task", Description = "Desc", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(3) };
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateTaskAsync(dto, _userId);

        Assert.Equal("New Task", result.Title);
        Assert.Equal(_userId, result.UserId);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_Throws_WhenTitleIsEmpty()
    {
        var dto = new CreateTaskDto { Title = "", DueDate = DateTime.UtcNow.AddDays(1) };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateTaskAsync(dto, _userId));
    }

    [Fact]
    public async Task CreateTaskAsync_Throws_WhenTitleTooLong()
    {
        var dto = new CreateTaskDto { Title = new string('a', 201), DueDate = DateTime.UtcNow.AddDays(1) };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateTaskAsync(dto, _userId));
    }

    [Fact]
    public async Task UpdateTaskAsync_Throws_WhenTaskNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TaskItem?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.UpdateTaskAsync(Guid.NewGuid(), new UpdateTaskDto { Title = "T", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(1) }, _userId));
    }

    [Fact]
    public async Task UpdateTaskAsync_Throws_WhenTaskBelongsToDifferentUser()
    {
        var task = new TaskItem { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Title = "Task", Status = TaskItemStatus.Pending, DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(task.Id)).ReturnsAsync(task);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.UpdateTaskAsync(task.Id, new UpdateTaskDto { Title = "New", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(1) }, _userId));
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesSuccessfully()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, UserId = _userId, Title = "Old", Description = "", Status = TaskItemStatus.Pending, DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync((TaskItem t) => t);

        var result = await _service.UpdateTaskAsync(taskId, new UpdateTaskDto { Title = "New Title", Status = "Completed", DueDate = DateTime.UtcNow.AddDays(5) }, _userId);

        Assert.Equal("New Title", result.Title);
        Assert.Equal("Completed", result.Status);
    }

    [Fact]
    public async Task DeleteTaskAsync_Throws_WhenTaskNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TaskItem?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.DeleteTaskAsync(Guid.NewGuid(), _userId));
    }

    [Fact]
    public async Task DeleteTaskAsync_DeletesSuccessfully()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, UserId = _userId, Title = "Task", Status = TaskItemStatus.Pending, DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _repoMock.Setup(r => r.DeleteAsync(taskId)).ReturnsAsync(true);

        await _service.DeleteTaskAsync(taskId, _userId);

        _repoMock.Verify(r => r.DeleteAsync(taskId), Times.Once);
    }
}
