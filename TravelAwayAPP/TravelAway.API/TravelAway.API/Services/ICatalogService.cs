using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;

namespace TravelAway.API.Services
{
    public interface ICatalogService
    {
        Task<ServiceResult<PagedResultDto<PackageDto>>> SearchPackagesAsync(
            PackageFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<PackageDto>> GetFeaturedPackagesAsync(
            CancellationToken cancellationToken = default);

        Task<ServiceResult<PackageDto>> GetPackageByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<IReadOnlyList<PackageDto>>> GetPackagesByTypeLegacyAsync(
            string? packageType = null,
            string? searchTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int? guests = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<PagedResultDto<HotelDto>>> SearchHotelsAsync(
            HotelFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<HotelDto>> GetAllHotelsLegacyAsync(
            string? city = null,
            string? searchTerm = null,
            int? minRating = null,
            decimal? maxPrice = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<HotelDto>> GetHotelByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<PagedResultDto<VehicleDto>>> SearchVehiclesAsync(
            VehicleFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<VehicleDto>> GetAllVehiclesLegacyAsync(
            string? vehicleType = null,
            string? city = null,
            string? searchTerm = null,
            int? minSeats = null,
            bool? onlyAvailable = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<VehicleDto>> GetVehicleByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>> SearchUnifiedCatalogAsync(
            UnifiedCatalogSearchFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<UnifiedCatalogItemDto>> GetUnifiedItemByIdAsync(
            string vertical,
            int id,
            CancellationToken cancellationToken = default);

        Task<CatalogFacetsDto> GetCatalogFacetsAsync(
            CancellationToken cancellationToken = default);
    }
}
