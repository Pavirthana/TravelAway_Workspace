using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Validates catalog query bounds and maps repository entities to DTOs across Catalog, Customer, and Admin controllers.
    /// </summary>
    public sealed class CatalogService : ICatalogService
    {
        private readonly IPackageRepository _packageRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public CatalogService(
            IPackageRepository packageRepository,
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository)
        {
            _packageRepository = packageRepository;
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
        }

        public async Task<ServiceResult<PagedResultDto<PackageDto>>> SearchPackagesAsync(
            PackageFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            if (filter.MinPrice < 0 || filter.MaxPrice < 0)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("Price filters cannot be negative.");
            }

            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("MinPrice cannot be greater than MaxPrice.");
            }

            if (filter.MinDays <= 0 || filter.MaxDays <= 0)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("Duration day filters must be positive.");
            }

            if (filter.MinDays.HasValue && filter.MaxDays.HasValue && filter.MinDays > filter.MaxDays)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("MinDays cannot be greater than MaxDays.");
            }

            if (filter.Guests <= 0)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("Guests filter must be at least 1.");
            }

            if (filter.MinRating < 0 || filter.MinRating > 5)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("MinRating must be between 0 and 5.");
            }

            if (filter.TravelStartDate.HasValue && filter.TravelEndDate.HasValue && filter.TravelEndDate <= filter.TravelStartDate)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("TravelEndDate must be after TravelStartDate.");
            }

            var paged = await _packageRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<PagedResultDto<PackageDto>>.Ok(new PagedResultDto<PackageDto>
            {
                Items = paged.Items.Select(DtoMapper.ToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        public async Task<IReadOnlyList<PackageDto>> GetFeaturedPackagesAsync(
            CancellationToken cancellationToken = default)
        {
            var featured = await _packageRepository.GetFeaturedAsync(cancellationToken);
            return featured.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<ServiceResult<PackageDto>> GetPackageByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<PackageDto>.BadRequest("Package ID must be a positive integer.");
            }

            var package = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (package == null)
            {
                return ServiceResult<PackageDto>.NotFound($"Package with ID {id} was not found.");
            }

            return ServiceResult<PackageDto>.Ok(DtoMapper.ToDto(package));
        }

        public async Task<ServiceResult<IReadOnlyList<PackageDto>>> GetPackagesByTypeLegacyAsync(
            string? packageType = null,
            string? searchTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int? guests = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            {
                return ServiceResult<IReadOnlyList<PackageDto>>.BadRequest("minPrice cannot be greater than maxPrice.");
            }

            var normalizedType = string.IsNullOrWhiteSpace(packageType) ||
                                 string.Equals(packageType.Trim(), "null", StringComparison.OrdinalIgnoreCase)
                ? null
                : packageType.Trim();

            var filter = new PackageFilterDto
            {
                PackageType = normalizedType,
                SearchTerm = searchTerm,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Guests = guests,
                SortBy = sortBy,
                SortDescending = sortDescending,
                ActiveOnly = true,
                Page = 1,
                PageSize = 100
            };

            var result = await _packageRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<IReadOnlyList<PackageDto>>.Ok(result.Items.Select(DtoMapper.ToDto).ToList());
        }

        public async Task<ServiceResult<PagedResultDto<HotelDto>>> SearchHotelsAsync(
            HotelFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            if (filter.MinPrice < 0 || filter.MaxPrice < 0)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("Price filters cannot be negative.");
            }

            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("MinPrice cannot be greater than MaxPrice.");
            }

            if (filter.Guests <= 0 || filter.Rooms <= 0)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("Guests and Rooms filters must be at least 1.");
            }

            if (filter.MinRating < 1 || filter.MinRating > 5)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("MinRating must be between 1 and 5.");
            }

            if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue && filter.CheckOutDate <= filter.CheckInDate)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("CheckOutDate must be after CheckInDate.");
            }

            var paged = await _hotelRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<PagedResultDto<HotelDto>>.Ok(new PagedResultDto<HotelDto>
            {
                Items = paged.Items.Select(DtoMapper.ToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        public async Task<IReadOnlyList<HotelDto>> GetAllHotelsLegacyAsync(
            string? city = null,
            string? searchTerm = null,
            int? minRating = null,
            decimal? maxPrice = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            var paged = await _hotelRepository.SearchAsync(new HotelFilterDto
            {
                City = city,
                SearchTerm = searchTerm,
                MinRating = minRating,
                MaxPrice = maxPrice,
                OnlyAvailable = null,
                SortBy = sortBy,
                SortDescending = sortDescending,
                Page = 1,
                PageSize = 100
            }, cancellationToken);

            return paged.Items.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<ServiceResult<HotelDto>> GetHotelByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<HotelDto>.BadRequest("Hotel ID must be a positive integer.");
            }

            var hotel = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (hotel == null)
            {
                return ServiceResult<HotelDto>.NotFound($"Hotel with ID {id} was not found.");
            }

            return ServiceResult<HotelDto>.Ok(DtoMapper.ToDto(hotel));
        }

        public async Task<ServiceResult<PagedResultDto<VehicleDto>>> SearchVehiclesAsync(
            VehicleFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var effectiveMaxPrice = filter.MaxPrice ?? filter.MaxPricePerDay;
            if (filter.MinPrice < 0 || effectiveMaxPrice < 0)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("Price filters cannot be negative.");
            }

            if (filter.MinPrice.HasValue && effectiveMaxPrice.HasValue && filter.MinPrice > effectiveMaxPrice)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("MinPrice cannot be greater than MaxPrice.");
            }

            if (filter.MinSeats <= 0)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("MinSeats filter must be at least 1.");
            }

            if (filter.MinRating < 0 || filter.MinRating > 5)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("MinRating must be between 0 and 5.");
            }

            if (filter.PickupDate.HasValue && filter.ReturnDate.HasValue && filter.ReturnDate <= filter.PickupDate)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("ReturnDate must be after PickupDate.");
            }

            var paged = await _vehicleRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<PagedResultDto<VehicleDto>>.Ok(new PagedResultDto<VehicleDto>
            {
                Items = paged.Items.Select(DtoMapper.ToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        public async Task<IReadOnlyList<VehicleDto>> GetAllVehiclesLegacyAsync(
            string? vehicleType = null,
            string? city = null,
            string? searchTerm = null,
            int? minSeats = null,
            bool? onlyAvailable = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            var paged = await _vehicleRepository.SearchAsync(new VehicleFilterDto
            {
                VehicleType = vehicleType,
                City = city,
                SearchTerm = searchTerm,
                MinSeats = minSeats,
                OnlyAvailable = onlyAvailable,
                SortBy = sortBy,
                SortDescending = sortDescending,
                Page = 1,
                PageSize = 100
            }, cancellationToken);

            return paged.Items.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<ServiceResult<VehicleDto>> GetVehicleByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<VehicleDto>.BadRequest("Vehicle ID must be a positive integer.");
            }

            var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (vehicle == null)
            {
                return ServiceResult<VehicleDto>.NotFound($"Vehicle with ID {id} was not found.");
            }

            return ServiceResult<VehicleDto>.Ok(DtoMapper.ToDto(vehicle));
        }
    }
}
