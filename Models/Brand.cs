namespace AmazonClone.Models
{
    /// <summary>
    /// Represents a product brand
    /// </summary>
    public class Brand : BaseEntity
    {
        /// <summary>
        /// Brand name
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Brand description
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Brand logo URL
        /// </summary>
        public string? LogoUrl { get; set; }

        /// <summary>
        /// Products under this brand
        /// </summary>
        public ICollection<Product> Products { get; set; } = new List<Product>();

        /// <summary>
        /// Is the brand active/visible
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
