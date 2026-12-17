using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.Models
{
    public class WishlistItem
    {
        [Key]
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        /// <summary>
        /// Saved item category: Hotel, Package, or Vehicle.
        /// </summary>
        [Required]
        [MaxLength(30)]
        public string ItemType { get; set; } = string.Empty;

        public int ItemId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
