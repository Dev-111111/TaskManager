using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models;
using TaskManager.Services; 

namespace TaskManager.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        private readonly string? _currentUserId;

        // 1. Inject ICurrentUserService into the constructor
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ICurrentUserService currentUserService) : base(options)
        {
            // 2. Capture the UserId at the moment the DbContext is created for this HTTP request
            _currentUserId = currentUserService.GetUserId();
        }

        // This DbSet represents the physical table in your database
        public DbSet<TodoTask> TodoTasks { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // CRITICAL: Leave this base call here! 
            // It sets up the underlying ASP.NET Core Identity tables.
            base.OnModelCreating(builder);

            // Break the circular cascade path between Category and TodoTask
            builder.Entity<TodoTask>()
                .HasOne(t => t.Category)
                .WithMany(c => c.TodoTasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // This fixes the SQL Server loop error

            // 3. --- NEW: Global Query Filters for Tenant Isolation ---
            // EF Core will now silently append "WHERE UserId = @currentUserId" to EVERY query
            builder.Entity<TodoTask>()
                .HasQueryFilter(t => t.UserId == _currentUserId);

            builder.Entity<Category>()
                .HasQueryFilter(c => c.UserId == _currentUserId);
        }
    }
}