using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TravelAway.API.DTOs;
using TravelAway.API.Services;

namespace TravelAway.API.Controllers
{
    /// <summary>
    /// Public Wego-style travel discovery endpoints for packages, hotels, and vehicles
    /// with parameterized EF Core filtering (search, city, minPrice, maxPrice, sortBy) and pagination.
    /// </summary>
    [Route("api")]
    [AllowAnonymous]
    public class CatalogController : ApiControllerBase
    {
        private readonly ICatalogService _catalogService;

        public CatalogController(ICatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        // GET: /api/packages?search=...&city=...&minPrice=...&maxPrice=...&sortBy=...&page=1&pageSize=20
        [HttpGet("packages")]
        [ProducesResponseType(typeof(PagedResultDto<PackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<PackageDto>>> GetPackages(
            [FromQuery] PackageFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchPackagesAsync(filter, cancellationToken));

        // GET: /api/packages/1
        [HttpGet("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> GetPackageById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetPackageByIdAsync(id, cancellationToken));

        // GET: /api/hotels?search=...&city=...&minPrice=...&maxPrice=...&sortBy=...&page=1&pageSize=20
        [HttpGet("hotels")]
        [ProducesResponseType(typeof(PagedResultDto<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<HotelDto>>> GetHotels(
            [FromQuery] HotelFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchHotelsAsync(filter, cancellationToken));

        // GET: /api/hotels/1
        [HttpGet("hotels/{id:int}")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HotelDto>> GetHotelById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetHotelByIdAsync(id, cancellationToken));

        // GET: /api/vehicles?search=...&city=...&minPrice=...&maxPrice=...&sortBy=...&page=1&pageSize=20
        [HttpGet("vehicles")]
        [ProducesResponseType(typeof(PagedResultDto<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<VehicleDto>>> GetVehicles(
            [FromQuery] VehicleFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchVehiclesAsync(filter, cancellationToken));

        // GET: /api/vehicles/1
        [HttpGet("vehicles/{id:int}")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleDto>> GetVehicleById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetVehicleByIdAsync(id, cancellationToken));
    }
}
