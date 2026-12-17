using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<Booking?> GetByIdWithDetailsAsync(int bookingId, CancellationToken cancellationToken = default);
        Task<Booking?> GetByReferenceAsync(string bookingReference, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);
        Task<PagedResultDto<Booking>> SearchAsync(BookingFilterDto filter, CancellationToken cancellationToken = default);
        Task<int> GetBookedHotelRoomsCountAsync(int hotelId, DateTime startDate, DateTime endDate, int? excludeBookingId = null, CancellationToken cancellationToken = default);
        Task<bool> HasOverlappingVehicleBookingAsync(int vehicleId, DateTime startDate, DateTime endDate, int? excludeBookingId = null, CancellationToken cancellationToken = default);
        Task<bool> HasOverlappingCustomerPackageBookingAsync(int customerId, int packageId, DateTime startDate, DateTime endDate, int? excludeBookingId = null, CancellationToken cancellationToken = default);
    }
}
