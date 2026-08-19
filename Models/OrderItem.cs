namespace AmazonClone.Models
{
    /// <summary>
    /// Represents an item in an order
    /// </summary>
    public class OrderItem : BaseEntity
    {
        /// <summary>
        /// Foreign key to Order
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Order navigation property
        /// </summary>
        public required Order Order { get; set; }

        /// <summary>
        /// Foreign key to Product
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product navigation property
        /// </summary>
        public required Product Product { get; set; }

        /// <summary>
        /// Quantity ordered
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Unit price at the time of order
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Get the line total (unit price * quantity)
        /// </summary>
        public decimal GetLineTotal()
        {
            return UnitPrice * Quantity;
        }
    }
}
