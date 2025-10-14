using TasksManager.Domain.Interfaces;
using TasksManager.Domain.Models;

namespace TasksManager.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repo;

    public TaskService(ITaskRepository repo) => _repo = repo;

    public async Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken ct = default) =>
        await _repo.GetAllAsync(ct);

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _repo.GetByIdAsync(id, ct);

    public async Task<TaskItem> CreateAsync(TaskItem item, CancellationToken ct = default) =>
        await _repo.AddAsync(item, ct);

    public async Task UpdateAsync(TaskItem item, CancellationToken ct = default) =>
        await _repo.UpdateAsync(item, ct);

    public async Task DeleteAsync(int id, CancellationToken ct = default) =>
        await _repo.DeleteAsync(id, ct);

    public async Task MarkCompletedAsync(int id, CancellationToken ct = default)
    {
        var task = await _repo.GetByIdAsync(id, ct);
        if (task is null) return;
        task.IsCompleted = true;
        task.CompletedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(task, ct);
    }
}