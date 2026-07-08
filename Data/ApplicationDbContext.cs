using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { 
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
        }
    }
}
