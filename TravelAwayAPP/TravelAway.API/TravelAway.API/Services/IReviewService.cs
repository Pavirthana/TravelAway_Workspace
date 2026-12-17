using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;

namespace TravelAway.API.Services
{
    public interface IReviewService
    {
        Task<ServiceResult<ReviewSummaryDto>> GetItemReviewsAsync(
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default);

        Task<ServiceResult<ReviewDto>> CreateReviewAsync(
            int customerId,
            CreateReviewDto dto,
            CancellationToken cancellationToken = default);
    }
}
