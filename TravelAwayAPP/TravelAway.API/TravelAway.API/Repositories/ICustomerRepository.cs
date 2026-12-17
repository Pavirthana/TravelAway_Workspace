using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
        Task<Customer?> GetWithBookingsAsync(int customerId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Customer>> SearchAsync(string? searchTerm, CancellationToken cancellationToken = default);
    }
}