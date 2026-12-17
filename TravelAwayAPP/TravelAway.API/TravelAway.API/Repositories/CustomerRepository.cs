using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAway.API.Data;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            var normalizedEmail = email.Trim().ToLower();
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.EmailId.ToLower() == normalizedEmail, cancellationToken);
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            var normalizedEmail = email.Trim().ToLower();
            return await _context.Customers
                .AsNoTracking()
                .AnyAsync(c => c.EmailId.ToLower() == normalizedEmail, cancellationToken);
        }

        public async Task<Customer?> GetWithBookingsAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Customers
                .AsNoTracking()
                .Include(c => c.Bookings)
                    .ThenInclude(b => b.Package)
                .Include(c => c.Bookings)
                    .ThenInclude(b => b.Hotel)
                .Include(c => c.Bookings)
                    .ThenInclude(b => b.Vehicle)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId, cancellationToken);
        }

        public async Task<IReadOnlyList<Customer>> SearchAsync(string? searchTerm, CancellationToken cancellationToken = default)
        {
            var query = _context.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(c =>
                    c.FirstName.ToLower().Contains(term) ||
                    c.LastName.ToLower().Contains(term) ||
                    c.EmailId.ToLower().Contains(term));
            }

            return await query
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .ToListAsync(cancellationToken);
        }
    }
}