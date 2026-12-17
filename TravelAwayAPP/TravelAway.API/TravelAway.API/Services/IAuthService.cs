using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;

namespace TravelAway.API.Services
{
    public interface IAuthService
    {
        Task<ServiceResult<AuthResponseDto>> LoginCustomerAsync(
            LoginDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<AuthResponseDto>> RegisterCustomerAsync(
            RegisterDto dto,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<AuthResponseDto>> RegisterCustomerLegacyAsync(
            CustomerRegistrationRequest request,
            CancellationToken cancellationToken = default);

        ServiceResult<AuthResponseDto> LoginAdmin(LoginDto dto);
    }
}
