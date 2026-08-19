namespace AmazonClone.ViewModels
{
    /// <summary>
    /// ViewModel for wishlist display
    /// </summary>
    public class WishlistViewModel
    {
        public int WishlistId { get; set; }
        public List<WishlistItemViewModel> Items { get; set; } = new();
        public int ItemCount => Items.Count;
    }

    /// <summary>
    /// ViewModel for individual wishlist item
    /// </summary>
    public class WishlistItemViewModel
    {
        public int WishlistItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public decimal EffectivePrice { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public DateTime AddedAt { get; set; }
        public int StockQuantity { get; set; }
        public decimal? AverageRating { get; set; }
    }

    /// <summary>
    /// ViewModel for add to wishlist request
    /// </summary>
    public class AddToWishlistViewModel
    {
        public int ProductId { get; set; }
    }
}
