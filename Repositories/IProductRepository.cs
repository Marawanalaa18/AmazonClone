using AmazonClone.Models;

namespace AmazonClone.Repositories
{
    /// <summary>
    /// Interface for product data access operations
    /// </summary>
    public interface IProductRepository
    {
        // Read operations
        Task<Product?> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllProductsAsync();
        Task<List<Product>> GetActiveProductsAsync();
        Task<List<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<List<Product>> GetProductsByBrandAsync(int brandId);
        Task<Product?> GetProductBySkuAsync(string sku);
        
        // Search and filter
        Task<List<Product>> SearchProductsAsync(string searchTerm);
        Task<List<Product>> FilterProductsAsync(
            int? categoryId = null,
            int? brandId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool activeOnly = true);
        
        // Sorting
        Task<List<Product>> GetSortedProductsAsync(
            List<Product> products,
            string sortBy = "name",
            bool sortDescending = false);
        
        // Related products
        Task<List<Product>> GetRelatedProductsAsync(int productId, int count = 5);
        
        // Stock management
        Task<int> GetStockQuantityAsync(int productId);
        Task<bool> IsProductAvailableAsync(int productId, int quantity);
        
        // Create/Update/Delete
        Task<int> AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        
        // Bulk operations
        Task<List<Product>> GetProductsWithDetailsAsync(List<int> productIds);
    }
}
