using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Services
{
    public sealed record BookingOperationResult(
        int StatusCode,
        BookingDto? Booking = null,
        string? ErrorMessage = null)
    {
        public bool Succeeded => StatusCode is >= 200 and < 300;
    }

    public interface IBookingService
    {
        Task<BookingOperationResult> CreateBookingAsync(
            int targetCustomerId,
            CreateBookingDto dto,
            CancellationToken cancellationToken = default);

        Task<BookingOperationResult> CancelBookingAsync(
            int bookingId,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<BookingDto>> GetCustomerBookingsAsync(
            int customerId,
            string? status = null,
            string? itemType = null,
            CancellationToken cancellationToken = default);

        BookingDto MapBooking(Booking booking);
    }
}
