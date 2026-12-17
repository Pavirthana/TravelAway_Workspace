using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAway.API.Data;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public class WishlistRepository : Repository<WishlistItem>, IWishlistRepository
    {
        public WishlistRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<IReadOnlyList<WishlistItem>> GetByCustomerAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            return await _context.WishlistItems
                .AsNoTracking()
                .Where(w => w.CustomerId == customerId)
                .OrderByDescending(w => w.CreatedAt)
                .ThenByDescending(w => w.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<WishlistItem?> FindByCustomerAndItemAsync(
            int customerId,
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default)
        {
            var normalizedType = itemType.Trim().ToLower();
            return await _context.WishlistItems
                .FirstOrDefaultAsync(
                    w => w.CustomerId == customerId &&
                         w.ItemType.ToLower() == normalizedType &&
                         w.ItemId == itemId,
                    cancellationToken);
        }
    }
}
