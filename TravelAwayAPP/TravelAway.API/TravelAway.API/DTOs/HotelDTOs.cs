using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.DTOs
{
    public class HotelDto
    {
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
        public int Rating { get; set; }
        public decimal Price { get; set; }
        public decimal PricePerNight => Price;
        public string Currency { get; set; } = "INR";
        public string? Amenities { get; set; }
        public string? ContactNumber { get; set; }
        public string? ImageUrl { get; set; }
        public int MaxGuestsPerRoom { get; set; }
        public int AvailableRooms { get; set; }
        public string PropertyType { get; set; } = "Hotel";
        public decimal GuestReviewScore { get; set; } = 8.5m;
        public bool FreeCancellation { get; set; } = true;
        public bool PayAtProperty { get; set; }
        public bool BreakfastIncluded { get; set; }
        public bool HasWifi { get; set; } = true;
        public bool HasPool { get; set; }
        public bool BeachAccess { get; set; }
        public bool FamilyRooms { get; set; }
        public bool PetFriendly { get; set; }
        public string? RoomOptions { get; set; }
        public string CheckInTime { get; set; } = "14:00";
        public string CheckOutTime { get; set; } = "11:00";
        public bool IsAvailable { get; set; }
    }

    public class CreateHotelDto
    {
        [Required]
        [MaxLength(150)]
        public string HotelName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        public string? Description { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; } = 3;

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? PricePerNight { get; set; }

        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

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

        [MaxLength(60)]
        public string PropertyType { get; set; } = "Hotel";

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

        public bool IsAvailable { get; set; } = true;
    }

    public class HotelFilterDto : PaginationQueryDto
    {
        public string? Search { get; set; }
        public string? SearchTerm { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? PropertyType { get; set; }
        public int? MinRating { get; set; }
        public decimal? MinReviewScore { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? Guests { get; set; }
        public int? Rooms { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string? Amenity { get; set; }
        public bool? FreeCancellation { get; set; }
        public bool? PayAtProperty { get; set; }
        public bool? BreakfastIncluded { get; set; }
        public bool? HasWifi { get; set; }
        public bool? HasPool { get; set; }
        public bool? BeachAccess { get; set; }
        public bool? FamilyRooms { get; set; }
        public bool? PetFriendly { get; set; }
        public bool? OnlyAvailable { get; set; } = true;
    }
}