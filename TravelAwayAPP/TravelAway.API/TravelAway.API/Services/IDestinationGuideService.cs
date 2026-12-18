using TravelAway.API.DTOs;

namespace TravelAway.API.Services
{
    public interface IDestinationGuideService
    {
        Task<List<DestinationGuideSummaryDto>> GetAllGuidesAsync(CancellationToken ct = default);
        Task<DestinationGuideDetailDto?> GetGuideBySlugAsync(string destinationSlug, CancellationToken ct = default);
    }
}
