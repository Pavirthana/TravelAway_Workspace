using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;

namespace TravelAway.API.Services
{
    public interface IAdminService
    {
        Task<ServiceResult<HotelDto>> CreateHotelAsync(
            CreateHotelDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<HotelDto>> UpdateHotelAsync(
            int id,
            CreateHotelDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult> DeleteHotelAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<VehicleDto>> CreateVehicleAsync(
            CreateVehicleDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<VehicleDto>> UpdateVehicleAsync(
            int id,
            CreateVehicleDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult> DeleteVehicleAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<PackageDto>> CreatePackageAsync(
            CreatePackageDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<PackageDto>> UpdatePackageAsync(
            int id,
            CreatePackageDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult> DeletePackageAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CustomerProfileDto>> GetCustomersAsync(
            string? searchTerm = null,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<PagedResultDto<BookingDto>>> SearchBookingsAsync(
            BookingFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<BookingDto>> UpdateBookingStatusAsync(
            int id,
            UpdateBookingStatusDto dto,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ContactDto>> GetContactsAsync(
            string? status = null,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<ContactDto>> ResolveContactAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
