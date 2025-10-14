using Microsoft.EntityFrameworkCore;
using TasksManager.Domain.Models;
using TasksManager.Infrastructure.Data;
using TasksManager.Infrastructure.Repositories;
using Xunit;

namespace TasksManager.Tests.Infrastructure;

public class TaskRepositoryTests
{
    private TasksDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<TasksDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TasksDbContext(options);
    }

    [Fact]
    public async Task AddTask_ShouldAddTask()
    {
        var context = GetInMemoryDb();
        var repo = new TaskRepository(context);

        var task = new TaskItem { Title = "Test Task" };
        await repo.AddAsync(task);

        var allTasks = await repo.GetAllAsync();
        Assert.Single(allTasks);
        Assert.Equal("Test Task", allTasks.First().Title);
    }

    [Fact]
    public async Task DeleteTask_ShouldRemoveTask()
    {
        var context = GetInMemoryDb();
        var repo = new TaskRepository(context);

        var task = new TaskItem { Title = "Delete Me" };
        await repo.AddAsync(task);

        await repo.DeleteAsync(task.Id);
        var allTasks = await repo.GetAllAsync();
        Assert.Empty(allTasks);
    }
}
