using Microsoft.AspNetCore.Authorization; // Added for Identity
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims; // Added to get the User ID
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.ViewModels;
using TaskManager.Services;

namespace TaskManager.Controllers
{
    // 1. Lock down the entire controller so only logged-in users can access it
    [Authorize]
    public class TodoController : Controller
    {
        private readonly ITodoService _todoService;
        private readonly ICategoryService _categoryService;

        public TodoController(ITodoService todoService, ICategoryService categoryService)
        {
            _todoService = todoService;
            _categoryService = categoryService;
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
            var tasks = await _todoService.GetAllTasksAsync(userId);

            return View(tasks);
        }

        // ---------------------------------------------------
        // CREATE: GET /Todo/Create
        // ---------------------------------------------------
        public async Task<IActionResult> Create()
        {
            var userId = GetCurrentUserId();
            var categories = await _categoryService.GetAllCategoriesAsync(userId);

            var viewModel = new TodoTaskFormViewModel
            {
                TodoTask = new TodoTask(),
                // FILTER APPLIED: Only grab categories belonging to this user
                Categories = new SelectList(categories, "Id", "Name")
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
            var categories = await _categoryService.GetAllCategoriesAsync(userId);

            if (ModelState.IsValid)
            {
                // 3. Security: Explicitly set the UserId to the logged-in user
                // This prevents users from trying to assign tasks to someone else via HTML tampering
                viewModel.TodoTask.UserId = userId;

                await _todoService.CreateTaskAsync(viewModel.TodoTask);

                return RedirectToAction(nameof(Index));
            }

            // FILTER APPLIED: Repopulate dropdown with ONLY this user's categories on validation failure
            viewModel.Categories = new SelectList(categories, "Id", "Name");
            return View(viewModel);
        }

        // ---------------------------------------------------
        // UPDATE: GET /Todo/Edit/5
        // ---------------------------------------------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            var categories = await _categoryService.GetAllCategoriesAsync(userId);

            // 4. Security: Ensure the task exists AND belongs to the user
            var task = await _todoService.GetTaskByIdAsync(id.Value, userId);

            if (task == null) return NotFound();

            var viewModel = new TodoTaskFormViewModel
            {
                TodoTask = task,
                Categories = new SelectList(categories, "Id", "Name", task.CategoryId)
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
            var categories = await _categoryService.GetAllCategoriesAsync(userId);
            viewModel.TodoTask.UserId = userId;

            if (ModelState.IsValid)
            {
                try
                {
                    await _todoService.UpdateTaskAsync(viewModel.TodoTask);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await TodoTaskExists(viewModel.TodoTask.Id))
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

            viewModel.Categories = new SelectList(categories, "Id", "Name", viewModel.TodoTask.CategoryId);
            return View(viewModel);
        }

        private async Task<bool> TodoTaskExists(int id)
        {
            var userId = GetCurrentUserId();
            // Ensure existence check also respects user boundaries
            return await _todoService.TaskExistsAsync(id, userId);
        }

        // ---------------------------------------------------
        // DELETE: GET /Todo/Delete/5
        // ---------------------------------------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();

            var task = await _todoService.GetTaskByIdAsync(id.Value, userId);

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
            
            await _todoService.DeleteTaskAsync(id, userId);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = GetCurrentUserId();

            // 2. Filter: Only fetch tasks belonging to the current user
            var tasks = await _todoService.GetTaskByIdAsync(id, userId);

            return View(tasks);
        }
    }
}