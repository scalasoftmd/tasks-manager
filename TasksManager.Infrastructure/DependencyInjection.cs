using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TasksManager.Domain.Interfaces;
using TasksManager.Infrastructure.Data;
using TasksManager.Infrastructure.Repositories;
using TasksManager.Infrastructure.Services;

namespace TasksManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TasksDbContext>(options =>
            options.UseNpgsql(connectionString)); // PostgreSQL provider

        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ITaskService, TaskService>();

    services.AddHostedService<TaskArchiverService>();
    return services;
    }
}
