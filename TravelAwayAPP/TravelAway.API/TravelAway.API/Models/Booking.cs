using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAway.API.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [NotMapped]
        public int Id
        {
            get => BookingId;
            set => BookingId = value;
        }

        [Required]
        [MaxLength(50)]
        public string BookingReference { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        /// <summary>
        /// Booked item category: Hotel, Package, or Vehicle.
        /// </summary>
        [Required]
        [MaxLength(30)]
        public string ItemType { get; set; } = "Package";

        /// <summary>
        /// Identifier of the booked Hotel, Package, or Vehicle.
        /// </summary>
        public int ItemId { get; set; }

        [NotMapped]
        public string BookingType
        {
            get => ItemType;
            set => ItemType = value;
        }

        public int? PackageId { get; set; }

        public Package? Package { get; set; }

        public int? HotelId { get; set; }

        public Hotel? Hotel { get; set; }

        public int? VehicleId { get; set; }

        public Vehicle? Vehicle { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [Range(1, 50)]
        public int Adults { get; set; } = 1;

        [Range(0, 50)]
        public int Children { get; set; }

        [Range(1, 100)]
        public int GuestCount { get; set; } = 1;

        [Range(1, 50)]
        public int? RoomsCount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal ServiceFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

        /// <summary>
        /// Booking lifecycle state: Pending, Confirmed, Cancelled.
        /// </summary>
        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Confirmed";

        [MaxLength(1000)]
        public string? SpecialRequests { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
