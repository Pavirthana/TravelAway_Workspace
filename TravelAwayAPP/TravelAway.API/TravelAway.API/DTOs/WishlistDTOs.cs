using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.DTOs
{
    public class ToggleWishlistDto
    {
        [Required]
        [MaxLength(30)]
        public string ItemType { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ItemId { get; set; }
    }

    public class WishlistItemDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string ItemType { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string? Location { get; set; }
        public decimal Price { get; set; }
        public string PriceLabel { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string? Badge { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class WishlistToggleResponseDto
    {
        public bool Saved { get; set; }
        public WishlistItemDto? Item { get; set; }
        public int? RemovedItemId { get; set; }
    }
}
