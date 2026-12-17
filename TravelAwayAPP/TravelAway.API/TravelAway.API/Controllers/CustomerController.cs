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
    /// Thin customer-facing HTTP controller delegating catalog discovery to ICatalogService,
    /// profile/contact operations to ICustomerService, and booking workflows to IBookingService.
    /// Authentication &amp; registration live in AuthController (including /api/Customer/* route aliases).
    /// </summary>
    [Route("api/[controller]")]
    public class CustomerController : ApiControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly ICatalogService _catalogService;
        private readonly IBookingService _bookingService;

        public CustomerController(
            ICustomerService customerService,
            ICatalogService catalogService,
            IBookingService bookingService)
        {
            _customerService = customerService;
            _catalogService = catalogService;
            _bookingService = bookingService;
        }

        // ====================================================================
        // PUBLIC CATALOG BROWSING (AllowAnonymous)
        // ====================================================================

        // GET: /api/Customer/packages
        [AllowAnonymous]
        [HttpGet("packages")]
        [ProducesResponseType(typeof(PagedResultDto<PackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<PackageDto>>> SearchPackages(
            [FromQuery] PackageFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchPackagesAsync(filter, cancellationToken));

        // GET: /api/Customer/packages/featured
        [AllowAnonymous]
        [HttpGet("packages/featured")]
        [ProducesResponseType(typeof(IReadOnlyList<PackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<PackageDto>>> GetFeaturedPackages(
            CancellationToken cancellationToken = default) =>
            Ok(await _catalogService.GetFeaturedPackagesAsync(cancellationToken));

        // GET: /api/Customer/packages/1
        [AllowAnonymous]
        [HttpGet("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> GetPackageById(int id, CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetPackageByIdAsync(id, cancellationToken));

        // Legacy-compatible public GET: /api/Customer/GetAllPackageDetailsByPackageType
        [AllowAnonymous]
        [HttpGet("GetAllPackageDetailsByPackageType")]
        [ProducesResponseType(typeof(IReadOnlyList<PackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<PackageDto>>> GetAllPackageDetailsByPackageType(
            [FromQuery] string? packagetype = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int? guests = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetPackagesByTypeLegacyAsync(
                packagetype, searchTerm, minPrice, maxPrice, guests, sortBy, sortDescending, cancellationToken));

        // Legacy-compatible public GET: /api/Customer/GetPackageDetailsByPackageId?packId=1
        [AllowAnonymous]
        [HttpGet("GetPackageDetailsByPackageId")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> GetPackageDetailsByPackageId(
            [FromQuery] int? packId,
            [FromQuery] int? id,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.GetPackageByIdAsync(packId ?? id ?? 0, cancellationToken));

        // GET: /api/Customer/hotels
        [AllowAnonymous]
        [HttpGet("hotels")]
        [ProducesResponseType(typeof(PagedResultDto<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<HotelDto>>> SearchHotels(
            [FromQuery] HotelFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchHotelsAsync(filter, cancellationToken));

        // GET: /api/Customer/vehicles
        [AllowAnonymous]
        [HttpGet("vehicles")]
        [ProducesResponseType(typeof(PagedResultDto<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<VehicleDto>>> SearchVehicles(
            [FromQuery] VehicleFilterDto filter,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _catalogService.SearchVehiclesAsync(filter, cancellationToken));

        // ====================================================================
        // PROTECTED CUSTOMER PROFILE & MUTATION ENDPOINTS ([Authorize])
        // ====================================================================

        // GET: /api/Customer/1
        [Authorize]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerProfileDto>> GetCustomerById(
            int id,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _customerService.GetProfileAsync(id, GetAuthenticatedCustomerId(), IsAdmin, cancellationToken));

        // PUT: /api/Customer/1
        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerProfileDto>> UpdateProfile(
            int id,
            [FromBody] CustomerUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _customerService.UpdateProfileAsync(
                id, dto, GetAuthenticatedCustomerId(), IsAdmin, cancellationToken));
        }

        // Legacy-compatible PUT: /api/Customer/UpdateCustomer
        [Authorize]
        [HttpPut("UpdateCustomer")]
        [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CustomerProfileDto>> UpdateCustomer(
            [FromBody] CustomerUpdateRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _customerService.UpdateCustomerLegacyAsync(
                request, GetAuthenticatedCustomerId(), IsAdmin, cancellationToken));
        }

        // ====================================================================
        // PROTECTED TRAVEL BOOKINGS ([Authorize]) & PUBLIC CONTACT INQUIRY
        // ====================================================================

        // POST: /api/Customer/bookings
        [Authorize]
        [HttpPost("bookings")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookingDto>> CreateBooking(
            [FromBody] CreateBookingDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (!TryResolveBookingCustomerId(dto.CustomerId, out var targetCustomerId, out var errorResult))
            {
                return errorResult!;
            }

            var result = await _bookingService.CreateBookingAsync(targetCustomerId, dto, cancellationToken);
            if (!result.Succeeded)
            {
                return CreateErrorResult(result.StatusCode, result.ErrorMessage);
            }

            return CreatedAtAction(
                nameof(GetBookingByReference),
                new { bookingReference = result.Booking!.BookingReference },
                result.Booking);
        }

        // GET: /api/Customer/1/bookings
        [Authorize]
        [HttpGet("{customerId:int}/bookings")]
        [ProducesResponseType(typeof(IReadOnlyList<BookingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetCustomerBookings(
            int customerId,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _customerService.GetCustomerBookingsAsync(
                customerId, GetAuthenticatedCustomerId(), IsAdmin, cancellationToken));

        // GET: /api/Customer/bookings/TRV-20261217-ABC123
        [Authorize]
        [HttpGet("bookings/{bookingReference}")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> GetBookingByReference(
            string bookingReference,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _customerService.GetBookingByReferenceAsync(
                bookingReference, GetAuthenticatedCustomerId(), IsAdmin, cancellationToken));

        // PATCH: /api/Customer/bookings/5/cancel
        [Authorize]
        [HttpPatch("bookings/{bookingId:int}/cancel")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> CancelBooking(
            int bookingId,
            CancellationToken cancellationToken = default)
        {
            var result = await _bookingService.CancelBookingAsync(
                bookingId,
                GetAuthenticatedCustomerId(),
                IsAdmin,
                cancellationToken);

            return result.Succeeded
                ? Ok(result.Booking)
                : CreateErrorResult(result.StatusCode, result.ErrorMessage);
        }

        // POST: /api/Customer/contact
        [AllowAnonymous]
        [HttpPost("contact")]
        [ProducesResponseType(typeof(ContactDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ContactDto>> SubmitContact(
            [FromBody] CreateContactDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            return ToActionResult(await _customerService.SubmitContactAsync(dto, cancellationToken));
        }
    }
}