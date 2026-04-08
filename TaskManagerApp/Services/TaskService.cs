using System.Text.Json;
using Microsoft.JSInterop;
using TaskManagerApp.Models;
using System.Linq;

namespace TaskManagerApp.Services
{
    public class TaskService
    {
        private readonly IJSRuntime _js;

        public List<TaskItem> Tasks { get; set; } = new();

        public TaskService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task LoadAsync()
        {
            var json = await _js.InvokeAsync<string>("taskStorage.get");

            if (!string.IsNullOrEmpty(json))
            {
                Tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
            }
        }

        public async Task SaveAsync()
        {
            var json = JsonSerializer.Serialize(Tasks);
            await _js.InvokeVoidAsync("taskStorage.set", json);
        }

        public async Task AddTask(TaskItem task)
        {
            Tasks.Add(task);
            await SaveAsync();
        }

        public async Task ToggleComplete(TaskItem task)
        {
            task.IsCompleted = !task.IsCompleted;
            await SaveAsync();
        }

        // public async Task MoveUp(int index)
        // {
        //     if (index <= -1) return;

        //     TaskItem temp = Tasks[index - 1];

        //     Tasks[index - 1] = Tasks[index];
        //     Tasks[index] = temp;

        //     await SaveAsync();
        // }

        // public async Task MoveDown(int index)
        // {
        //     if (index >= Tasks.Count - 1) return;

        //     TaskItem temp = Tasks[index + 1];

        //     Tasks[index + 1] = Tasks[index];
        //     Tasks[index] = temp;
            
        //     await SaveAsync();
        // }

        public async Task MoveUp(int index)
        {
            if (index <= 0 || index >= Tasks.Count)
                return;

            (Tasks[index - 1], Tasks[index]) = (Tasks[index], Tasks[index - 1]);
            await SaveAsync();
        }

        public async Task MoveDown(int index)
        {
            if (index < 0 || index >= Tasks.Count - 1)
                return;

            (Tasks[index + 1], Tasks[index]) = (Tasks[index], Tasks[index + 1]);
            await SaveAsync();
        }

        public async Task Remove(TaskItem task)
        {
            Tasks.Remove(task); 
            await SaveAsync();
        }
    }
}