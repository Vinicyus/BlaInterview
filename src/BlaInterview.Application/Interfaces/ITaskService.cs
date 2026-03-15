using BlaInterview.Application.DTOs;

namespace BlaInterview.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetAllTasksAsync(Guid userId);
    Task<TaskDto?> GetTaskByIdAsync(Guid id, Guid userId);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, Guid userId);
    Task<TaskDto> UpdateTaskAsync(Guid id, UpdateTaskDto dto, Guid userId);
    Task DeleteTaskAsync(Guid id, Guid userId);
}
