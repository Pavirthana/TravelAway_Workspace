using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAway.API.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required]
        [MaxLength(150)]
        public string VehicleName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string VehicleType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal RatePerHour { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal RatePerKm { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal PricePerDay { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

        [Range(1, 60)]
        public int SeatingCapacity { get; set; } = 4;

        [NotMapped]
        public int AvailableSeats
        {
            get => SeatingCapacity;
            set => SeatingCapacity = value;
        }

        [Column(TypeName = "decimal(3,2)")]
        [Range(0, 5)]
        public decimal Rating { get; set; } = 4.5m;

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(30)]
        public string? FuelType { get; set; }

        [MaxLength(30)]
        public string? Transmission { get; set; }

        public bool DriverIncluded { get; set; } = true;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}