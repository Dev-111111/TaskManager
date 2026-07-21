using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManager.Models
{
    public class TodoTask
    {
        [Key] // Tells EF Core this is the Primary Key
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Foreign Key
        public int CategoryId { get; set; }

        [ValidateNever]
        // Navigation Property: A task belongs to one category
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        [ValidateNever]
        // New Relationship: Link to IdentityUser
        public string UserId { get; set; } = string.Empty;

        [ValidateNever]
        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }

        [Required(ErrorMessage = "Due Date is required")]
        public DateTime DueDate { get; set; } 
    }
}
