using Microsoft.EntityFrameworkCore;
using TasksManager.Domain.Models;
using TasksManager.Infrastructure.Data;
using TasksManager.Infrastructure.Repositories;
using TasksManager.Infrastructure.Services;
using Xunit;

namespace TasksManager.Tests.Infrastructure;

public class TaskServiceTests
{
    private TaskService GetService(out TasksDbContext context)
    {
        var options = new DbContextOptionsBuilder<TasksDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        context = new TasksDbContext(options);

        var repo = new TaskRepository(context);
        return new TaskService(repo);
    }

    [Fact]
    public async Task MarkCompleted_ShouldSetCompletedFlag()
    {
        var service = GetService(out var context);
        var task = new TaskItem { Title = "Complete Me" };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        await service.MarkCompletedAsync(task.Id);

        var updated = await service.GetByIdAsync(task.Id);
        Assert.True(updated!.IsCompleted);
        Assert.NotNull(updated.CompletedAt);
    }
}
