using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.DTOs
{
    public class BookingDto
    {
        public int Id => BookingId;
        public int BookingId { get; set; }
        public string BookingReference { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string ItemType { get; set; } = "Package";
        public string BookingType => ItemType;
        public int ItemId { get; set; }
        public string? ItemName { get; set; }
        public int? PackageId { get; set; }
        public string? PackageName { get; set; }
        public int? HotelId { get; set; }
        public string? HotelName { get; set; }
        public int? VehicleId { get; set; }
        public string? VehicleName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int GuestCount { get; set; }
        public int? RoomsCount { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }
        public string Currency { get; set; } = "INR";
        public string Status { get; set; } = "Confirmed";
        public string? SpecialRequests { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    /// <summary>
    /// Request payload for creating a booking. Pricing fields are intentionally excluded:
    /// TotalPrice, ServiceFee, and TaxAmount are always computed server-side from catalog rates.
    /// </summary>
    public class CreateBookingDto
    {
        /// <summary>
        /// Optional for Admin callers only; for Customer tokens, identity is always derived from JWT claims.
        /// </summary>
        public int? CustomerId { get; set; }

        /// <summary>
        /// Item type: Hotel, Package, or Vehicle.
        /// </summary>
        [MaxLength(30)]
        public string? ItemType { get; set; }

        /// <summary>
        /// Alias for ItemType for backward compatibility.
        /// </summary>
        [MaxLength(30)]
        public string? BookingType { get; set; }

        /// <summary>
        /// Target HotelId, PackageId, or VehicleId matching ItemType.
        /// </summary>
        public int? ItemId { get; set; }

        public int? PackageId { get; set; }
        public int? HotelId { get; set; }
        public int? VehicleId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(1, 100)]
        public int? GuestCount { get; set; }

        [Range(1, 50)]
        public int Adults { get; set; } = 1;

        [Range(0, 50)]
        public int Children { get; set; }

        [Range(1, 50)]
        public int? RoomsCount { get; set; }

        [MaxLength(1000)]
        public string? SpecialRequests { get; set; }
    }

    public class UpdateBookingStatusDto
    {
        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = string.Empty;
    }

    public class BookingFilterDto : PaginationQueryDto
    {
        public int? CustomerId { get; set; }
        public string? ItemType { get; set; }
        public string? BookingType { get; set; }
        public string? Status { get; set; }
        public string? BookingReference { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? MinTotalPrice { get; set; }
        public decimal? MaxTotalPrice { get; set; }
    }
}
