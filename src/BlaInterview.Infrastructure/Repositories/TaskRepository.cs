using BlaInterview.Domain.Entities;
using BlaInterview.Domain.Enums;
using BlaInterview.Domain.Interfaces;
using BlaInterview.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace BlaInterview.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public TaskRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<TaskItem>> GetAllByUserIdAsync(Guid userId)
    {
        const string sql = @"
            SELECT Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt
            FROM Tasks WHERE UserId = @UserId ORDER BY CreatedAt DESC";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@UserId", userId);

        var tasks = new List<TaskItem>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            tasks.Add(MapFromReader(reader));

        return tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        const string sql = @"
            SELECT Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt
            FROM Tasks WHERE Id = @Id";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        const string sql = @"
            INSERT INTO Tasks (Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt)
            VALUES (@Id, @Title, @Description, @Status, @DueDate, @UserId, @CreatedAt, @UpdatedAt)";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", task.Id);
        command.Parameters.AddWithValue("@Title", task.Title);
        command.Parameters.AddWithValue("@Description", task.Description);
        command.Parameters.AddWithValue("@Status", (int)task.Status);
        command.Parameters.AddWithValue("@DueDate", task.DueDate);
        command.Parameters.AddWithValue("@UserId", task.UserId);
        command.Parameters.AddWithValue("@CreatedAt", task.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", task.UpdatedAt);

        await command.ExecuteNonQueryAsync();
        return task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        const string sql = @"
            UPDATE Tasks SET Title = @Title, Description = @Description,
                Status = @Status, DueDate = @DueDate, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Title", task.Title);
        command.Parameters.AddWithValue("@Description", task.Description);
        command.Parameters.AddWithValue("@Status", (int)task.Status);
        command.Parameters.AddWithValue("@DueDate", task.DueDate);
        command.Parameters.AddWithValue("@UpdatedAt", task.UpdatedAt);
        command.Parameters.AddWithValue("@Id", task.Id);

        await command.ExecuteNonQueryAsync();
        return task;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        const string sql = "DELETE FROM Tasks WHERE Id = @Id";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        const string sql = "SELECT COUNT(1) FROM Tasks WHERE Id = @Id";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var count = (int)(await command.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    private static TaskItem MapFromReader(SqlDataReader reader) => new()
    {
        Id = reader.GetGuid(0),
        Title = reader.GetString(1),
        Description = reader.GetString(2),
        Status = (TaskItemStatus)reader.GetInt32(3),
        DueDate = reader.GetDateTime(4),
        UserId = reader.GetGuid(5),
        CreatedAt = reader.GetDateTime(6),
        UpdatedAt = reader.GetDateTime(7)
    };
}
