using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface IContactRepository : IRepository<Contact>
    {
        Task<IReadOnlyList<Contact>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);
    }
}
