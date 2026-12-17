using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;

namespace TravelAway.API.Services
{
    public interface ICustomerService
    {
        Task<ServiceResult<CustomerProfileDto>> GetProfileAsync(
            int targetCustomerId,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<CustomerProfileDto>> UpdateProfileAsync(
            int targetCustomerId,
            CustomerUpdateDto dto,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<CustomerProfileDto>> UpdateCustomerLegacyAsync(
            CustomerUpdateRequest request,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<IReadOnlyList<BookingDto>>> GetCustomerBookingsAsync(
            int targetCustomerId,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<BookingDto>> GetBookingByReferenceAsync(
            string bookingReference,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<ContactDto>> SubmitContactAsync(
            CreateContactDto dto,
            CancellationToken cancellationToken = default);
    }
}
