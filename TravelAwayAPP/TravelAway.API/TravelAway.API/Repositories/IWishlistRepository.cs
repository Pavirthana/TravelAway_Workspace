using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface IWishlistRepository : IRepository<WishlistItem>
    {
        Task<IReadOnlyList<WishlistItem>> GetByCustomerAsync(
            int customerId,
            CancellationToken cancellationToken = default);

        Task<WishlistItem?> FindByCustomerAndItemAsync(
            int customerId,
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default);
    }
}
