namespace AmazonClone.ViewModels
{
    /// <summary>
    /// ViewModel for displaying a product in list view
    /// </summary>
    public class ProductListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal EffectivePrice { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int BrandId { get; set; }
    }

    /// <summary>
    /// ViewModel for displaying a list of products with pagination
    /// </summary>
    public class ProductListViewModel
    {
        public List<ProductListItemViewModel> Products { get; set; } = new();
        public List<CategoryViewModel> Categories { get; set; } = new();
        public List<BrandViewModel> Brands { get; set; } = new();

        // Pagination
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 12;
        public int TotalItems { get; set; }

        // Filtering
        public int? SelectedCategoryId { get; set; }
        public int? SelectedBrandId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Sorting
        public string? SortBy { get; set; } = "name";
        public bool SortDescending { get; set; } = false;

        // Search
        public string? SearchTerm { get; set; }
    }

    /// <summary>
    /// ViewModel for displaying product details
    /// </summary>
    public class ProductDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal EffectivePrice { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public int StockQuantity { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? AdditionalImages { get; set; }
        public decimal? AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsActive { get; set; }

        // Related entities
        public CategoryViewModel? Category { get; set; }
        public BrandViewModel? Brand { get; set; }
        public List<RelatedProductViewModel> RelatedProducts { get; set; } = new();
        public List<ReviewViewModel> Reviews { get; set; } = new();

        // User actions
        public bool IsInCart { get; set; }
        public bool IsInWishlist { get; set; }
        public int CartItemQuantity { get; set; }
    }

    /// <summary>
    /// ViewModel for category display
    /// </summary>
    public class CategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int ProductCount { get; set; }
    }

    /// <summary>
    /// ViewModel for brand display
    /// </summary>
    public class BrandViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public int ProductCount { get; set; }
    }

    /// <summary>
    /// ViewModel for related/similar products
    /// </summary>
    public class RelatedProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal EffectivePrice { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? AverageRating { get; set; }
    }

    /// <summary>
    /// ViewModel for product reviews
    /// </summary>
    public class ReviewViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Title { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsVerified { get; set; }
        public int HelpfulCount { get; set; }
        public int UnhelpfulCount { get; set; }
        public bool IsApproved { get; set; }
    }
}
