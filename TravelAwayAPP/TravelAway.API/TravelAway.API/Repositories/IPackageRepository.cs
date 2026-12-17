using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface IPackageRepository : IRepository<Package>
    {
        Task<IReadOnlyList<Package>> GetByTypeAsync(string? packageType, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Package>> GetFeaturedAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<Package>> SearchAsync(PackageFilterDto filter, CancellationToken cancellationToken = default);
    }
}
