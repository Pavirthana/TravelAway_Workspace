using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAway.API.Data;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Review>> GetByItemAsync(
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default)
        {
            var normalizedType = itemType.Trim().ToLower();
            return await _context.Reviews
                .AsNoTracking()
                .Include(r => r.Customer)
                .Where(r => r.ItemType.ToLower() == normalizedType && r.ItemId == itemId)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync(cancellationToken);
        }
    }
}
