using AmazonClone.Data;
using AmazonClone.Models;
using Microsoft.EntityFrameworkCore;

namespace AmazonClone.Repositories
{
    /// <summary>
    /// Repository for product data access operations
    /// Implements IProductRepository with Entity Framework Core
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get a product by ID with all related data
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Get all products
        /// </summary>
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
        }

        /// <summary>
        /// Get only active products
        /// </summary>
        public async Task<List<Product>> GetActiveProductsAsync()
        {
            return await _context.Products
                .Where(p => p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
        }

        /// <summary>
        /// Get products by category
        /// </summary>
        public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
        }

        /// <summary>
        /// Get products by brand
        /// </summary>
        public async Task<List<Product>> GetProductsByBrandAsync(int brandId)
        {
            return await _context.Products
                .Where(p => p.BrandId == brandId && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
        }

        /// <summary>
        /// Get product by SKU
        /// </summary>
        public async Task<Product?> GetProductBySkuAsync(string sku)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(p => p.SKU == sku);
        }

        /// <summary>
        /// Search products by name and description
        /// </summary>
        public async Task<List<Product>> SearchProductsAsync(string searchTerm)
        {
            var lowerSearchTerm = searchTerm.ToLower();

            return await _context.Products
                .Where(p => p.IsActive &&
                    (p.Name.ToLower().Contains(lowerSearchTerm) ||
                     p.Description.ToLower().Contains(lowerSearchTerm)))
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
        }

        /// <summary>
        /// Filter products by category, brand, and price range
        /// </summary>
        public async Task<List<Product>> FilterProductsAsync(
            int? categoryId = null,
            int? brandId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool activeOnly = true)
        {
            var query = _context.Products.AsQueryable();

            if (activeOnly)
                query = query.Where(p => p.IsActive);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandId == brandId);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice);

            return await query
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
        }

        /// <summary>
        /// Sort products by specified criteria
        /// </summary>
        public async Task<List<Product>> GetSortedProductsAsync(
            List<Product> products,
            string sortBy = "name",
            bool sortDescending = false)
        {
            var query = products.AsQueryable();

            switch (sortBy?.ToLower())
            {
                case "price":
                    query = sortDescending
                        ? query.OrderByDescending(p => p.EffectivePrice)
                        : query.OrderBy(p => p.EffectivePrice);
                    break;

                case "rating":
                    query = sortDescending
                        ? query.OrderByDescending(p => p.AverageRating ?? 0)
                        : query.OrderBy(p => p.AverageRating ?? 0);
                    break;

                case "newest":
                    query = sortDescending
                        ? query.OrderByDescending(p => p.CreatedAt)
                        : query.OrderBy(p => p.CreatedAt);
                    break;

                case "name":
                default:
                    query = sortDescending
                        ? query.OrderByDescending(p => p.Name)
                        : query.OrderBy(p => p.Name);
                    break;
            }

            return await Task.FromResult(query.ToList());
        }

        /// <summary>
        /// Get related products from the same category
        /// </summary>
        public async Task<List<Product>> GetRelatedProductsAsync(int productId, int count = 5)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return new List<Product>();

            return await _context.Products
                .Where(p => p.CategoryId == product.CategoryId &&
                           p.Id != productId &&
                           p.IsActive)
                .Include(p => p.Brand)
                .Take(count)
                .ToListAsync();
        }

        /// <summary>
        /// Get stock quantity for a product
        /// </summary>
        public async Task<int> GetStockQuantityAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            return product?.StockQuantity ?? 0;
        }

        /// <summary>
        /// Check if product is available in requested quantity
        /// </summary>
        public async Task<bool> IsProductAvailableAsync(int productId, int quantity)
        {
            var stockQuantity = await GetStockQuantityAsync(productId);
            return stockQuantity >= quantity;
        }

        /// <summary>
        /// Add a new product
        /// </summary>
        public async Task<int> AddProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product.Id;
        }

        /// <summary>
        /// Update an existing product
        /// </summary>
        public async Task UpdateProductAsync(Product product)
        {
            product.UpdatedAt = DateTime.UtcNow;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Delete a product
        /// </summary>
        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Get multiple products by their IDs
        /// </summary>
        public async Task<List<Product>> GetProductsWithDetailsAsync(List<int> productIds)
        {
            return await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
        }
    }
}
