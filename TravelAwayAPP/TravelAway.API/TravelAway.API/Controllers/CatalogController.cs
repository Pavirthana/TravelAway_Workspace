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
    /// Public one-stop travel discovery endpoints for unified multi-vertical catalog search,
    /// packages, stays (all 11 property types), and transport (all 10 vehicle modes),
    /// plus Admin-protected package management routes (/api/packages POST/PUT/DELETE).
    /// </summary>
    [Route("api")]
    [AllowAnonymous]
    public class CatalogController : ApiControllerBase
    {
        private readonly ICatalogService _catalogService;
        private readonly IAdminService? _adminService;

        public CatalogController(
            ICatalogService catalogService,
            IAdminService? adminService = null)
        {
            _catalogService = catalogService;
            _adminService = adminService;
        }

        // ====================================================================
        // UNIFIED ONE-STOP CATALOG (/api/catalog/*)
        // ====================================================================

        // GET: /api/catalog/search?vertical=all&q=...&city=...&type=...&minPrice=...&maxPrice=...&guests=...&sort=...&page=1&pageSize=12
        [HttpGet("catalog/search")]
        [ProducesResponseType(typeof(PagedResultDto<UnifiedCatalogItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<UnifiedCatalogItemDto>>> SearchCatalog(
            [FromQuery] UnifiedCatalogSearchFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchUnifiedCatalogAsync(filter, cancellationToken));

        // GET: /api/catalog/{vertical}/{id}
        [HttpGet("catalog/{vertical}/{id:int}")]
        [ProducesResponseType(typeof(UnifiedCatalogItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UnifiedCatalogItemDto>> GetCatalogItem(
            string vertical,
            int id,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetUnifiedItemByIdAsync(vertical, id, cancellationToken));

        // GET: /api/catalog/facets
        [HttpGet("catalog/facets")]
        [ProducesResponseType(typeof(CatalogFacetsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<CatalogFacetsDto>> GetCatalogFacets(
            CancellationToken cancellationToken = default) =>
            Ok(await _catalogService.GetCatalogFacetsAsync(cancellationToken));

        // ====================================================================
        // PACKAGES (/api/packages — Public GET + Admin CRUD)
        // ====================================================================

        // GET: /api/packages?search=...&city=...&tag=...&minPrice=...&maxPrice=...&sortBy=...&page=1&pageSize=20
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

        // POST: /api/packages (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost("packages")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PackageDto>> CreatePackage(
            [FromBody] CreatePackageDto dto,
            CancellationToken cancellationToken = default)
        {
            if (_adminService == null)
            {
                return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Admin service unavailable.");
            }
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _adminService.CreatePackageAsync(dto, cancellationToken);
            if (!result.Succeeded)
            {
                return ToActionResult(result);
            }

            return CreatedAtAction(nameof(GetPackageById), new { id = result.Data!.PackageId }, result.Data);
        }

        // PUT: /api/packages/{id} (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPut("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> UpdatePackage(
            int id,
            [FromBody] CreatePackageDto dto,
            CancellationToken cancellationToken = default)
        {
            if (_adminService == null)
            {
                return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Admin service unavailable.");
            }
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _adminService.UpdatePackageAsync(id, dto, cancellationToken));
        }

        // DELETE: /api/packages/{id} (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpDelete("packages/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePackage(int id, CancellationToken cancellationToken = default)
        {
            if (_adminService == null)
            {
                return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Admin service unavailable.");
            }

            return ToActionResult(await _adminService.DeletePackageAsync(id, cancellationToken));
        }

        // ====================================================================
        // STAYS / HOTELS (/api/hotels & /api/stays)
        // ====================================================================

        // GET: /api/hotels and /api/stays
        [HttpGet("hotels")]
        [HttpGet("stays")]
        [ProducesResponseType(typeof(PagedResultDto<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<HotelDto>>> GetHotels(
            [FromQuery] HotelFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchHotelsAsync(filter, cancellationToken));

        // GET: /api/hotels/1 and /api/stays/1
        [HttpGet("hotels/{id:int}")]
        [HttpGet("stays/{id:int}")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HotelDto>> GetHotelById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetHotelByIdAsync(id, cancellationToken));

        // ====================================================================
        // TRANSPORT / VEHICLES (/api/vehicles & /api/transport)
        // ====================================================================

        // GET: /api/vehicles and /api/transport
        [HttpGet("vehicles")]
        [HttpGet("transport")]
        [ProducesResponseType(typeof(PagedResultDto<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<VehicleDto>>> GetVehicles(
            [FromQuery] VehicleFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchVehiclesAsync(filter, cancellationToken));

        // GET: /api/vehicles/1 and /api/transport/1
        [HttpGet("vehicles/{id:int}")]
        [HttpGet("transport/{id:int}")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleDto>> GetVehicleById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetVehicleByIdAsync(id, cancellationToken));
    }
}
