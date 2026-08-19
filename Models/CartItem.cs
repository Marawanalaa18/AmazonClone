namespace AmazonClone.Models
{
    /// <summary>
    /// Represents an item in a shopping cart
    /// </summary>
    public class CartItem : BaseEntity
    {
        /// <summary>
        /// Foreign key to Cart
        /// </summary>
        public int CartId { get; set; }

        /// <summary>
        /// Cart navigation property
        /// </summary>
        public required Cart Cart { get; set; }

        /// <summary>
        /// Foreign key to Product
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product navigation property
        /// </summary>
        public required Product Product { get; set; }

        /// <summary>
        /// Quantity of the product in cart
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Price of the product at the time of adding to cart
        /// </summary>
        public decimal PriceAtAddTime { get; set; }

        /// <summary>
        /// Get the line total (price * quantity)
        /// </summary>
        public decimal GetLineTotal()
        {
            return Product.EffectivePrice * Quantity;
        }
    }
}
