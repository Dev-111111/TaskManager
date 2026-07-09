using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManager.Models; 

namespace TaskManager.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoTask>> GetAllTasksAsync(string userId);
        Task<TodoTask?> GetTaskByIdAsync(int id, string userId);
        Task CreateTaskAsync(TodoTask task);
        Task UpdateTaskAsync(TodoTask task);
        Task DeleteTaskAsync(int id, string userId);
        Task<bool> TaskExistsAsync(int id, string userId);
    }
}