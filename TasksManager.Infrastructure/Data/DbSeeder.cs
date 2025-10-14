using TasksManager.Domain.Models;

namespace TasksManager.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(TasksDbContext context)
    {
        // Only seed if DB is empty
        if (!context.Tasks.Any())
        {
            var tasks = new List<TaskItem>
            {
                new() { Title = "Fix login bug", Description = "Resolve login issue in Blazor client", IsCompleted = false },
                new() { Title = "Add PostgreSQL support", Description = "Replace in-memory DB with PostgreSQL", IsCompleted = true },
                new() { Title = "Write unit tests", Description = "Add tests for TaskService", IsCompleted = false },
                new() { Title = "Polish UI", Description = "Improve task list and status icons", IsCompleted = false },
            };

            context.Tasks.AddRange(tasks);
            await context.SaveChangesAsync();
        }
    }
}
