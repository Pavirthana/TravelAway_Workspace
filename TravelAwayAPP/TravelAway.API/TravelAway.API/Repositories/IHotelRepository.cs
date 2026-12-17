using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface IHotelRepository : IRepository<Hotel>
    {
        Task<IReadOnlyList<Hotel>> GetByCityAsync(string city, CancellationToken cancellationToken = default);
        Task<PagedResultDto<Hotel>> SearchAsync(HotelFilterDto filter, CancellationToken cancellationToken = default);
    }
}
