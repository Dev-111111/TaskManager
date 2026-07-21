using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManager.Services;

namespace TaskManager.ViewComponents
{
    // The [ViewComponent] attribute is optional if the class name ends in "ViewComponent", 
    // but it's good practice for clarity.
    [ViewComponent(Name = "TaskSummary")]
    public class TaskSummaryViewComponent : ViewComponent
    {
        private readonly ITodoService _todoService;

        public TaskSummaryViewComponent(ITodoService todoService)
        {
            _todoService = todoService;
        }

        // InvokeAsync is the engine of the ViewComponent
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Extract the UserId for tenant isolation
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                // Fallback for unauthenticated scenarios, though Authorize filters usually prevent this
                return Content("Unable to load task summary.");
            }

            var summary = await _todoService.GetTaskSummaryAsync();

            // Passes the model to the Default.cshtml view
            return View(summary);
        }
    }
}