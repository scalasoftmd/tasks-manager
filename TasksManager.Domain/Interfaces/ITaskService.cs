using TasksManager.Domain.Models;

namespace TasksManager.Domain.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken ct = default);
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TaskItem> CreateAsync(TaskItem item, CancellationToken ct = default);
    Task UpdateAsync(TaskItem item, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task MarkCompletedAsync(int id, CancellationToken ct = default);
}