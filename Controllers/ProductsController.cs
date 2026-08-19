using AmazonClone.Models;
using AmazonClone.Repositories;
using AmazonClone.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AmazonClone.Controllers
{
    /// <summary>
    /// Controller for handling product browsing, search, and filtering
    /// </summary>
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private const int PageSize = 12;

        public ProductsController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        /// <summary>
        /// Display list of products with filtering and pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(
            int? categoryId = null,
            int? brandId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? sortBy = "name",
            bool sortDescending = false,
            string? searchTerm = null,
            int page = 1)
        {
            try
            {
                // Get filtered products
                List<Product> products;

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    products = await _productRepository.SearchProductsAsync(searchTerm);
                }
                else
                {
                    products = await _productRepository.FilterProductsAsync(
                        categoryId, brandId, minPrice, maxPrice, activeOnly: true);
                }

                // Apply sorting
                products = await _productRepository.GetSortedProductsAsync(
                    products, sortBy, sortDescending);

                // Calculate pagination
                int totalItems = products.Count;
                int totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
                page = Math.Max(1, Math.Min(page, totalPages));

                // Get page data
                var pagedProducts = products
                    .Skip((page - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();

                // Map to ViewModels
                var productVMs = pagedProducts.Select(p => new ProductListItemViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    DiscountPrice = p.DiscountPrice,
                    EffectivePrice = p.EffectivePrice,
                    DiscountPercentage = p.DiscountPercentage,
                    ImageUrl = p.ImageUrl,
                    AverageRating = p.AverageRating,
                    ReviewCount = p.ReviewCount,
                    StockQuantity = p.StockQuantity,
                    IsActive = p.IsActive,
                    CategoryName = p.Category?.Name ?? "",
                    CategoryId = p.CategoryId,
                    BrandName = p.Brand?.Name ?? "",
                    BrandId = p.BrandId
                }).ToList();

                // Get categories and brands for filters
                var allProducts = await _productRepository.GetActiveProductsAsync();
                var categories = (await _categoryRepository.GetActiveCategoriesAsync())
                    .Where(c => c.ParentCategoryId == null) // Only parent categories
                    .Select(c => new CategoryViewModel
                    {
                        Id = c.Id,
                        Name = c.Name,
                        ImageUrl = c.ImageUrl,
                        ProductCount = allProducts.Count(p => p.CategoryId == c.Id)
                    })
                    .ToList();

                var brands = allProducts
                    .GroupBy(p => new { p.BrandId, p.Brand!.Name })
                    .Select(g => new BrandViewModel
                    {
                        Id = g.Key.BrandId,
                        Name = g.Key.Name,
                        ProductCount = g.Count()
                    })
                    .ToList();

                // Build ViewModel
                var viewModel = new ProductListViewModel
                {
                    Products = productVMs,
                    Categories = categories,
                    Brands = brands,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = PageSize,
                    SelectedCategoryId = categoryId,
                    SelectedBrandId = brandId,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    SortBy = sortBy,
                    SortDescending = sortDescending,
                    SearchTerm = searchTerm
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine($"Error in Products.Index: {ex.Message}");
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Display product details
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                // Get related products
                var relatedProducts = await _productRepository.GetRelatedProductsAsync(id, 5);

                // Map to ViewModel
                var viewModel = new ProductDetailsViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    DiscountPrice = product.DiscountPrice,
                    EffectivePrice = product.EffectivePrice,
                    DiscountPercentage = product.DiscountPercentage,
                    StockQuantity = product.StockQuantity,
                    SKU = product.SKU,
                    ImageUrl = product.ImageUrl,
                    AdditionalImages = product.AdditionalImages,
                    AverageRating = product.AverageRating,
                    ReviewCount = product.ReviewCount,
                    IsActive = product.IsActive,
                    Category = product.Category != null ? new CategoryViewModel
                    {
                        Id = product.Category.Id,
                        Name = product.Category.Name,
                        Description = product.Category.Description
                    } : null,
                    Brand = product.Brand != null ? new BrandViewModel
                    {
                        Id = product.Brand.Id,
                        Name = product.Brand.Name,
                        LogoUrl = product.Brand.LogoUrl
                    } : null,
                    RelatedProducts = relatedProducts.Select(p => new RelatedProductViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        EffectivePrice = p.EffectivePrice,
                        ImageUrl = p.ImageUrl,
                        AverageRating = p.AverageRating
                    }).ToList(),
                    Reviews = product.Reviews.Where(r => r.IsApproved).Select(r => new ReviewViewModel
                    {
                        Id = r.Id,
                        UserName = r.User?.UserName ?? "Anonymous",
                        Rating = r.Rating,
                        Title = r.Title,
                        Content = r.Content,
                        CreatedAt = r.CreatedAt,
                        IsVerified = r.IsVerified,
                        HelpfulCount = r.HelpfulCount,
                        UnhelpfulCount = r.UnhelpfulCount
                    }).ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Products.Details: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Search products via API (JSON response for autocomplete)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            {
                return Json(new { results = new List<object>() });
            }

            var products = await _productRepository.SearchProductsAsync(term);
            var results = products.Take(8).Select(p => new
            {
                id = p.Id,
                name = p.Name,
                price = p.EffectivePrice,
                image = p.ImageUrl
            }).ToList();

            return Json(new { results });
        }

        /// <summary>
        /// Get products by category (partial view)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ByCategory(int categoryId, int page = 1)
        {
            var products = await _productRepository.GetProductsByCategoryAsync(categoryId);
            var totalItems = products.Count;
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var pagedProducts = products
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(p => new ProductListItemViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPrice = p.DiscountPrice,
                    EffectivePrice = p.EffectivePrice,
                    ImageUrl = p.ImageUrl,
                    AverageRating = p.AverageRating,
                    ReviewCount = p.ReviewCount
                })
                .ToList();

            return PartialView("_ProductsList", pagedProducts);
        }
    }
}
