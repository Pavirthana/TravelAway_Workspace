using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TravelAway.API.DTOs;
using TravelAway.API.Repositories;
using TravelAway.API.Services;

namespace TravelAway.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ApiControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IBookingRepository _bookingRepository;

        public BookingsController(
            IBookingService bookingService,
            IBookingRepository bookingRepository)
        {
            _bookingService = bookingService;
            _bookingRepository = bookingRepository;
        }

        // POST: /api/bookings
        [HttpPost]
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

            return CreatedAtAction(nameof(GetBookingById), new { id = result.Booking!.BookingId }, result.Booking);
        }

        // GET: /api/bookings/me
        [HttpGet("me")]
        [ProducesResponseType(typeof(IReadOnlyList<BookingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetMyBookings(
            [FromQuery] string? status = null,
            [FromQuery] string? itemType = null,
            CancellationToken cancellationToken = default)
        {
            var customerId = GetAuthenticatedCustomerId();
            if (!customerId.HasValue)
            {
                return CreateErrorResult(StatusCodes.Status401Unauthorized, "Customer account claim not found in token.");
            }

            var bookings = await _bookingService.GetCustomerBookingsAsync(customerId.Value, status, itemType, cancellationToken);
            return Ok(bookings);
        }

        // GET: /api/bookings/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> GetBookingById(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return CreateErrorResult(StatusCodes.Status400BadRequest, "Booking ID must be a positive integer.");
            }

            var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken);
            if (booking == null)
            {
                return CreateErrorResult(StatusCodes.Status404NotFound, $"Booking with ID {id} was not found.");
            }

            if (!CanAccessCustomer(booking.CustomerId))
            {
                return Forbid();
            }

            return Ok(_bookingService.MapBooking(booking));
        }

        // GET: /api/bookings/reference/TRV-20261217-ABC123
        [HttpGet("reference/{bookingReference}")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> GetBookingByReference(
            string bookingReference,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(bookingReference))
            {
                return CreateErrorResult(StatusCodes.Status400BadRequest, "Booking reference is required.");
            }

            var booking = await _bookingRepository.GetByReferenceAsync(bookingReference, cancellationToken);
            if (booking == null)
            {
                return CreateErrorResult(StatusCodes.Status404NotFound, $"Booking '{bookingReference}' was not found.");
            }

            if (!CanAccessCustomer(booking.CustomerId))
            {
                return Forbid();
            }

            return Ok(_bookingService.MapBooking(booking));
        }

        // PATCH: /api/bookings/5/cancel
        [HttpPatch("{id:int}/cancel")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public Task<ActionResult<BookingDto>> CancelBookingPatch(int id, CancellationToken cancellationToken = default) =>
            CancelBookingCoreAsync(id, cancellationToken);

        // POST: /api/bookings/5/cancel
        [HttpPost("{id:int}/cancel")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public Task<ActionResult<BookingDto>> CancelBookingPost(int id, CancellationToken cancellationToken = default) =>
            CancelBookingCoreAsync(id, cancellationToken);

        private async Task<ActionResult<BookingDto>> CancelBookingCoreAsync(int id, CancellationToken cancellationToken)
        {
            var result = await _bookingService.CancelBookingAsync(
                id,
                GetAuthenticatedCustomerId(),
                IsAdmin,
                cancellationToken);

            return result.Succeeded
                ? Ok(result.Booking)
                : CreateErrorResult(result.StatusCode, result.ErrorMessage);
        }
    }
}
