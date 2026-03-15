using System.Security.Claims;
using BlaInterview.Api.Controllers;
using BlaInterview.Application.DTOs;
using BlaInterview.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BlaInterview.Api.Tests.Controllers;

public class TasksControllerTests
{
    private readonly Mock<ITaskService> _serviceMock = new();
    private readonly TasksController _controller;
    private readonly Guid _userId = Guid.NewGuid();

    public TasksControllerTests()
    {
        _controller = new TasksController(_serviceMock.Object);
        _controller.ControllerContext = BuildControllerContext(_userId);
    }

    [Fact]
    public async Task GetAll_ReturnsOk_WithTasks()
    {
        var tasks = new List<TaskDto>
        {
            new() { Id = Guid.NewGuid(), Title = "Task 1", UserId = _userId, Status = "Pending" },
            new() { Id = Guid.NewGuid(), Title = "Task 2", UserId = _userId, Status = "InProgress" }
        };
        _serviceMock.Setup(s => s.GetAllTasksAsync(_userId)).ReturnsAsync(tasks);

        var result = await _controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(tasks, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenTaskMissing()
    {
        _serviceMock.Setup(s => s.GetTaskByIdAsync(It.IsAny<Guid>(), _userId)).ReturnsAsync((TaskDto?)null);

        var result = await _controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskDto { Id = taskId, Title = "Task", UserId = _userId, Status = "Pending" };
        _serviceMock.Setup(s => s.GetTaskByIdAsync(taskId, _userId)).ReturnsAsync(task);

        var result = await _controller.GetById(taskId);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(task, ok.Value);
    }

    [Fact]
    public async Task Create_ReturnsCreated_WithValidDto()
    {
        var dto = new CreateTaskDto { Title = "New Task", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(1) };
        var created = new TaskDto { Id = Guid.NewGuid(), Title = "New Task", UserId = _userId, Status = "Pending" };
        _serviceMock.Setup(s => s.CreateTaskAsync(dto, _userId)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        Assert.IsType<CreatedAtActionResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_OnArgumentException()
    {
        var dto = new CreateTaskDto { Title = "" };
        _serviceMock.Setup(s => s.CreateTaskAsync(dto, _userId)).ThrowsAsync(new ArgumentException("Title is required."));

        var result = await _controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenDeleted()
    {
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeleteTaskAsync(taskId, _userId)).Returns(Task.CompletedTask);

        var result = await _controller.Delete(taskId);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenTaskMissing()
    {
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeleteTaskAsync(taskId, _userId)).ThrowsAsync(new KeyNotFoundException());

        var result = await _controller.Delete(taskId);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    private static ControllerContext BuildControllerContext(Guid userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }
}
