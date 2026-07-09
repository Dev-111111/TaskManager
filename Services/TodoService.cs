using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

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

        public async Task DeleteTaskAsync(int id, string userId)
        {
            var task = await GetTaskByIdAsync(id, userId);
            if (task != null)
            {
                _context.TodoTasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TodoTask>> GetAllTasksAsync(string userId)
        {
            return await _context.TodoTasks
                               .Include(t => t.Category)
                               .Where(t => t.UserId == userId)
                               .ToListAsync();
        }

        public async Task<TodoTask?> GetTaskByIdAsync(int id, string userId)
        {
            return await _context.TodoTasks
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task<bool> TaskExistsAsync(int id, string userId)
        {
            return await _context.TodoTasks.AnyAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task UpdateTaskAsync(TodoTask task)
        {
            _context.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}
