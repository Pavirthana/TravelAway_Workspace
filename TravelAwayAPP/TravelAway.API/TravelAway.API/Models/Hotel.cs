using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAway.API.Models
{
    public class Hotel
    {
        [Key]
        public int HotelId { get; set; }

        [Required]
        [MaxLength(150)]
        public string HotelName { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; } = 3;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [NotMapped]
        public decimal PricePerNight
        {
            get => Price;
            set => Price = value;
        }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        public string? Description { get; set; }

        [MaxLength(500)]
        public string? Amenities { get; set; }

        [MaxLength(30)]
        public string? ContactNumber { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [Range(1, 20)]
        public int MaxGuestsPerRoom { get; set; } = 2;

        [Range(0, 10000)]
        public int AvailableRooms { get; set; } = 10;

        [Required]
        [MaxLength(60)]
        public string PropertyType { get; set; } = "Hotel";

        [Column(TypeName = "decimal(3,1)")]
        [Range(0, 10)]
        public decimal GuestReviewScore { get; set; } = 8.5m;

        public bool FreeCancellation { get; set; } = true;

        public bool PayAtProperty { get; set; }

        public bool BreakfastIncluded { get; set; }

        public bool HasWifi { get; set; } = true;

        public bool HasPool { get; set; }

        public bool BeachAccess { get; set; }

        public bool FamilyRooms { get; set; }

        public bool PetFriendly { get; set; }

        [MaxLength(400)]
        public string? RoomOptions { get; set; }

        [MaxLength(20)]
        public string CheckInTime { get; set; } = "14:00";

        [MaxLength(20)]
        public string CheckOutTime { get; set; } = "11:00";

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}