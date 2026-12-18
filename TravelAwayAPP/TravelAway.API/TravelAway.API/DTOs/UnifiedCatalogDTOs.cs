using System;
using System.Collections.Generic;

namespace TravelAway.API.DTOs
{
    /// <summary>
    /// Normalized multi-vertical catalog card DTO returned by /api/catalog/search and /api/catalog/{vertical}/{id}.
    /// </summary>
    public class UnifiedCatalogItemDto
    {
        public int Id { get; set; }
        public string Vertical { get; set; } = string.Empty; // "package" | "stay" | "transport"
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string? Description { get; set; }
        public string City { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Tier { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "INR";
        public string PricingUnit { get; set; } = "per person";
        public decimal Rating { get; set; }
        public decimal? ReviewScore { get; set; }
        public string? ImageUrl { get; set; }
        public IReadOnlyList<string> Tags { get; set; } = Array.Empty<string>();
        public string? Highlights { get; set; }
        public int AvailableCount { get; set; }
        public int MaxCapacity { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsAvailable { get; set; }

        // Package-specific metadata
        public int? NumberOfDays { get; set; }
        public int? NumberOfNights { get; set; }
        public string? Accommodation { get; set; }
        public IReadOnlyList<string> ItineraryLegs { get; set; } = Array.Empty<string>();

        // Stay-specific metadata
        public bool? FreeCancellation { get; set; }
        public bool? PayAtProperty { get; set; }
        public bool? BreakfastIncluded { get; set; }
        public bool? HasWifi { get; set; }
        public bool? HasPool { get; set; }
        public bool? BeachAccess { get; set; }
        public bool? FamilyRooms { get; set; }
        public bool? PetFriendly { get; set; }
        public string? CheckInTime { get; set; }
        public string? CheckOutTime { get; set; }
        public string? RoomOptions { get; set; }

        // Transport-specific metadata
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int? DurationMinutes { get; set; }
        public int? Stops { get; set; }
        public string? BaggageAllowance { get; set; }
        public string? SeatClass { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public bool? DriverIncluded { get; set; }
        public bool? GearIncluded { get; set; }
        public bool? InstantConfirmation { get; set; }
        public decimal? RatePerHour { get; set; }
        public decimal? RatePerKm { get; set; }
    }

    public class UnifiedCatalogSearchFilterDto : PaginationQueryDto
    {
        public string Vertical { get; set; } = "all"; // all | package | stay | transport
        public string? Q { get; set; }
        public string? Search { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Type { get; set; }
        public string? Tag { get; set; }
        public string? Tier { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? Guests { get; set; }
        public int? Rooms { get; set; }
        public decimal? MinRating { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Sort { get; set; }

        // Stay-specific optional filters
        public bool? FreeCancellation { get; set; }
        public bool? PayAtProperty { get; set; }
        public bool? BreakfastIncluded { get; set; }
        public bool? HasWifi { get; set; }
        public bool? HasPool { get; set; }
        public bool? BeachAccess { get; set; }
        public bool? FamilyRooms { get; set; }
        public bool? PetFriendly { get; set; }

        // Transport-specific optional filters
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int? MaxStops { get; set; }
        public bool? GearIncluded { get; set; }
        public bool? InstantConfirmation { get; set; }
    }

    public class FacetCountDto
    {
        public string Value { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class PriceRangeDto
    {
        public decimal Min { get; set; }
        public decimal Max { get; set; }
    }

    public class CatalogFacetsDto
    {
        public int TotalItems { get; set; }
        public IReadOnlyList<FacetCountDto> Verticals { get; set; } = Array.Empty<FacetCountDto>();
        public IReadOnlyList<FacetCountDto> Cities { get; set; } = Array.Empty<FacetCountDto>();
        public IReadOnlyList<FacetCountDto> Countries { get; set; } = Array.Empty<FacetCountDto>();
        public IReadOnlyList<FacetCountDto> PropertyTypes { get; set; } = Array.Empty<FacetCountDto>();
        public IReadOnlyList<FacetCountDto> VehicleTypes { get; set; } = Array.Empty<FacetCountDto>();
        public IReadOnlyList<FacetCountDto> PackageTags { get; set; } = Array.Empty<FacetCountDto>();
        public IReadOnlyList<FacetCountDto> PackageTiers { get; set; } = Array.Empty<FacetCountDto>();
        public PriceRangeDto PriceRange { get; set; } = new();
    }
}
