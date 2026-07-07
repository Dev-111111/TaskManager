using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Controllers
{
    public class TodoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------------------------------------------
        // READ: GET /Todo/Index
        // ---------------------------------------------------
        public async Task<IActionResult> Index()
        {
            // Fetch all tasks from the database asynchronously
            var tasks = await _context.TodoTasks
                                .Include(t => t.Category)
                                .ToListAsync();

            // Pass the data (the Model) to the View
            return View(tasks);
        }

        // ---------------------------------------------------
        // CREATE: GET /Todo/Create (Shows the empty form)
        // ---------------------------------------------------
        public IActionResult Create()
        {
            var viewModel = new TodoTaskFormViewModel
            {
                TodoTask = new TodoTask(),
                // Convert categories from DB into a SelectList for the dropdown
                Categories = new SelectList(_context.Categories, "Id", "Name")
            };

            return View(viewModel);
        }

        // ---------------------------------------------------
        // CREATE: POST /Todo/Create (Handles the form submission)
        // ---------------------------------------------------
        [HttpPost] // This tells ASP.NET to only route POST requests here
        [ValidateAntiForgeryToken] // Security measure against cross-site request forgery
        public async Task<IActionResult> Create(TodoTaskFormViewModel viewModel)
        {
            // ModelState.IsValid checks if the submitted data matches our 
            // validation rules (e.g., [Required] on the Title property)
            if (ModelState.IsValid)
            {
                _context.TodoTasks.Add(viewModel.TodoTask); // Stages the insert
                await _context.SaveChangesAsync(); // Executes the SQL INSERT

                // Redirect back to the list of tasks
                return RedirectToAction(nameof(Index));
            }

            // GOTCHA: If validation failed, we must repopulate the dropdown 
            // before sending the ViewModel back to the View!
            viewModel.Categories = new SelectList(_context.Categories, "Id", "Name");

            // If validation failed, return the form so the user can fix errors
            return View(viewModel);
        }

        // ---------------------------------------------------
        // UPDATE: GET /Todo/Edit/5
        // ---------------------------------------------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // Find the specific task in the database
            var task = await _context.TodoTasks.FindAsync(id);
            if (task == null) return NotFound();

            // 2. Populate the ViewModel
            var viewModel = new TodoTaskFormViewModel
            {
                TodoTask = task,
                // The 4th parameter pre-selects the task's current category in the dropdown
                Categories = new SelectList(_context.Categories, "Id", "Name", task.CategoryId)
            };

            return View(viewModel); // Pass the task to the Edit view
        }

        // ---------------------------------------------------
        // UPDATE: POST /Todo/Edit/5
        // ---------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoTaskFormViewModel viewModel)
        {
            // Security check: ensure the URL ID matches the hidden field ID
            if (id != viewModel.TodoTask.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Tell EF Core this entity has been modified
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

            // GOTCHA: Validation failed. Repopulate the dropdown before returning the view!
            viewModel.Categories = new SelectList(_context.Categories, "Id", "Name", viewModel.TodoTask.CategoryId);

            return View(viewModel);
        }

        // Helper method used in the catch block above (standard MVC pattern)
        private bool TodoTaskExists(int id)
        {
            return _context.TodoTasks.Any(e => e.Id == id);
        }

        // ---------------------------------------------------
        // DELETE: GET /Todo/Delete/5 (Shows confirmation page)
        // ---------------------------------------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            // FirstOrDefaultAsync is great for finding an item and returning null if not found
            var task = await _context.TodoTasks.FirstOrDefaultAsync(m => m.Id == id);

            if (task == null) return NotFound();

            return View(task);
        }

        // ---------------------------------------------------
        // DELETE: POST /Todo/Delete/5 (Performs the actual delete)
        // ---------------------------------------------------
        [HttpPost, ActionName("Delete")] // ActionName allows the URL to be /Todo/Delete but the C# method to be named differently
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.TodoTasks.FindAsync(id);
            if (task != null)
            {
                _context.TodoTasks.Remove(task); // Stages the delete
                await _context.SaveChangesAsync(); // Executes the SQL DELETE
            }

            return RedirectToAction(nameof(Index));
        }
    }
}