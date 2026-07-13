using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManager.Models;

namespace TaskManager.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync(string userId);
        Task<Category?> GetCategoryByIdAsync(int id, string userId);
        Task DeleteCategoryAsync(int id, string userId);
        Task CreateCategoryAsync(Category category);

    }
}
