using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.DTOs
{
    public class VehicleDto
    {
        public int VehicleId { get; set; }
        public string VehicleName { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public decimal RatePerHour { get; set; }
        public decimal RatePerKm { get; set; }
        public decimal PricePerDay { get; set; }
        public string Currency { get; set; } = "INR";
        public int SeatingCapacity { get; set; }
        public int AvailableSeats => SeatingCapacity;
        public decimal Rating { get; set; }
        public string? City { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public bool DriverIncluded { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int? DurationMinutes { get; set; }
        public int Stops { get; set; }
        public string? BaggageAllowance { get; set; }
        public string? SeatClass { get; set; }
        public string PricingUnit { get; set; } = "per day";
        public bool GearIncluded { get; set; }
        public bool InstantConfirmation { get; set; } = true;
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class CreateVehicleDto
    {
        [Required]
        [MaxLength(150)]
        public string VehicleName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string VehicleType { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal RatePerHour { get; set; }

        [Range(0, double.MaxValue)]
        public decimal RatePerKm { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PricePerDay { get; set; }

        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

        [Range(1, 60)]
        public int SeatingCapacity { get; set; } = 4;

        [Range(1, 60)]
        public int? AvailableSeats { get; set; }

        [Range(0, 5)]
        public decimal Rating { get; set; } = 4.5m;

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(30)]
        public string? FuelType { get; set; }

        [MaxLength(30)]
        public string? Transmission { get; set; }

        public bool DriverIncluded { get; set; } = true;

        [MaxLength(150)]
        public string? Origin { get; set; }

        [MaxLength(150)]
        public string? Destination { get; set; }

        [Range(0, 20000)]
        public int? DurationMinutes { get; set; }

        [Range(0, 10)]
        public int Stops { get; set; }

        [MaxLength(150)]
        public string? BaggageAllowance { get; set; }

        [MaxLength(60)]
        public string? SeatClass { get; set; }

        [MaxLength(30)]
        public string PricingUnit { get; set; } = "per day";

        public bool GearIncluded { get; set; }
        public bool InstantConfirmation { get; set; } = true;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; } = true;
    }

    public class VehicleFilterDto : PaginationQueryDto
    {
        public string? Search { get; set; }
        public string? SearchTerm { get; set; }
        public string? VehicleType { get; set; }
        public string? City { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? PricingUnit { get; set; }
        public int? MaxStops { get; set; }
        public int? MinSeats { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MaxRatePerHour { get; set; }
        public decimal? MaxRatePerKm { get; set; }
        public decimal? MaxPricePerDay { get; set; }
        public decimal? MinRating { get; set; }
        public bool? DriverIncluded { get; set; }
        public bool? GearIncluded { get; set; }
        public bool? InstantConfirmation { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool? OnlyAvailable { get; set; } = true;
    }
}