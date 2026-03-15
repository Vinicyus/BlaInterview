using BlaInterview.Application.DTOs;
using BlaInterview.Application.Interfaces;
using BlaInterview.Domain.Entities;
using BlaInterview.Domain.Enums;
using BlaInterview.Domain.Interfaces;

namespace BlaInterview.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync(Guid userId)
    {
        var tasks = await _taskRepository.GetAllByUserIdAsync(userId);
        return tasks.Select(MapToDto);
    }

    public async Task<TaskDto?> GetTaskByIdAsync(Guid id, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null || task.UserId != userId)
            return null;

        return MapToDto(task);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");

        if (dto.Title.Length > 200)
            throw new ArgumentException("Title must be 200 characters or fewer.");

        if (dto.DueDate == default)
            throw new ArgumentException("DueDate is required.");

        if (!Enum.TryParse<TaskItemStatus>(dto.Status, true, out var status))
            status = TaskItemStatus.Pending;

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            Status = status,
            DueDate = dto.DueDate,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _taskRepository.CreateAsync(task);
        return MapToDto(created);
    }

    public async Task<TaskDto> UpdateTaskAsync(Guid id, UpdateTaskDto dto, Guid userId)
    {
        var existing = await _taskRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Task {id} not found.");

        if (existing.UserId != userId)
            throw new UnauthorizedAccessException("You do not have permission to update this task.");

        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");

        if (dto.Title.Length > 200)
            throw new ArgumentException("Title must be 200 characters or fewer.");

        if (!Enum.TryParse<TaskItemStatus>(dto.Status, true, out var status))
            throw new ArgumentException($"Invalid status value: {dto.Status}.");

        existing.Title = dto.Title.Trim();
        existing.Description = dto.Description?.Trim() ?? string.Empty;
        existing.Status = status;
        existing.DueDate = dto.DueDate;
        existing.UpdatedAt = DateTime.UtcNow;

        var updated = await _taskRepository.UpdateAsync(existing);
        return MapToDto(updated);
    }

    public async Task DeleteTaskAsync(Guid id, Guid userId)
    {
        var existing = await _taskRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Task {id} not found.");

        if (existing.UserId != userId)
            throw new UnauthorizedAccessException("You do not have permission to delete this task.");

        await _taskRepository.DeleteAsync(id);
    }

    private static TaskDto MapToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status.ToString(),
        DueDate = task.DueDate,
        UserId = task.UserId,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt
    };
}
