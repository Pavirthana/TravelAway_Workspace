using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Manages customer-scoped Saved Trips (Wishlist) with server-side ownership checks
    /// and catalog metadata hydration across Packages, Hotels, and Vehicles.
    /// </summary>
    public sealed class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public WishlistService(
            IWishlistRepository wishlistRepository,
            ICustomerRepository customerRepository,
            IPackageRepository packageRepository,
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository)
        {
            _wishlistRepository = wishlistRepository;
            _customerRepository = customerRepository;
            _packageRepository = packageRepository;
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
        }

        public async Task<IReadOnlyList<WishlistItemDto>> GetCustomerWishlistAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            var items = await _wishlistRepository.GetByCustomerAsync(customerId, cancellationToken);
            var hydrated = new List<WishlistItemDto>(items.Count);

            foreach (var item in items)
            {
                var dto = await HydrateAsync(item, cancellationToken);
                if (dto != null)
                {
                    hydrated.Add(dto);
                }
            }

            return hydrated;
        }

        public async Task<ServiceResult<WishlistToggleResponseDto>> ToggleWishlistAsync(
            int customerId,
            ToggleWishlistDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                return ServiceResult<WishlistToggleResponseDto>.BadRequest("Wishlist payload is required.");
            }

            if (customerId <= 0)
            {
                return ServiceResult<WishlistToggleResponseDto>.Unauthorized("Authenticated customer identity is required.");
            }

            var normalizedType = ReviewService.NormalizeItemType(dto.ItemType);
            if (normalizedType == null)
            {
                return ServiceResult<WishlistToggleResponseDto>.BadRequest("ItemType must be one of: Hotel, Package, Vehicle.");
            }

            if (dto.ItemId <= 0)
            {
                return ServiceResult<WishlistToggleResponseDto>.BadRequest("ItemId must be a positive integer.");
            }

            var existing = await _wishlistRepository.FindByCustomerAndItemAsync(
                customerId,
                normalizedType,
                dto.ItemId,
                cancellationToken);

            if (existing != null)
            {
                _wishlistRepository.Delete(existing);
                await _wishlistRepository.SaveChangesAsync(cancellationToken);

                return ServiceResult<WishlistToggleResponseDto>.Ok(new WishlistToggleResponseDto
                {
                    Saved = false,
                    Item = null,
                    RemovedItemId = existing.Id
                });
            }

            var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
            if (customer == null || !customer.IsActive)
            {
                return ServiceResult<WishlistToggleResponseDto>.NotFound($"Active customer with ID {customerId} was not found.");
            }

            var probe = new WishlistItem
            {
                CustomerId = customerId,
                ItemType = normalizedType,
                ItemId = dto.ItemId,
                CreatedAt = DateTime.UtcNow
            };

            var hydratedPreview = await HydrateAsync(probe, cancellationToken);
            if (hydratedPreview == null)
            {
                return ServiceResult<WishlistToggleResponseDto>.NotFound($"{normalizedType} with ID {dto.ItemId} was not found.");
            }

            await _wishlistRepository.AddAsync(probe, cancellationToken);
            await _wishlistRepository.SaveChangesAsync(cancellationToken);

            hydratedPreview.Id = probe.Id;
            return ServiceResult<WishlistToggleResponseDto>.Ok(new WishlistToggleResponseDto
            {
                Saved = true,
                Item = hydratedPreview,
                RemovedItemId = null
            });
        }

        public async Task<ServiceResult> DeleteWishlistItemAsync(
            int id,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult.BadRequest("Wishlist item ID must be a positive integer.");
            }

            var existing = await _wishlistRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return ServiceResult.NotFound($"Wishlist item with ID {id} was not found.");
            }

            if (!isAdmin && (!callerCustomerId.HasValue || callerCustomerId.Value != existing.CustomerId))
            {
                return ServiceResult.Forbidden();
            }

            _wishlistRepository.Delete(existing);
            await _wishlistRepository.SaveChangesAsync(cancellationToken);

            return ServiceResult.NoContent();
        }

        private async Task<WishlistItemDto?> HydrateAsync(WishlistItem item, CancellationToken cancellationToken)
        {
            switch (item.ItemType)
            {
                case "Package":
                    var package = await _packageRepository.GetByIdAsync(item.ItemId, cancellationToken);
                    if (package == null) return null;
                    return new WishlistItemDto
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        ItemType = "Package",
                        ItemId = package.PackageId,
                        ItemName = package.PackageName,
                        Location = package.City ?? package.Destination ?? package.PlacesToVisit,
                        Price = package.Price,
                        PriceLabel = "/ person",
                        Rating = package.Rating,
                        Badge = package.PackageType,
                        ImageUrl = package.ImageSrc,
                        CreatedAt = item.CreatedAt
                    };

                case "Hotel":
                    var hotel = await _hotelRepository.GetByIdAsync(item.ItemId, cancellationToken);
                    if (hotel == null) return null;
                    return new WishlistItemDto
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        ItemType = "Hotel",
                        ItemId = hotel.HotelId,
                        ItemName = hotel.HotelName,
                        Location = string.IsNullOrWhiteSpace(hotel.Country) ? hotel.City : $"{hotel.City}, {hotel.Country}",
                        Price = hotel.Price,
                        PriceLabel = "/ night",
                        Rating = hotel.Rating,
                        Badge = $"{hotel.Rating}★ Hotel",
                        ImageUrl = hotel.ImageUrl,
                        CreatedAt = item.CreatedAt
                    };

                case "Vehicle":
                    var vehicle = await _vehicleRepository.GetByIdAsync(item.ItemId, cancellationToken);
                    if (vehicle == null) return null;
                    var dailyRate = vehicle.PricePerDay > 0 ? vehicle.PricePerDay : vehicle.RatePerHour * 8m;
                    return new WishlistItemDto
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        ItemType = "Vehicle",
                        ItemId = vehicle.VehicleId,
                        ItemName = vehicle.VehicleName,
                        Location = vehicle.City ?? "Multiple Cities",
                        Price = dailyRate,
                        PriceLabel = "/ day",
                        Rating = vehicle.Rating,
                        Badge = vehicle.VehicleType,
                        ImageUrl = vehicle.ImageUrl,
                        CreatedAt = item.CreatedAt
                    };

                default:
                    return null;
            }
        }
    }
}
