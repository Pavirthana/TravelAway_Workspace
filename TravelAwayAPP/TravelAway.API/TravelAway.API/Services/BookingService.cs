using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    public sealed class BookingService : IBookingService
    {
        private const decimal ServiceFeeRate = 0.05m;
        private const decimal TaxRate = 0.12m;

        private readonly ICustomerRepository _customerRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IBookingRepository _bookingRepository;

        public BookingService(
            ICustomerRepository customerRepository,
            IPackageRepository packageRepository,
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository,
            IBookingRepository bookingRepository)
        {
            _customerRepository = customerRepository;
            _packageRepository = packageRepository;
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<BookingOperationResult> CreateBookingAsync(
            int targetCustomerId,
            CreateBookingDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Booking payload is required.");
            }

            if (targetCustomerId <= 0)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Valid customer identity is required.");
            }

            if (dto.StartDate == default || dto.EndDate == default)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Valid StartDate and EndDate are required.");
            }

            if (dto.StartDate.Date < DateTime.UtcNow.Date)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "StartDate cannot be in the past.");
            }

            if (dto.EndDate <= dto.StartDate)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "EndDate must be after StartDate.");
            }

            var durationUnits = Math.Max(1, (int)Math.Ceiling((dto.EndDate - dto.StartDate).TotalDays));
            if (durationUnits > 365)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Booking duration cannot exceed 365 days.");
            }

            if (dto.Adults <= 0)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Adults must be at least 1.");
            }

            if (dto.Children < 0)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Children cannot be negative.");
            }

            if (dto.GuestCount.HasValue && dto.GuestCount.Value <= 0)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "GuestCount must be at least 1.");
            }

            if (dto.RoomsCount.HasValue && dto.RoomsCount.Value <= 0)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "RoomsCount must be at least 1.");
            }

            var customer = await _customerRepository.GetByIdAsync(targetCustomerId, cancellationToken);
            if (customer == null || !customer.IsActive)
            {
                return new BookingOperationResult(StatusCodes.Status404NotFound, ErrorMessage: $"Active customer with ID {targetCustomerId} was not found.");
            }

            // Resolve canonical ItemType & ItemId (supports both new ItemType/ItemId and legacy PackageId/HotelId/VehicleId)
            var (itemType, itemId, resolveError) = ResolveItemTarget(dto);
            if (resolveError != null)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: resolveError);
            }

            var adults = dto.Adults;
            var children = dto.Children;
            var guestCount = dto.GuestCount ?? (adults + children);

            if (dto.GuestCount.HasValue && adults + children != guestCount)
            {
                if (children >= guestCount)
                {
                    adults = 1;
                    children = Math.Max(0, guestCount - 1);
                }
                else
                {
                    adults = guestCount - children;
                }
            }

            Package? package = null;
            Hotel? hotel = null;
            Vehicle? vehicle = null;
            decimal baseAmount;
            string currency;
            int? roomsCount = null;

            switch (itemType)
            {
                case "Package":
                    package = await _packageRepository.GetByIdAsync(itemId, cancellationToken);
                    if (package == null || !package.IsActive || !package.IsAvailable)
                    {
                        return new BookingOperationResult(StatusCodes.Status404NotFound, ErrorMessage: $"Available package with ID {itemId} was not found.");
                    }

                    if (package.AvailableFrom.HasValue && dto.StartDate.Date < package.AvailableFrom.Value.Date)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status400BadRequest,
                            ErrorMessage: $"Package '{package.PackageName}' is only available starting {package.AvailableFrom.Value:yyyy-MM-dd}.");
                    }

                    if (package.AvailableTo.HasValue && dto.EndDate.Date > package.AvailableTo.Value.Date)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status400BadRequest,
                            ErrorMessage: $"Package '{package.PackageName}' is only available through {package.AvailableTo.Value:yyyy-MM-dd}.");
                    }

                    if (guestCount < package.MinGuests || guestCount > package.MaxGuests)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status400BadRequest,
                            ErrorMessage: $"Guest count must be between {package.MinGuests} and {package.MaxGuests} for this package.");
                    }

                    if (guestCount > package.AvailableSeats)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status409Conflict,
                            ErrorMessage: $"Only {package.AvailableSeats} seat(s) available for package '{package.PackageName}'.");
                    }

                    var hasPackageOverlap = await _bookingRepository.HasOverlappingCustomerPackageBookingAsync(
                        customer.CustomerId,
                        package.PackageId,
                        dto.StartDate,
                        dto.EndDate,
                        cancellationToken: cancellationToken);

                    if (hasPackageOverlap)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status409Conflict,
                            ErrorMessage: $"You already have an active booking for package '{package.PackageName}' overlapping the selected dates.");
                    }

                    // Reserve package seat inventory atomically alongside the booking
                    package.AvailableSeats -= guestCount;
                    _packageRepository.Update(package);

                    // Server-computed package subtotal: adult rate + 50% child rate
                    baseAmount = Math.Round((package.Price * adults) + (package.Price * 0.5m * children), 2);
                    currency = string.IsNullOrWhiteSpace(package.Currency) ? "INR" : package.Currency;
                    break;

                case "Hotel":
                    hotel = await _hotelRepository.GetByIdAsync(itemId, cancellationToken);
                    if (hotel == null || !hotel.IsAvailable)
                    {
                        return new BookingOperationResult(StatusCodes.Status404NotFound, ErrorMessage: $"Available hotel with ID {itemId} was not found.");
                    }

                    var requestedRooms = dto.RoomsCount ?? Math.Max(1, (int)Math.Ceiling((double)guestCount / Math.Max(1, hotel.MaxGuestsPerRoom)));

                    if (guestCount > hotel.MaxGuestsPerRoom * requestedRooms)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status400BadRequest,
                            ErrorMessage: $"Requested {guestCount} guest(s) exceed capacity for {requestedRooms} room(s) ({hotel.MaxGuestsPerRoom} per room).");
                    }

                    var bookedRooms = await _bookingRepository.GetBookedHotelRoomsCountAsync(
                        hotel.HotelId,
                        dto.StartDate,
                        dto.EndDate,
                        cancellationToken: cancellationToken);
                    var remainingRooms = Math.Max(0, hotel.AvailableRooms - bookedRooms);

                    if (requestedRooms > remainingRooms)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status409Conflict,
                            ErrorMessage: $"Only {remainingRooms} room(s) available at '{hotel.HotelName}' for the selected dates.");
                    }

                    roomsCount = requestedRooms;
                    // Server-computed hotel stay subtotal: nights * rooms * nightly rate
                    baseAmount = Math.Round(hotel.Price * durationUnits * requestedRooms, 2);
                    currency = string.IsNullOrWhiteSpace(hotel.Currency) ? "INR" : hotel.Currency;
                    break;

                case "Vehicle":
                    vehicle = await _vehicleRepository.GetByIdAsync(itemId, cancellationToken);
                    if (vehicle == null || !vehicle.IsAvailable)
                    {
                        return new BookingOperationResult(StatusCodes.Status404NotFound, ErrorMessage: $"Available vehicle with ID {itemId} was not found.");
                    }

                    if (guestCount > vehicle.SeatingCapacity)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status400BadRequest,
                            ErrorMessage: $"Guest count ({guestCount}) exceeds vehicle seating capacity ({vehicle.SeatingCapacity}).");
                    }

                    var hasOverlap = await _bookingRepository.HasOverlappingVehicleBookingAsync(
                        vehicle.VehicleId,
                        dto.StartDate,
                        dto.EndDate,
                        cancellationToken: cancellationToken);

                    if (hasOverlap)
                    {
                        return new BookingOperationResult(
                            StatusCodes.Status409Conflict,
                            ErrorMessage: $"Vehicle '{vehicle.VehicleName}' is already reserved during the requested dates.");
                    }

                    var dailyRate = vehicle.PricePerDay > 0 ? vehicle.PricePerDay : vehicle.RatePerHour * 8m;
                    // Server-computed vehicle rental subtotal: days * daily rate
                    baseAmount = Math.Round(dailyRate * durationUnits, 2);
                    currency = string.IsNullOrWhiteSpace(vehicle.Currency) ? "INR" : vehicle.Currency;
                    break;

                default:
                    return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "ItemType must be one of: Hotel, Package, Vehicle.");
            }

            // Always compute fees, taxes, and total strictly server-side
            var serviceFee = Math.Round(baseAmount * ServiceFeeRate, 2);
            var taxAmount = Math.Round((baseAmount + serviceFee) * TaxRate, 2);
            var totalPrice = baseAmount + serviceFee + taxAmount;

            var booking = new Booking
            {
                BookingReference = $"TRV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                CustomerId = customer.CustomerId,
                ItemType = itemType,
                ItemId = itemId,
                PackageId = package?.PackageId,
                HotelId = hotel?.HotelId,
                VehicleId = vehicle?.VehicleId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Adults = adults,
                Children = children,
                GuestCount = guestCount,
                RoomsCount = roomsCount,
                UnitPrice = baseAmount,
                ServiceFee = serviceFee,
                TaxAmount = taxAmount,
                DiscountAmount = 0m,
                TotalPrice = totalPrice,
                Currency = currency.Trim().ToUpperInvariant(),
                Status = "Confirmed",
                SpecialRequests = dto.SpecialRequests?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _bookingRepository.AddAsync(booking, cancellationToken);
            await _bookingRepository.SaveChangesAsync(cancellationToken);

            booking.Customer = customer;
            booking.Package = package;
            booking.Hotel = hotel;
            booking.Vehicle = vehicle;

            return new BookingOperationResult(StatusCodes.Status201Created, Booking: MapBooking(booking));
        }

        public async Task<BookingOperationResult> CancelBookingAsync(
            int bookingId,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default)
        {
            if (bookingId <= 0)
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Booking ID must be a positive integer.");
            }

            var booking = await _bookingRepository.GetByIdWithDetailsAsync(bookingId, cancellationToken);
            if (booking == null)
            {
                return new BookingOperationResult(StatusCodes.Status404NotFound, ErrorMessage: $"Booking with ID {bookingId} was not found.");
            }

            if (!isAdmin && (!callerCustomerId.HasValue || booking.CustomerId != callerCustomerId.Value))
            {
                return new BookingOperationResult(StatusCodes.Status403Forbidden, ErrorMessage: "You are not authorized to cancel another user's booking.");
            }

            if (string.Equals(booking.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Booking is already cancelled.");
            }

            if (string.Equals(booking.Status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                return new BookingOperationResult(StatusCodes.Status400BadRequest, ErrorMessage: "Completed bookings cannot be cancelled.");
            }

            booking.Status = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;

            // Restore package seat inventory immediately upon cancellation.
            // (Hotel rooms and vehicle date reservations are computed from non-cancelled bookings,
            // so marking the booking Cancelled automatically releases their date-range capacity.)
            if (string.Equals(booking.ItemType, "Package", StringComparison.OrdinalIgnoreCase) || booking.PackageId.HasValue)
            {
                var packageId = booking.PackageId ?? booking.ItemId;
                var package = booking.Package ?? await _packageRepository.GetByIdAsync(packageId, cancellationToken);
                if (package != null && booking.GuestCount > 0)
                {
                    package.AvailableSeats += booking.GuestCount;
                    _packageRepository.Update(package);
                }
            }

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync(cancellationToken);

            return new BookingOperationResult(StatusCodes.Status200OK, Booking: MapBooking(booking));
        }

        public async Task<IReadOnlyList<BookingDto>> GetCustomerBookingsAsync(
            int customerId,
            string? status = null,
            string? itemType = null,
            CancellationToken cancellationToken = default)
        {
            var bookings = await _bookingRepository.GetByCustomerIdAsync(customerId, cancellationToken);
            IEnumerable<Booking> filtered = bookings;

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normalizedStatus = status.Trim();
                filtered = filtered.Where(b => string.Equals(b.Status, normalizedStatus, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(itemType))
            {
                var normalizedType = itemType.Trim();
                filtered = filtered.Where(b => string.Equals(b.ItemType, normalizedType, StringComparison.OrdinalIgnoreCase));
            }

            return filtered.Select(MapBooking).ToList();
        }

        public BookingDto MapBooking(Booking booking) => DtoMapper.ToDto(booking);

        private static (string ItemType, int ItemId, string? Error) ResolveItemTarget(CreateBookingDto dto)
        {
            var rawType = !string.IsNullOrWhiteSpace(dto.ItemType) ? dto.ItemType : dto.BookingType;

            if (string.IsNullOrWhiteSpace(rawType))
            {
                if (dto.PackageId.HasValue) rawType = "Package";
                else if (dto.HotelId.HasValue) rawType = "Hotel";
                else if (dto.VehicleId.HasValue) rawType = "Vehicle";
            }

            var normalizedType = rawType?.Trim().ToLowerInvariant() switch
            {
                "package" => "Package",
                "hotel" => "Hotel",
                "vehicle" => "Vehicle",
                _ => null
            };

            if (normalizedType == null)
            {
                return (string.Empty, 0, "ItemType must be one of: Hotel, Package, Vehicle.");
            }

            var resolvedItemId = normalizedType switch
            {
                "Package" => dto.ItemId ?? dto.PackageId ?? 0,
                "Hotel" => dto.ItemId ?? dto.HotelId ?? 0,
                "Vehicle" => dto.ItemId ?? dto.VehicleId ?? 0,
                _ => 0
            };

            if (resolvedItemId <= 0)
            {
                return (string.Empty, 0, $"A valid positive ItemId (or {normalizedType}Id) is required.");
            }

            return (normalizedType, resolvedItemId, null);
        }
    }
}
