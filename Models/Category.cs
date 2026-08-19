namespace AmazonClone.Models
{
    /// <summary>
    /// Represents a product category
    /// </summary>
    public class Category : BaseEntity
    {
        /// <summary>
        /// Category name (e.g., Electronics, Computers, Phones)
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Category description
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Optional parent category ID for hierarchical categories
        /// </summary>
        public int? ParentCategoryId { get; set; }

        /// <summary>
        /// Parent category navigation property
        /// </summary>
        public Category? ParentCategory { get; set; }

        /// <summary>
        /// Child categories navigation property
        /// </summary>
        public ICollection<Category> ChildCategories { get; set; } = new List<Category>();

        /// <summary>
        /// Products in this category
        /// </summary>
        public ICollection<Product> Products { get; set; } = new List<Product>();

        /// <summary>
        /// Category image URL
        /// </summary>
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Display order for sorting
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Is the category active/visible
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
