using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.DTOs
{
    public class PackageDto
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public string? ImageSrc { get; set; }
        public string? ImageUrl => ImageSrc;
        public int CategoryId { get; set; }
        public string Descriptions { get; set; } = string.Empty;
        public string PlacesToVisit { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? Country { get; set; }
        public int NumberOfDays { get; set; }
        public int NumberOfNights { get; set; }
        public decimal Price { get; set; }
        public decimal PricePerPerson => Price;
        public string Currency { get; set; } = "INR";
        public string PackageType { get; set; } = string.Empty;
        public string Accommodation { get; set; } = "Available";
        public DateTime? AvailableFrom { get; set; }
        public DateTime? AvailableTo { get; set; }
        public int MinGuests { get; set; }
        public int MaxGuests { get; set; }
        public int AvailableSeats { get; set; }
        public decimal Rating { get; set; }
        public string? Tags { get; set; }
        public string Tier { get; set; } = "Mid-Range";
        public string? ItineraryLegs { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreatePackageDto
    {
        [Required]
        [MaxLength(150)]
        public string PackageName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ImageSrc { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; } = 1;

        [Required]
        public string Descriptions { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string PlacesToVisit { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Destination { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [Range(1, 365)]
        public int NumberOfDays { get; set; }

        [Range(0, 365)]
        public int NumberOfNights { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? PricePerPerson { get; set; }

        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

        [Required]
        [MaxLength(50)]
        public string PackageType { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Accommodation { get; set; } = "Available";

        public DateTime? AvailableFrom { get; set; }
        public DateTime? AvailableTo { get; set; }

        [Range(1, 100)]
        public int MinGuests { get; set; } = 1;

        [Range(1, 100)]
        public int MaxGuests { get; set; } = 10;

        [Range(0, 1000)]
        public int AvailableSeats { get; set; } = 20;

        [Range(0, 5)]
        public decimal Rating { get; set; } = 4.5m;

        [MaxLength(500)]
        public string? Tags { get; set; }

        [MaxLength(40)]
        public string Tier { get; set; } = "Mid-Range";

        public string? ItineraryLegs { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsAvailable { get; set; } = true;
    }

    public class PackageFilterDto : PaginationQueryDto
    {
        public string? Search { get; set; }
        public string? SearchTerm { get; set; }
        public string? PackageType { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Destination { get; set; }
        public string? Tag { get; set; }
        public string? Tier { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinDays { get; set; }
        public int? MaxDays { get; set; }
        public int? Guests { get; set; }
        public DateTime? TravelStartDate { get; set; }
        public DateTime? TravelEndDate { get; set; }
        public decimal? MinRating { get; set; }
        public bool? FeaturedOnly { get; set; }
        public bool? ActiveOnly { get; set; } = true;
    }
}