using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoTask>> GetAllTasksAsync();
        Task<TodoTask?> GetTaskByIdAsync(int id);
        Task CreateTaskAsync(TodoTask task);
        Task UpdateTaskAsync(TodoTask task);
        Task DeleteTaskAsync(int id);
        Task<bool> TaskExistsAsync(int id);
        Task<TaskSummaryViewModel> GetTaskSummaryAsync();
    }
}