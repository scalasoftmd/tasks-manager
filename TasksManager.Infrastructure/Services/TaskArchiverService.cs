using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TasksManager.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace TasksManager.Infrastructure.Services;

public class TaskArchiverService : BackgroundService
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TaskArchiverService> _logger;

    public TaskArchiverService(ITaskService taskService, ILogger<TaskArchiverService> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Example: Archive tasks completed more than 30 days ago
                var tasks = await _taskService.GetAllAsync(stoppingToken);
                var oldTasks = tasks.Where(t => t.IsCompleted && t.CompletedAt < DateTime.UtcNow.AddDays(-30)).ToList();
                foreach (var task in oldTasks)
                {
                    // Archive logic here (e.g., move to archive table, set flag, etc.)
                    _logger.LogInformation($"Archiving task {task.Id}: {task.Title}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error archiving tasks");
            }
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}
