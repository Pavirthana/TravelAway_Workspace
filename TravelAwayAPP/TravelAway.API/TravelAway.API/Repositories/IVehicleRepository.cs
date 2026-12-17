using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface IVehicleRepository : IRepository<Vehicle>
    {
        Task<IReadOnlyList<Vehicle>> GetAvailableAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<Vehicle>> SearchAsync(VehicleFilterDto filter, CancellationToken cancellationToken = default);
    }
}
