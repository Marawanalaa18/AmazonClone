using Microsoft.AspNetCore.Identity;

namespace AmazonClone.Models
{
    /// <summary>
    /// Represents a product review and rating
    /// </summary>
    public class Review : BaseEntity
    {
        /// <summary>
        /// Foreign key to Product
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product navigation property
        /// </summary>
        public required Product Product { get; set; }

        /// <summary>
        /// User ID (ASP.NET Identity User)
        /// </summary>
        public required string UserId { get; set; }

        /// <summary>
        /// User navigation property
        /// </summary>
        public IdentityUser? User { get; set; }

        /// <summary>
        /// Rating from 1 to 5
        /// </summary>
        public int Rating { get; set; }

        /// <summary>
        /// Review title
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Review content/description
        /// </summary>
        public required string Content { get; set; }

        /// <summary>
        /// Is the review verified (user purchased the product)
        /// </summary>
        public bool IsVerified { get; set; }

        /// <summary>
        /// Number of helpful votes
        /// </summary>
        public int HelpfulCount { get; set; } = 0;

        /// <summary>
        /// Number of unhelpful votes
        /// </summary>
        public int UnhelpfulCount { get; set; } = 0;

        /// <summary>
        /// Is the review approved by admin
        /// </summary>
        public bool IsApproved { get; set; } = false;
    }
}
