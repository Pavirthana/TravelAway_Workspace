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
            ImageUrl = vehicle.ImageUrl,
            IsAvailable = vehicle.IsAvailable
        };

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
