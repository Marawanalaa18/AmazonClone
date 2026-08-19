namespace AmazonClone.Models
{
    /// <summary>
    /// Represents an item in a user's wishlist
    /// </summary>
    public class WishlistItem : BaseEntity
    {
        /// <summary>
        /// Foreign key to Wishlist
        /// </summary>
        public int WishlistId { get; set; }

        /// <summary>
        /// Wishlist navigation property
        /// </summary>
        public required Wishlist Wishlist { get; set; }

        /// <summary>
        /// Foreign key to Product
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product navigation property
        /// </summary>
        public required Product Product { get; set; }

        /// <summary>
        /// When the item was added to wishlist
        /// </summary>
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
