using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class Category
    {
            public int Id { get; set; }

            [Required]
            [StringLength(50)]
            public string Name { get; set; }

            // Navigation Property: A category can have many tasks
            public ICollection<TodoTask> TodoTasks { get; set; } = new List<TodoTask>();
    
    }
}

