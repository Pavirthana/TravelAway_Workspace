using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Encapsulates administrative catalog mutations, customer queries, booking status transitions,
    /// and support contact resolution so AdminController remains a thin HTTP boundary.
    /// </summary>
    public sealed class AdminService : IAdminService
    {
        private static readonly HashSet<string> AllowedBookingStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Pending",
            "Confirmed",
            "Cancelled",
            "Completed"
        };

        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IContactRepository _contactRepository;

        public AdminService(
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository,
            IPackageRepository packageRepository,
            ICustomerRepository customerRepository,
            IBookingRepository bookingRepository,
            IContactRepository contactRepository)
        {
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
            _packageRepository = packageRepository;
            _customerRepository = customerRepository;
            _bookingRepository = bookingRepository;
            _contactRepository = contactRepository;
        }

        // ====================================================================
        // HOTELS
        // ====================================================================

        public async Task<ServiceResult<HotelDto>> CreateHotelAsync(
            CreateHotelDto dto,
            CancellationToken cancellationToken = default)
        {
            var hotel = new Hotel
            {
                HotelName = dto.HotelName.Trim(),
                City = dto.City.Trim(),
                Country = dto.Country?.Trim(),
                Address = dto.Address?.Trim(),
                Description = dto.Description?.Trim(),
                Rating = dto.Rating,
                Price = dto.PricePerNight ?? dto.Price,
                Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant(),
                Amenities = dto.Amenities?.Trim(),
                ContactNumber = dto.ContactNumber?.Trim(),
                ImageUrl = dto.ImageUrl?.Trim(),
                MaxGuestsPerRoom = dto.MaxGuestsPerRoom,
                AvailableRooms = dto.AvailableRooms,
                PropertyType = string.IsNullOrWhiteSpace(dto.PropertyType) ? "Hotel" : dto.PropertyType.Trim(),
                GuestReviewScore = dto.GuestReviewScore,
                FreeCancellation = dto.FreeCancellation,
                PayAtProperty = dto.PayAtProperty,
                BreakfastIncluded = dto.BreakfastIncluded,
                HasWifi = dto.HasWifi,
                HasPool = dto.HasPool,
                BeachAccess = dto.BeachAccess,
                FamilyRooms = dto.FamilyRooms,
                PetFriendly = dto.PetFriendly,
                RoomOptions = dto.RoomOptions?.Trim(),
                IsAvailable = dto.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            await _hotelRepository.AddAsync(hotel, cancellationToken);
            await _hotelRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<HotelDto>.Created(DtoMapper.ToDto(hotel));
        }

        public async Task<ServiceResult<HotelDto>> UpdateHotelAsync(
            int id,
            CreateHotelDto dto,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<HotelDto>.BadRequest("Hotel ID must be a positive integer.");
            }

            var existing = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return ServiceResult<HotelDto>.NotFound($"Hotel with ID {id} was not found.");
            }

            existing.HotelName = dto.HotelName.Trim();
            existing.City = dto.City.Trim();
            existing.Country = dto.Country?.Trim();
            existing.Address = dto.Address?.Trim();
            existing.Description = dto.Description?.Trim();
            existing.Rating = dto.Rating;
            existing.Price = dto.PricePerNight ?? dto.Price;
            existing.Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant();
            existing.Amenities = dto.Amenities?.Trim();
            existing.ContactNumber = dto.ContactNumber?.Trim();
            existing.ImageUrl = dto.ImageUrl?.Trim();
            existing.MaxGuestsPerRoom = dto.MaxGuestsPerRoom;
            existing.AvailableRooms = dto.AvailableRooms;
            existing.PropertyType = string.IsNullOrWhiteSpace(dto.PropertyType) ? "Hotel" : dto.PropertyType.Trim();
            existing.GuestReviewScore = dto.GuestReviewScore;
            existing.FreeCancellation = dto.FreeCancellation;
            existing.PayAtProperty = dto.PayAtProperty;
            existing.BreakfastIncluded = dto.BreakfastIncluded;
            existing.HasWifi = dto.HasWifi;
            existing.HasPool = dto.HasPool;
            existing.BeachAccess = dto.BeachAccess;
            existing.FamilyRooms = dto.FamilyRooms;
            existing.PetFriendly = dto.PetFriendly;
            existing.RoomOptions = dto.RoomOptions?.Trim();
            existing.IsAvailable = dto.IsAvailable;

            _hotelRepository.Update(existing);
            await _hotelRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<HotelDto>.Ok(DtoMapper.ToDto(existing));
        }

        public async Task<ServiceResult> DeleteHotelAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult.BadRequest("Hotel ID must be a positive integer.");
            }

            var existing = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return ServiceResult.NotFound($"Hotel with ID {id} was not found.");
            }

            _hotelRepository.Delete(existing);
            await _hotelRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult.NoContent();
        }

        // ====================================================================
        // VEHICLES
        // ====================================================================

        public async Task<ServiceResult<VehicleDto>> CreateVehicleAsync(
            CreateVehicleDto dto,
            CancellationToken cancellationToken = default)
        {
            var vehicle = new Vehicle
            {
                VehicleName = dto.VehicleName.Trim(),
                VehicleType = dto.VehicleType.Trim(),
                RatePerHour = dto.RatePerHour,
                RatePerKm = dto.RatePerKm,
                PricePerDay = dto.PricePerDay > 0 ? dto.PricePerDay : dto.RatePerHour * 8m,
                Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant(),
                SeatingCapacity = dto.AvailableSeats ?? dto.SeatingCapacity,
                Rating = dto.Rating,
                City = dto.City?.Trim(),
                FuelType = dto.FuelType?.Trim(),
                Transmission = dto.Transmission?.Trim(),
                DriverIncluded = dto.DriverIncluded,
                Origin = dto.Origin?.Trim(),
                Destination = dto.Destination?.Trim(),
                DurationMinutes = dto.DurationMinutes,
                Stops = dto.Stops,
                BaggageAllowance = dto.BaggageAllowance?.Trim(),
                SeatClass = dto.SeatClass?.Trim(),
                PricingUnit = string.IsNullOrWhiteSpace(dto.PricingUnit) ? "per day" : dto.PricingUnit.Trim(),
                GearIncluded = dto.GearIncluded,
                InstantConfirmation = dto.InstantConfirmation,
                ImageUrl = dto.ImageUrl?.Trim(),
                IsAvailable = dto.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            await _vehicleRepository.AddAsync(vehicle, cancellationToken);
            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<VehicleDto>.Created(DtoMapper.ToDto(vehicle));
        }

        public async Task<ServiceResult<VehicleDto>> UpdateVehicleAsync(
            int id,
            CreateVehicleDto dto,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<VehicleDto>.BadRequest("Vehicle ID must be a positive integer.");
            }

            var existing = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return ServiceResult<VehicleDto>.NotFound($"Vehicle with ID {id} was not found.");
            }

            existing.VehicleName = dto.VehicleName.Trim();
            existing.VehicleType = dto.VehicleType.Trim();
            existing.RatePerHour = dto.RatePerHour;
            existing.RatePerKm = dto.RatePerKm;
            existing.PricePerDay = dto.PricePerDay > 0 ? dto.PricePerDay : dto.RatePerHour * 8m;
            existing.Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant();
            existing.SeatingCapacity = dto.AvailableSeats ?? dto.SeatingCapacity;
            existing.Rating = dto.Rating;
            existing.City = dto.City?.Trim();
            existing.FuelType = dto.FuelType?.Trim();
            existing.Transmission = dto.Transmission?.Trim();
            existing.DriverIncluded = dto.DriverIncluded;
            existing.Origin = dto.Origin?.Trim();
            existing.Destination = dto.Destination?.Trim();
            existing.DurationMinutes = dto.DurationMinutes;
            existing.Stops = dto.Stops;
            existing.BaggageAllowance = dto.BaggageAllowance?.Trim();
            existing.SeatClass = dto.SeatClass?.Trim();
            existing.PricingUnit = string.IsNullOrWhiteSpace(dto.PricingUnit) ? "per day" : dto.PricingUnit.Trim();
            existing.GearIncluded = dto.GearIncluded;
            existing.InstantConfirmation = dto.InstantConfirmation;
            existing.ImageUrl = dto.ImageUrl?.Trim();
            existing.IsAvailable = dto.IsAvailable;

            _vehicleRepository.Update(existing);
            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<VehicleDto>.Ok(DtoMapper.ToDto(existing));
        }

        public async Task<ServiceResult> DeleteVehicleAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult.BadRequest("Vehicle ID must be a positive integer.");
            }

            var existing = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return ServiceResult.NotFound($"Vehicle with ID {id} was not found.");
            }

            _vehicleRepository.Delete(existing);
            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult.NoContent();
        }

        // ====================================================================
        // PACKAGES
        // ====================================================================

        public async Task<ServiceResult<PackageDto>> CreatePackageAsync(
            CreatePackageDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto.MinGuests > dto.MaxGuests)
            {
                return ServiceResult<PackageDto>.BadRequest("MinGuests cannot be greater than MaxGuests.");
            }

            if (dto.AvailableFrom.HasValue && dto.AvailableTo.HasValue && dto.AvailableTo <= dto.AvailableFrom)
            {
                return ServiceResult<PackageDto>.BadRequest("AvailableTo must be after AvailableFrom.");
            }

            var package = new Package
            {
                PackageName = dto.PackageName.Trim(),
                ImageSrc = (dto.ImageUrl ?? dto.ImageSrc)?.Trim(),
                CategoryId = dto.CategoryId,
                Descriptions = dto.Descriptions.Trim(),
                PlacesToVisit = dto.PlacesToVisit.Trim(),
                Destination = string.IsNullOrWhiteSpace(dto.Destination) ? dto.PlacesToVisit.Trim() : dto.Destination.Trim(),
                City = dto.City?.Trim(),
                Country = dto.Country?.Trim(),
                NumberOfDays = dto.NumberOfDays,
                NumberOfNights = dto.NumberOfNights,
                Price = dto.PricePerPerson ?? dto.Price,
                Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant(),
                PackageType = dto.PackageType.Trim(),
                Accommodation = string.IsNullOrWhiteSpace(dto.Accommodation) ? "Available" : dto.Accommodation.Trim(),
                AvailableFrom = dto.AvailableFrom,
                AvailableTo = dto.AvailableTo,
                MinGuests = dto.MinGuests,
                MaxGuests = dto.MaxGuests,
                AvailableSeats = dto.AvailableSeats,
                Rating = dto.Rating,
                Tags = dto.Tags?.Trim(),
                Tier = string.IsNullOrWhiteSpace(dto.Tier) ? "Mid-Range" : dto.Tier.Trim(),
                ItineraryLegs = dto.ItineraryLegs?.Trim(),
                IsFeatured = dto.IsFeatured,
                IsAvailable = dto.IsAvailable,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _packageRepository.AddAsync(package, cancellationToken);
            await _packageRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<PackageDto>.Created(DtoMapper.ToDto(package));
        }

        public async Task<ServiceResult<PackageDto>> UpdatePackageAsync(
            int id,
            CreatePackageDto dto,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<PackageDto>.BadRequest("Package ID must be a positive integer.");
            }

            if (dto.MinGuests > dto.MaxGuests)
            {
                return ServiceResult<PackageDto>.BadRequest("MinGuests cannot be greater than MaxGuests.");
            }

            if (dto.AvailableFrom.HasValue && dto.AvailableTo.HasValue && dto.AvailableTo <= dto.AvailableFrom)
            {
                return ServiceResult<PackageDto>.BadRequest("AvailableTo must be after AvailableFrom.");
            }

            var existing = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return ServiceResult<PackageDto>.NotFound($"Package with ID {id} was not found.");
            }

            existing.PackageName = dto.PackageName.Trim();
            existing.ImageSrc = (dto.ImageUrl ?? dto.ImageSrc)?.Trim();
            existing.CategoryId = dto.CategoryId;
            existing.Descriptions = dto.Descriptions.Trim();
            existing.PlacesToVisit = dto.PlacesToVisit.Trim();
            existing.Destination = string.IsNullOrWhiteSpace(dto.Destination) ? dto.PlacesToVisit.Trim() : dto.Destination.Trim();
            existing.City = dto.City?.Trim();
            existing.Country = dto.Country?.Trim();
            existing.NumberOfDays = dto.NumberOfDays;
            existing.NumberOfNights = dto.NumberOfNights;
            existing.Price = dto.PricePerPerson ?? dto.Price;
            existing.Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant();
            existing.PackageType = dto.PackageType.Trim();
            existing.Accommodation = string.IsNullOrWhiteSpace(dto.Accommodation) ? "Available" : dto.Accommodation.Trim();
            existing.AvailableFrom = dto.AvailableFrom;
            existing.AvailableTo = dto.AvailableTo;
            existing.MinGuests = dto.MinGuests;
            existing.MaxGuests = dto.MaxGuests;
            existing.AvailableSeats = dto.AvailableSeats;
            existing.Rating = dto.Rating;
            existing.Tags = dto.Tags?.Trim();
            existing.Tier = string.IsNullOrWhiteSpace(dto.Tier) ? "Mid-Range" : dto.Tier.Trim();
            existing.ItineraryLegs = dto.ItineraryLegs?.Trim();
            existing.IsFeatured = dto.IsFeatured;
            existing.IsAvailable = dto.IsAvailable;

            _packageRepository.Update(existing);
            await _packageRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<PackageDto>.Ok(DtoMapper.ToDto(existing));
        }

        public async Task<ServiceResult> DeletePackageAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult.BadRequest("Package ID must be a positive integer.");
            }

            var existing = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return ServiceResult.NotFound($"Package with ID {id} was not found.");
            }

            _packageRepository.Delete(existing);
            await _packageRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult.NoContent();
        }

        // ====================================================================
        // CUSTOMERS, BOOKINGS & CONTACTS
        // ====================================================================

        public async Task<IReadOnlyList<CustomerProfileDto>> GetCustomersAsync(
            string? searchTerm = null,
            CancellationToken cancellationToken = default)
        {
            var customers = await _customerRepository.SearchAsync(searchTerm, cancellationToken);
            return customers.Select(DtoMapper.ToProfileDto).ToList();
        }

        public async Task<ServiceResult<PagedResultDto<BookingDto>>> SearchBookingsAsync(
            BookingFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.ToDate < filter.FromDate)
            {
                return ServiceResult<PagedResultDto<BookingDto>>.BadRequest("ToDate cannot be earlier than FromDate.");
            }

            if (filter.MinTotalPrice.HasValue && filter.MaxTotalPrice.HasValue && filter.MinTotalPrice > filter.MaxTotalPrice)
            {
                return ServiceResult<PagedResultDto<BookingDto>>.BadRequest("MinTotalPrice cannot be greater than MaxTotalPrice.");
            }

            var paged = await _bookingRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<PagedResultDto<BookingDto>>.Ok(new PagedResultDto<BookingDto>
            {
                Items = paged.Items.Select(DtoMapper.ToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        public async Task<ServiceResult<BookingDto>> UpdateBookingStatusAsync(
            int id,
            UpdateBookingStatusDto dto,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<BookingDto>.BadRequest("Booking ID must be a positive integer.");
            }

            if (!AllowedBookingStatuses.Contains(dto.Status))
            {
                return ServiceResult<BookingDto>.BadRequest("Status must be one of: Pending, Confirmed, Cancelled, Completed.");
            }

            var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
            if (booking == null)
            {
                return ServiceResult<BookingDto>.NotFound($"Booking with ID {id} was not found.");
            }

            booking.Status = dto.Status.Trim();
            booking.UpdatedAt = DateTime.UtcNow;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<BookingDto>.Ok(DtoMapper.ToDto(booking));
        }

        public async Task<IReadOnlyList<ContactDto>> GetContactsAsync(
            string? status = null,
            CancellationToken cancellationToken = default)
        {
            var contacts = await _contactRepository.GetByStatusAsync(status ?? string.Empty, cancellationToken);
            return contacts.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<ServiceResult<ContactDto>> ResolveContactAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<ContactDto>.BadRequest("Contact ID must be a positive integer.");
            }

            var contact = await _contactRepository.GetByIdAsync(id, cancellationToken);
            if (contact == null)
            {
                return ServiceResult<ContactDto>.NotFound($"Contact inquiry with ID {id} was not found.");
            }

            contact.Status = "Resolved";
            contact.ResolvedAt = DateTime.UtcNow;

            _contactRepository.Update(contact);
            await _contactRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult<ContactDto>.Ok(DtoMapper.ToDto(contact));
        }
    }
}
