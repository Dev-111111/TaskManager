using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManager.Models
{
    public class Category
    {
            public int Id { get; set; }

            [Required]
            [StringLength(50)]
            public string Name { get; set; }

            public string UserId { get; set; } = string.Empty;

            [ForeignKey("UserId")]
            public IdentityUser? User { get; set; }


            // Navigation Property: A category can have many tasks
            public ICollection<TodoTask> TodoTasks { get; set; } = new List<TodoTask>();
    
    }
}

