using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAway.API.Data;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public class ContactRepository : Repository<Contact>, IContactRepository
    {
        public ContactRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Contact>> GetByStatusAsync(string status, CancellationToken cancellationToken = default)
        {
            var query = _context.Contacts.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normalized = status.Trim().ToLower();
                query = query.Where(c => c.Status.ToLower() == normalized);
            }

            return await query
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
