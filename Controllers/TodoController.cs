using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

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
            var tasks = await _context.TodoTasks.ToListAsync();

            // Pass the data (the Model) to the View
            return View(tasks);
        }

        // ---------------------------------------------------
        // CREATE: GET /Todo/Create (Shows the empty form)
        // ---------------------------------------------------
        public IActionResult Create()
        {
            return View();
        }

        // ---------------------------------------------------
        // CREATE: POST /Todo/Create (Handles the form submission)
        // ---------------------------------------------------
        [HttpPost] // This tells ASP.NET to only route POST requests here
        [ValidateAntiForgeryToken] // Security measure against cross-site request forgery
        public async Task<IActionResult> Create(TodoTask task)
        {
            // ModelState.IsValid checks if the submitted data matches our 
            // validation rules (e.g., [Required] on the Title property)
            if (ModelState.IsValid)
            {
                _context.Add(task); // Stages the insert
                await _context.SaveChangesAsync(); // Executes the SQL INSERT

                // Redirect back to the list of tasks
                return RedirectToAction(nameof(Index));
            }

            // If validation failed, return the form so the user can fix errors
            return View(task);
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

            return View(task); // Pass the task to the Edit view
        }

        // ---------------------------------------------------
        // UPDATE: POST /Todo/Edit/5
        // ---------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoTask task)
        {
            // Security check to ensure the ID in the URL matches the hidden ID in the form
            if (id != task.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Tell EF Core this entity has been modified
                _context.Update(task);
                await _context.SaveChangesAsync(); // Generate and run the SQL UPDATE

                return RedirectToAction(nameof(Index));
            }
            return View(task);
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