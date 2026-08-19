using AmazonClone.Models;

namespace AmazonClone.Repositories
{
    /// <summary>
    /// Interface for category data access operations
    /// </summary>
    public interface ICategoryRepository
    {
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<List<Category>> GetActiveCategoriesAsync();
        Task<List<Category>> GetParentCategoriesAsync();
        Task<List<Category>> GetChildCategoriesAsync(int parentId);
        Task<int> AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
    }
}
