namespace AmazonClone.ViewModels
{
    /// <summary>
    /// ViewModel for shopping cart display
    /// </summary>
    public class CartViewModel
    {
        public int CartId { get; set; }
        public List<CartItemViewModel> Items { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; } = 0;
        public decimal ShippingCost { get; set; } = 0;
        public decimal Total { get; set; }
    }

    /// <summary>
    /// ViewModel for individual cart item
    /// </summary>
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal EffectivePrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
        public int MaxStock { get; set; }
    }

    /// <summary>
    /// ViewModel for add to cart request
    /// </summary>
    public class AddToCartViewModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }

    /// <summary>
    /// ViewModel for update cart item
    /// </summary>
    public class UpdateCartItemViewModel
    {
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
    }
}
