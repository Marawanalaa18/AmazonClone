using Microsoft.AspNetCore.Identity;

namespace AmazonClone.Models
{
    /// <summary>
    /// Represents a customer order
    /// </summary>
    public class Order : BaseEntity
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
        /// Order date
        /// </summary>
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Shipping address
        /// </summary>
        public required string ShippingAddress { get; set; }

        /// <summary>
        /// Shipping city
        /// </summary>
        public required string City { get; set; }

        /// <summary>
        /// Shipping postal code
        /// </summary>
        public required string PostalCode { get; set; }

        /// <summary>
        /// Shipping country
        /// </summary>
        public required string Country { get; set; }

        /// <summary>
        /// Total order amount (including shipping if applicable)
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Subtotal before shipping and tax
        /// </summary>
        public decimal Subtotal { get; set; }

        /// <summary>
        /// Shipping cost
        /// </summary>
        public decimal ShippingCost { get; set; } = 0;

        /// <summary>
        /// Tax amount
        /// </summary>
        public decimal TaxAmount { get; set; } = 0;

        /// <summary>
        /// Payment method used (e.g., "Cash on Delivery", "Card")
        /// </summary>
        public required string PaymentMethod { get; set; }

        /// <summary>
        /// Current order status
        /// </summary>
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        /// <summary>
        /// Order notes
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Order items
        /// </summary>
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Get total quantity of items in order
        /// </summary>
        public int GetTotalQuantity()
        {
            return Items.Sum(item => item.Quantity);
        }
    }

    /// <summary>
    /// Order status enumeration
    /// </summary>
    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Processing = 2,
        Shipped = 3,
        Delivered = 4,
        Cancelled = 5,
        Returned = 6
    }
}
