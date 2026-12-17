using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;

namespace TravelAway.API.Services
{
    public interface IWishlistService
    {
        Task<IReadOnlyList<WishlistItemDto>> GetCustomerWishlistAsync(
            int customerId,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<WishlistToggleResponseDto>> ToggleWishlistAsync(
            int customerId,
            ToggleWishlistDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult> DeleteWishlistItemAsync(
            int id,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default);
    }
}
