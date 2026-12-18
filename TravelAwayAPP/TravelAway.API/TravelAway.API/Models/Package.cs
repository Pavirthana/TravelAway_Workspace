using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAway.API.Models
{
    public class Package
    {
        [Key]
        public int PackageId { get; set; }

        [Required]
        [MaxLength(150)]
        public string PackageName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ImageSrc { get; set; }

        [NotMapped]
        public string? ImageUrl
        {
            get => ImageSrc;
            set => ImageSrc = value;
        }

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

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [NotMapped]
        public decimal PricePerPerson
        {
            get => Price;
            set => Price = value;
        }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

        [Required]
        [MaxLength(50)]
        public string PackageType { get; set; } = string.Empty;

        [Required]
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

        [Column(TypeName = "decimal(3,2)")]
        [Range(0, 5)]
        public decimal Rating { get; set; } = 4.5m;

        [MaxLength(500)]
        public string? Tags { get; set; }

        [MaxLength(40)]
        public string Tier { get; set; } = "Mid-Range";

        public string? ItineraryLegs { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsAvailable { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}