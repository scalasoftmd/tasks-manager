using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TasksManager.Domain.Interfaces;
using TasksManager.Infrastructure.Data;
using TasksManager.Infrastructure.Repositories;
using TasksManager.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TasksDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))); // or UseSqlite/UseSqlServer depending on your DB

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// ✅ Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TasksManager API",
        Version = "v1",
        Description = "API for managing tasks",
    });
});

var app = builder.Build();

// ✅ Enable Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "TasksManager API v1");
        options.RoutePrefix = string.Empty; // open Swagger at root URL
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
