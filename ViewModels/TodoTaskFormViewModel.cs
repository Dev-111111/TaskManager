using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections;
using System.Collections.Generic;
using TaskManager.Models; // Adjust to your actual namespace

namespace TaskManager.ViewModels
{
    public class TodoTaskFormViewModel
    {
        // The core entity we are creating or editing
        public TodoTask TodoTask { get; set; }

        // The data for the dropdown
        public IEnumerable<SelectListItem>? Categories { get; set; }
    }
}