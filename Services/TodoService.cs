using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Services
{
    public class TodoService : ITodoService
    {
        private readonly ApplicationDbContext _context;

        public TodoService(ApplicationDbContext context) 
        {
           _context = context;
        }

        public async Task CreateTaskAsync(TodoTask task)
        {
            _context.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await GetTaskByIdAsync(id);
            if (task != null)
            {
                _context.TodoTasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TodoTask>> GetAllTasksAsync()
        {
            return await _context.TodoTasks
                               .Include(t => t.Category)
                               .ToListAsync();
        }

        public async Task<TodoTask?> GetTaskByIdAsync(int id)
        {
            return await _context.TodoTasks
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<bool> TaskExistsAsync(int id)
        {
            return await _context.TodoTasks.AnyAsync(e => e.Id == id);
        }

        public async Task UpdateTaskAsync(TodoTask task)
        {
            _context.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task<TaskSummaryViewModel> GetTaskSummaryAsync()
        {
            // Base query scoped to the tenant
            var userTasks = _context.TodoTasks;

            return new TaskSummaryViewModel
            {
                TotalTasks = await userTasks.CountAsync(),

                // Note: Adjust 'IsCompleted' and 'DueDate' to match the actual property names in your TodoTask model
                CompletedTasks = await userTasks.CountAsync(t => t.IsCompleted),

                PendingTasks = await userTasks.CountAsync(t => !t.IsCompleted),

                OverdueTasks = await userTasks.CountAsync(t => !t.IsCompleted && t.DueDate < DateTime.Today)
            };
        }
    }
}
