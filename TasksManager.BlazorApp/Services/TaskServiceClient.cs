using TasksManager.Domain.Models;
using System.Net.Http.Json;

namespace TasksManager.BlazorApp.Services;

public class TaskServiceClient
{
    private readonly HttpClient _http;

    public TaskServiceClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<TaskItem>> GetTasksAsync()
        => await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new List<TaskItem>();

    public async Task<TaskItem?> GetTaskAsync(int id)
        => await _http.GetFromJsonAsync<TaskItem>($"api/tasks/{id}");

    public async Task CreateTaskAsync(TaskItem task)
        => await _http.PostAsJsonAsync("api/tasks", task);

    public async Task UpdateTaskAsync(TaskItem task)
        => await _http.PutAsJsonAsync($"api/tasks/{task.Id}", task);

    public async Task DeleteTaskAsync(int id)
        => await _http.DeleteAsync($"api/tasks/{id}");
}