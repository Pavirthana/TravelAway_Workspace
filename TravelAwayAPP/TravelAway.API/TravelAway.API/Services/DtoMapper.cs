using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Centralized entity-to-DTO projection helpers used across application services.
    /// Ensures sensitive fields (such as password hashes) are never mapped into API responses.
    /// </summary>
    public static class DtoMapper
    {
        public static CustomerProfileDto ToProfileDto(Customer customer) => new()
        {
            CustomerId = customer.CustomerId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            FullName = customer.FullName,
            Email = customer.EmailId,
            Gender = customer.Gender,
            Contactno = customer.Contactno,
            PhoneNumber = customer.PhoneNumber,
            Address = customer.Cusaddress,
            Dob = customer.Dob,
            DateOfBirth = customer.DateOfBirth,
            Role = customer.Role,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };

        public static PackageDto ToDto(Package package) => new()
        {
            PackageId = package.PackageId,
            PackageName = package.PackageName,
            ImageSrc = package.ImageSrc,
            CategoryId = package.CategoryId,
            Descriptions = package.Descriptions,
            PlacesToVisit = package.PlacesToVisit,
            Destination = package.Destination,
            City = package.City,
            Country = package.Country,
            NumberOfDays = package.NumberOfDays,
            NumberOfNights = package.NumberOfNights,
            Price = package.Price,
            Currency = package.Currency,
            PackageType = package.PackageType,
            Accommodation = package.Accommodation,
            AvailableFrom = package.AvailableFrom,
            AvailableTo = package.AvailableTo,
            MinGuests = package.MinGuests,
            MaxGuests = package.MaxGuests,
            AvailableSeats = package.AvailableSeats,
            Rating = package.Rating,
            Tags = package.Tags,
            Tier = package.Tier,
            ItineraryLegs = package.ItineraryLegs,
            IsFeatured = package.IsFeatured,
            IsAvailable = package.IsAvailable,
            IsActive = package.IsActive
        };

        public static HotelDto ToDto(Hotel hotel) => new()
        {
            HotelId = hotel.HotelId,
            HotelName = hotel.HotelName,
            City = hotel.City,
            Country = hotel.Country,
            Address = hotel.Address,
            Description = hotel.Description,
            Rating = hotel.Rating,
            Price = hotel.Price,
            Currency = hotel.Currency,
            Amenities = hotel.Amenities,
            ContactNumber = hotel.ContactNumber,
            ImageUrl = hotel.ImageUrl,
            MaxGuestsPerRoom = hotel.MaxGuestsPerRoom,
            AvailableRooms = hotel.AvailableRooms,
            PropertyType = hotel.PropertyType,
            GuestReviewScore = hotel.GuestReviewScore,
            FreeCancellation = hotel.FreeCancellation,
            PayAtProperty = hotel.PayAtProperty,
            BreakfastIncluded = hotel.BreakfastIncluded,
            HasWifi = hotel.HasWifi,
            HasPool = hotel.HasPool,
            BeachAccess = hotel.BeachAccess,
            FamilyRooms = hotel.FamilyRooms,
            PetFriendly = hotel.PetFriendly,
            RoomOptions = hotel.RoomOptions,
            CheckInTime = hotel.CheckInTime,
            CheckOutTime = hotel.CheckOutTime,
            IsAvailable = hotel.IsAvailable
        };

        public static VehicleDto ToDto(Vehicle vehicle) => new()
        {
            VehicleId = vehicle.VehicleId,
            VehicleName = vehicle.VehicleName,
            VehicleType = vehicle.VehicleType,
            RatePerHour = vehicle.RatePerHour,
            RatePerKm = vehicle.RatePerKm,
            PricePerDay = vehicle.PricePerDay,
            Currency = vehicle.Currency,
            SeatingCapacity = vehicle.SeatingCapacity,
            Rating = vehicle.Rating,
            City = vehicle.City,
            FuelType = vehicle.FuelType,
            Transmission = vehicle.Transmission,
            DriverIncluded = vehicle.DriverIncluded,
            Origin = vehicle.Origin,
            Destination = vehicle.Destination,
            DurationMinutes = vehicle.DurationMinutes,
            Stops = vehicle.Stops,
            BaggageAllowance = vehicle.BaggageAllowance,
            SeatClass = vehicle.SeatClass,
            PricingUnit = vehicle.PricingUnit,
            GearIncluded = vehicle.GearIncluded,
            InstantConfirmation = vehicle.InstantConfirmation,
            ImageUrl = vehicle.ImageUrl,
            IsAvailable = vehicle.IsAvailable
        };

        public static UnifiedCatalogItemDto ToUnifiedDto(Package p) => new()
        {
            Id = p.PackageId,
            Vertical = "package",
            Title = p.PackageName,
            Subtitle = $"{p.NumberOfDays}D / {p.NumberOfNights}N · {p.Destination}",
            Description = p.Descriptions,
            City = p.City ?? p.Destination,
            Country = p.Country,
            Type = p.PackageType,
            Tier = p.Tier,
            Price = p.Price,
            Currency = p.Currency,
            PricingUnit = "per person",
            Rating = p.Rating,
            ReviewScore = System.Math.Round(p.Rating * 2m, 1),
            ImageUrl = p.ImageSrc,
            Tags = SplitCsv(p.Tags),
            Highlights = p.PlacesToVisit,
            AvailableCount = p.AvailableSeats,
            MaxCapacity = p.MaxGuests,
            IsFeatured = p.IsFeatured,
            IsAvailable = p.IsAvailable && p.IsActive,
            NumberOfDays = p.NumberOfDays,
            NumberOfNights = p.NumberOfNights,
            Accommodation = p.Accommodation,
            ItineraryLegs = SplitPipe(p.ItineraryLegs)
        };

        public static UnifiedCatalogItemDto ToUnifiedDto(Hotel h) => new()
        {
            Id = h.HotelId,
            Vertical = "stay",
            Title = h.HotelName,
            Subtitle = $"{h.PropertyType} · {h.City}{(string.IsNullOrWhiteSpace(h.Country) ? string.Empty : $", {h.Country}")}",
            Description = h.Description,
            City = h.City,
            Country = h.Country,
            Type = h.PropertyType,
            Tier = h.Rating >= 5 ? "Luxury" : (h.Rating >= 4 ? "Mid-Range" : "Budget"),
            Price = h.Price,
            Currency = h.Currency,
            PricingUnit = "per night",
            Rating = h.Rating,
            ReviewScore = h.GuestReviewScore,
            ImageUrl = h.ImageUrl,
            Tags = SplitCsv(h.Amenities),
            Highlights = h.RoomOptions ?? h.Amenities,
            AvailableCount = h.AvailableRooms,
            MaxCapacity = h.MaxGuestsPerRoom * System.Math.Max(1, h.AvailableRooms),
            IsFeatured = h.Rating >= 5,
            IsAvailable = h.IsAvailable && h.AvailableRooms > 0,
            FreeCancellation = h.FreeCancellation,
            PayAtProperty = h.PayAtProperty,
            BreakfastIncluded = h.BreakfastIncluded,
            HasWifi = h.HasWifi,
            HasPool = h.HasPool,
            BeachAccess = h.BeachAccess,
            FamilyRooms = h.FamilyRooms,
            PetFriendly = h.PetFriendly,
            CheckInTime = h.CheckInTime,
            CheckOutTime = h.CheckOutTime,
            RoomOptions = h.RoomOptions
        };

        public static UnifiedCatalogItemDto ToUnifiedDto(Vehicle v)
        {
            var effectivePrice = v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m;
            var routeText = !string.IsNullOrWhiteSpace(v.Origin) && !string.IsNullOrWhiteSpace(v.Destination)
                ? $"{v.Origin} → {v.Destination}"
                : (v.City ?? "Multi-city");

            return new UnifiedCatalogItemDto
            {
                Id = v.VehicleId,
                Vertical = "transport",
                Title = v.VehicleName,
                Subtitle = $"{v.VehicleType} · {routeText}",
                Description = v.BaggageAllowance ?? $"{v.SeatingCapacity} seats · {v.FuelType ?? "Standard"} · {v.Transmission ?? "Automatic"}",
                City = v.City ?? v.Origin ?? "Global",
                Type = v.VehicleType,
                Tier = v.SeatClass ?? (v.DriverIncluded ? "With Driver" : "Self-Drive"),
                Price = effectivePrice,
                Currency = v.Currency,
                PricingUnit = string.IsNullOrWhiteSpace(v.PricingUnit) ? "per day" : v.PricingUnit,
                Rating = v.Rating,
                ReviewScore = System.Math.Round(v.Rating * 2m, 1),
                ImageUrl = v.ImageUrl,
                Tags = BuildVehicleTags(v),
                Highlights = routeText,
                AvailableCount = v.IsAvailable ? 1 : 0,
                MaxCapacity = v.SeatingCapacity,
                IsFeatured = v.Rating >= 4.8m,
                IsAvailable = v.IsAvailable,
                Origin = v.Origin,
                Destination = v.Destination,
                DurationMinutes = v.DurationMinutes,
                Stops = v.Stops,
                BaggageAllowance = v.BaggageAllowance,
                SeatClass = v.SeatClass,
                FuelType = v.FuelType,
                Transmission = v.Transmission,
                DriverIncluded = v.DriverIncluded,
                GearIncluded = v.GearIncluded,
                InstantConfirmation = v.InstantConfirmation,
                RatePerHour = v.RatePerHour,
                RatePerKm = v.RatePerKm
            };
        }

        private static System.Collections.Generic.IReadOnlyList<string> SplitCsv(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return System.Array.Empty<string>();
            }
            var parts = value.Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries);
            return parts;
        }

        private static System.Collections.Generic.IReadOnlyList<string> SplitPipe(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return System.Array.Empty<string>();
            }
            return value.Split('|', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries);
        }

        private static System.Collections.Generic.IReadOnlyList<string> BuildVehicleTags(Vehicle v)
        {
            var list = new System.Collections.Generic.List<string> { v.VehicleType };
            if (!string.IsNullOrWhiteSpace(v.SeatClass)) list.Add(v.SeatClass);
            if (!string.IsNullOrWhiteSpace(v.FuelType)) list.Add(v.FuelType);
            if (v.DriverIncluded) list.Add("Driver Included");
            if (v.GearIncluded) list.Add("Helmet/Gear Included");
            if (v.InstantConfirmation) list.Add("Instant Confirmation");
            return list;
        }

        public static BookingDto ToDto(Booking booking)
        {
            var itemName = booking.ItemType switch
            {
                "Package" => booking.Package?.PackageName,
                "Hotel" => booking.Hotel?.HotelName,
                "Vehicle" => booking.Vehicle?.VehicleName,
                _ => booking.Package?.PackageName ?? booking.Hotel?.HotelName ?? booking.Vehicle?.VehicleName
            };

            return new BookingDto
            {
                BookingId = booking.BookingId,
                BookingReference = booking.BookingReference,
                CustomerId = booking.CustomerId,
                CustomerName = booking.Customer?.FullName,
                ItemType = booking.ItemType,
                ItemId = booking.ItemId > 0
                    ? booking.ItemId
                    : (booking.PackageId ?? booking.HotelId ?? booking.VehicleId ?? 0),
                ItemName = itemName,
                PackageId = booking.PackageId,
                PackageName = booking.Package?.PackageName,
                HotelId = booking.HotelId,
                HotelName = booking.Hotel?.HotelName,
                VehicleId = booking.VehicleId,
                VehicleName = booking.Vehicle?.VehicleName,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                Adults = booking.Adults,
                Children = booking.Children,
                GuestCount = booking.GuestCount,
                RoomsCount = booking.RoomsCount,
                UnitPrice = booking.UnitPrice,
                ServiceFee = booking.ServiceFee,
                TaxAmount = booking.TaxAmount,
                DiscountAmount = booking.DiscountAmount,
                TotalPrice = booking.TotalPrice,
                Currency = booking.Currency,
                Status = booking.Status,
                SpecialRequests = booking.SpecialRequests,
                CreatedAt = booking.CreatedAt,
                UpdatedAt = booking.UpdatedAt
            };
        }

        public static ContactDto ToDto(Contact contact) => new()
        {
            ContactId = contact.ContactId,
            Name = contact.Name,
            Email = contact.Email,
            PhoneNumber = contact.PhoneNumber,
            Subject = contact.Subject,
            Message = contact.Message,
            Status = contact.Status,
            SubmittedAt = contact.SubmittedAt,
            ResolvedAt = contact.ResolvedAt
        };
    }
}
