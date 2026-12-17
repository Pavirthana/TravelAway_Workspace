using System.Collections.Generic;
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
    /// Thin administrative HTTP controller protected strictly by the Admin role.
    /// All business rules and persistence orchestration live in IAdminService and ICatalogService.
    /// </summary>
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ApiControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ICatalogService _catalogService;

        public AdminController(
            IAdminService adminService,
            ICatalogService catalogService)
        {
            _adminService = adminService;
            _catalogService = catalogService;
        }

        // ====================================================================
        // HOTELS (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/hotels
        [HttpGet("hotels")]
        [ProducesResponseType(typeof(PagedResultDto<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<HotelDto>>> SearchHotels(
            [FromQuery] HotelFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchHotelsAsync(filter, cancellationToken));

        // Legacy-compatible GET: /api/Admin/GetAllHotel
        [HttpGet("GetAllHotel")]
        [ProducesResponseType(typeof(IReadOnlyList<HotelDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<HotelDto>>> GetAllHotel(
            [FromQuery] string? city = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? minRating = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            CancellationToken cancellationToken = default) =>
            Ok(await _catalogService.GetAllHotelsLegacyAsync(city, searchTerm, minRating, maxPrice, sortBy, sortDescending, cancellationToken));

        // GET: /api/Admin/hotels/1
        [HttpGet("hotels/{id:int}")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HotelDto>> GetHotelById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetHotelByIdAsync(id, cancellationToken));

        // POST: /api/Admin/hotels
        [HttpPost("hotels")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<ActionResult<HotelDto>> CreateHotel(
            [FromBody] CreateHotelDto dto,
            CancellationToken cancellationToken = default) =>
            CreateHotelCoreAsync(dto, cancellationToken);

        // Legacy-compatible POST: /api/Admin/AddHotel
        [HttpPost("AddHotel")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<ActionResult<HotelDto>> AddHotel(
            [FromBody] CreateHotelDto dto,
            CancellationToken cancellationToken = default) =>
            CreateHotelCoreAsync(dto, cancellationToken);

        // PUT: /api/Admin/hotels/1
        [HttpPut("hotels/{id:int}")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HotelDto>> UpdateHotel(
            int id,
            [FromBody] CreateHotelDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _adminService.UpdateHotelAsync(id, dto, cancellationToken));
        }

        // DELETE: /api/Admin/hotels/1
        [HttpDelete("hotels/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteHotel(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _adminService.DeleteHotelAsync(id, cancellationToken));

        // ====================================================================
        // VEHICLES (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/vehicles
        [HttpGet("vehicles")]
        [ProducesResponseType(typeof(PagedResultDto<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<VehicleDto>>> SearchVehicles(
            [FromQuery] VehicleFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchVehiclesAsync(filter, cancellationToken));

        // Legacy-compatible GET: /api/Admin/GetAllVehicles
        [HttpGet("GetAllVehicles")]
        [ProducesResponseType(typeof(IReadOnlyList<VehicleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<VehicleDto>>> GetAllVehicles(
            [FromQuery] string? vehicleType = null,
            [FromQuery] string? city = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? minSeats = null,
            [FromQuery] bool? onlyAvailable = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            CancellationToken cancellationToken = default) =>
            Ok(await _catalogService.GetAllVehiclesLegacyAsync(vehicleType, city, searchTerm, minSeats, onlyAvailable, sortBy, sortDescending, cancellationToken));

        // GET: /api/Admin/vehicles/1
        [HttpGet("vehicles/{id:int}")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleDto>> GetVehicleById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetVehicleByIdAsync(id, cancellationToken));

        // POST: /api/Admin/vehicles
        [HttpPost("vehicles")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<ActionResult<VehicleDto>> CreateVehicle(
            [FromBody] CreateVehicleDto dto,
            CancellationToken cancellationToken = default) =>
            CreateVehicleCoreAsync(dto, cancellationToken);

        // Legacy-compatible POST: /api/Admin/AddVehicle
        [HttpPost("AddVehicle")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<ActionResult<VehicleDto>> AddVehicle(
            [FromBody] CreateVehicleDto dto,
            CancellationToken cancellationToken = default) =>
            CreateVehicleCoreAsync(dto, cancellationToken);

        // PUT: /api/Admin/vehicles/1
        [HttpPut("vehicles/{id:int}")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleDto>> UpdateVehicle(
            int id,
            [FromBody] CreateVehicleDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _adminService.UpdateVehicleAsync(id, dto, cancellationToken));
        }

        // DELETE: /api/Admin/vehicles/1
        [HttpDelete("vehicles/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteVehicle(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _adminService.DeleteVehicleAsync(id, cancellationToken));

        // ====================================================================
        // PACKAGES (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/packages
        [HttpGet("packages")]
        [ProducesResponseType(typeof(PagedResultDto<PackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<PackageDto>>> SearchPackages(
            [FromQuery] PackageFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchPackagesAsync(filter, cancellationToken));

        // GET: /api/Admin/packages/1
        [HttpGet("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> GetPackageById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetPackageByIdAsync(id, cancellationToken));

        // POST: /api/Admin/packages
        [HttpPost("packages")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PackageDto>> CreatePackage(
            [FromBody] CreatePackageDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _adminService.CreatePackageAsync(dto, cancellationToken);
            return ToCreatedActionResult(result, nameof(GetPackageById), null, p => new { id = p.PackageId });
        }

        // PUT: /api/Admin/packages/1
        [HttpPut("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> UpdatePackage(
            int id,
            [FromBody] CreatePackageDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _adminService.UpdatePackageAsync(id, dto, cancellationToken));
        }

        // DELETE: /api/Admin/packages/1
        [HttpDelete("packages/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePackage(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _adminService.DeletePackageAsync(id, cancellationToken));

        // ====================================================================
        // CUSTOMERS, BOOKINGS & CONTACTS (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/customers?searchTerm=...
        [HttpGet("customers")]
        [ProducesResponseType(typeof(IReadOnlyList<CustomerProfileDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<CustomerProfileDto>>> GetCustomers(
            [FromQuery] string? searchTerm = null,
            CancellationToken cancellationToken = default) =>
            Ok(await _adminService.GetCustomersAsync(searchTerm, cancellationToken));

        // GET: /api/Admin/bookings
        [HttpGet("bookings")]
        [ProducesResponseType(typeof(PagedResultDto<BookingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<BookingDto>>> SearchBookings(
            [FromQuery] BookingFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _adminService.SearchBookingsAsync(filter, cancellationToken));

        // PATCH: /api/Admin/bookings/5/status
        [HttpPatch("bookings/{id:int}/status")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> UpdateBookingStatus(
            int id,
            [FromBody] UpdateBookingStatusDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _adminService.UpdateBookingStatusAsync(id, dto, cancellationToken));
        }

        // GET: /api/Admin/contacts?status=New
        [HttpGet("contacts")]
        [ProducesResponseType(typeof(IReadOnlyList<ContactDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ContactDto>>> GetContacts(
            [FromQuery] string? status = null,
            CancellationToken cancellationToken = default) =>
            Ok(await _adminService.GetContactsAsync(status, cancellationToken));

        // PATCH: /api/Admin/contacts/5/resolve
        [HttpPatch("contacts/{id:int}/resolve")]
        [ProducesResponseType(typeof(ContactDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ContactDto>> ResolveContact(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _adminService.ResolveContactAsync(id, cancellationToken));

        private async Task<ActionResult<HotelDto>> CreateHotelCoreAsync(
            CreateHotelDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _adminService.CreateHotelAsync(dto, cancellationToken);
            return ToCreatedActionResult(result, nameof(GetHotelById), null, h => new { id = h.HotelId });
        }

        private async Task<ActionResult<VehicleDto>> CreateVehicleCoreAsync(
            CreateVehicleDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _adminService.CreateVehicleAsync(dto, cancellationToken);
            return ToCreatedActionResult(result, nameof(GetVehicleById), null, v => new { id = v.VehicleId });
        }
    }
}