using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        /// <summary>
        /// Reviewed item category: Hotel, Package, or Vehicle.
        /// </summary>
        [Required]
        [MaxLength(30)]
        public string ItemType { get; set; } = string.Empty;

        public int ItemId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
