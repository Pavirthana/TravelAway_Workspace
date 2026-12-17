using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.DTOs
{
    public class CreateReviewDto
    {
        [Required]
        [MaxLength(30)]
        public string ItemType { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ItemId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(2000)]
        public string Comment { get; set; } = string.Empty;
    }

    public class ReviewDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class ReviewSummaryDto
    {
        public string ItemType { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public decimal AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public IReadOnlyList<ReviewDto> Reviews { get; set; } = Array.Empty<ReviewDto>();
    }
}
