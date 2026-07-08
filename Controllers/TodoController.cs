using Microsoft.AspNetCore.Authorization; // Added for Identity
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims; // Added to get the User ID
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Controllers
{
    // 1. Lock down the entire controller so only logged-in users can access it
    [Authorize]
    public class TodoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper method to get the current logged-in user's ID
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // ---------------------------------------------------
        // READ: GET /Todo/Index
        // ---------------------------------------------------
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            // 2. Filter: Only fetch tasks belonging to the current user
            var tasks = await _context.TodoTasks
                                .Include(t => t.Category)
                                .Where(t => t.UserId == userId)
                                .ToListAsync();

            return View(tasks);
        }

        // ---------------------------------------------------
        // CREATE: GET /Todo/Create
        // ---------------------------------------------------
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();

            var viewModel = new TodoTaskFormViewModel
            {
                TodoTask = new TodoTask(),
                // FILTER APPLIED: Only grab categories belonging to this user
                Categories = new SelectList(_context.Categories.Where(c => c.UserId == userId), "Id", "Name")
            };

            return View(viewModel);
        }

        // ---------------------------------------------------
        // CREATE: POST /Todo/Create
        // ---------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoTaskFormViewModel viewModel)
        {
            var userId = GetCurrentUserId();

            if (ModelState.IsValid)
            {
                // 3. Security: Explicitly set the UserId to the logged-in user
                // This prevents users from trying to assign tasks to someone else via HTML tampering
                viewModel.TodoTask.UserId = userId;

                _context.TodoTasks.Add(viewModel.TodoTask);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // FILTER APPLIED: Repopulate dropdown with ONLY this user's categories on validation failure
            viewModel.Categories = new SelectList(_context.Categories.Where(c => c.UserId == userId), "Id", "Name");
            return View(viewModel);
        }

        // ---------------------------------------------------
        // UPDATE: GET /Todo/Edit/5
        // ---------------------------------------------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();

            // 4. Security: Ensure the task exists AND belongs to the user
            var task = await _context.TodoTasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null) return NotFound();

            var viewModel = new TodoTaskFormViewModel
            {
                TodoTask = task,
                Categories = new SelectList(_context.Categories.Where(c => c.UserId ==userId), "Id", "Name", task.CategoryId)
            };

            return View(viewModel);
        }

        // ---------------------------------------------------
        // UPDATE: POST /Todo/Edit/5
        // ---------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoTaskFormViewModel viewModel)
        {
            if (id != viewModel.TodoTask.Id) return NotFound();

            // 5. Re-assign the UserId to ensure it wasn't tampered with in the form submission
            var userId = GetCurrentUserId();
            viewModel.TodoTask.UserId = userId;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(viewModel.TodoTask);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TodoTaskExists(viewModel.TodoTask.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            viewModel.Categories = new SelectList(_context.Categories.Where(c => c.UserId == userId), "Id", "Name", viewModel.TodoTask.CategoryId);
            return View(viewModel);
        }

        private bool TodoTaskExists(int id)
        {
            var userId = GetCurrentUserId();
            // Ensure existence check also respects user boundaries
            return _context.TodoTasks.Any(e => e.Id == id && e.UserId == userId);
        }

        // ---------------------------------------------------
        // DELETE: GET /Todo/Delete/5
        // ---------------------------------------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();

            // 6. Security: Ensure the user isn't trying to view the delete page for someone else's task
            var task = await _context.TodoTasks
                .Include(t => t.Category) // Optional: helpful if you want to display the category name on the delete confirmation page
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (task == null) return NotFound();

            return View(task);
        }

        // ---------------------------------------------------
        // DELETE: POST /Todo/Delete/5
        // ---------------------------------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();

            // 7. Security: Verify ownership one last time before deleting
            var task = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task != null)
            {
                _context.TodoTasks.Remove(task);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}