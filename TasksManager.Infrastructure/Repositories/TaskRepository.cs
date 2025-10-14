using Microsoft.EntityFrameworkCore;
using TasksManager.Domain.Interfaces;
using TasksManager.Domain.Models;
using TasksManager.Infrastructure.Data;

namespace TasksManager.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TasksDbContext _context;

    public TaskRepository(TasksDbContext context) => _context = context;

    public async Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Tasks.AsNoTracking().ToListAsync(ct);

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Tasks.FindAsync(new object[] { id }, ct);

    public async Task<TaskItem> AddAsync(TaskItem item, CancellationToken ct = default)
    {
        _context.Tasks.Add(item);
        await _context.SaveChangesAsync(ct);
        return item;
    }

    public async Task UpdateAsync(TaskItem item, CancellationToken ct = default)
    {
        _context.Tasks.Update(item);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await _context.Tasks.FindAsync(new object[] { id }, ct);
        if (existing is not null)
        {
            _context.Tasks.Remove(existing);
            await _context.SaveChangesAsync(ct);
        }
    }
}
