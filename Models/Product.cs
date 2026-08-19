namespace AmazonClone.Models
{
    /// <summary>
    /// Represents a product in the e-commerce store
    /// </summary>
    public class Product : BaseEntity
    {
        /// <summary>
        /// Product name
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Product description
        /// </summary>
        public required string Description { get; set; }

        /// <summary>
        /// Original product price
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Discounted price (if any)
        /// </summary>
        public decimal? DiscountPrice { get; set; }

        /// <summary>
        /// Get the effective price (discount price if available, otherwise original price)
        /// </summary>
        public decimal EffectivePrice => DiscountPrice.HasValue && DiscountPrice > 0 ? DiscountPrice.Value : Price;

        /// <summary>
        /// Get discount percentage
        /// </summary>
        public decimal? DiscountPercentage
        {
            get
            {
                if (DiscountPrice.HasValue && DiscountPrice > 0 && Price > 0)
                {
                    return ((Price - DiscountPrice.Value) / Price) * 100;
                }
                return null;
            }
        }

        /// <summary>
        /// Available stock quantity
        /// </summary>
        public int StockQuantity { get; set; }

        /// <summary>
        /// Product SKU (Stock Keeping Unit)
        /// </summary>
        public required string SKU { get; set; }

        /// <summary>
        /// Foreign key to Category
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Category navigation property
        /// </summary>
        public required Category Category { get; set; }

        /// <summary>
        /// Foreign key to Brand
        /// </summary>
        public int BrandId { get; set; }

        /// <summary>
        /// Brand navigation property
        /// </summary>
        public required Brand Brand { get; set; }

        /// <summary>
        /// Product primary image URL
        /// </summary>
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Additional product images (comma-separated URLs)
        /// </summary>
        public string? AdditionalImages { get; set; }

        /// <summary>
        /// Average rating (1-5)
        /// </summary>
        public decimal? AverageRating { get; set; }

        /// <summary>
        /// Total number of reviews
        /// </summary>
        public int ReviewCount { get; set; }

        /// <summary>
        /// Is the product active/visible
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Reviews for this product
        /// </summary>
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        /// <summary>
        /// Cart items containing this product
        /// </summary>
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        /// <summary>
        /// Order items containing this product
        /// </summary>
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Wishlist items containing this product
        /// </summary>
        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
}
