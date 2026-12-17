using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IReadOnlyList<Review>> GetByItemAsync(
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default);
    }
}
