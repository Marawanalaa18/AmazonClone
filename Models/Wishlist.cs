using Microsoft.AspNetCore.Identity;

namespace AmazonClone.Models
{
    /// <summary>
    /// Represents a user's wishlist
    /// </summary>
    public class Wishlist : BaseEntity
    {
        /// <summary>
        /// User ID (ASP.NET Identity User)
        /// </summary>
        public required string UserId { get; set; }

        /// <summary>
        /// User navigation property
        /// </summary>
        public IdentityUser? User { get; set; }

        /// <summary>
        /// Wishlist items
        /// </summary>
        public ICollection<WishlistItem> Items { get; set; } = new List<WishlistItem>();

        /// <summary>
        /// Get total number of items in wishlist
        /// </summary>
        public int GetItemCount()
        {
            return Items.Count;
        }
    }
}
