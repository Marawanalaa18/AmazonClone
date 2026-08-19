using Microsoft.AspNetCore.Identity;

namespace AmazonClone.Models
{
    /// <summary>
    /// Represents a shopping cart for a user
    /// </summary>
    public class Cart : BaseEntity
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
        /// Cart items
        /// </summary>
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

        /// <summary>
        /// Get total price of all items in cart
        /// </summary>
        public decimal GetTotal()
        {
            return Items.Sum(item => item.Product!.EffectivePrice * item.Quantity);
        }

        /// <summary>
        /// Get total quantity of items in cart
        /// </summary>
        public int GetTotalQuantity()
        {
            return Items.Sum(item => item.Quantity);
        }
    }
}
