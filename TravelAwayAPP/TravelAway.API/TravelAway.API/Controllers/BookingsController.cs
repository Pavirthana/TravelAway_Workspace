using System.Collections.Generic;
using System.Security.Claims;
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
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookingDto>> CreateBooking(
            [FromBody] CreateBookingDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var isAdmin = User.IsInRole("Admin");
            var callerCustomerId = GetAuthenticatedCustomerId();

            int targetCustomerId;
            if (isAdmin && dto.CustomerId.HasValue && dto.CustomerId.Value > 0)
            {
                targetCustomerId = dto.CustomerId.Value;
            }
            else if (callerCustomerId.HasValue)
            {
                if (dto.CustomerId.HasValue && dto.CustomerId.Value != callerCustomerId.Value)
                {
                    return Forbid();
                }

                targetCustomerId = callerCustomerId.Value;
            }
            else
            {
                return Unauthorized(new { message = "Authenticated customer identity is required to create a booking." });
            }

            var result = await _bookingService.CreateBookingAsync(targetCustomerId, dto, cancellationToken);
            if (!result.Succeeded)
            {
                return result.StatusCode switch
                {
                    StatusCodes.Status403Forbidden => Forbid(),
                    StatusCodes.Status404NotFound => NotFound(new { message = result.ErrorMessage }),
                    StatusCodes.Status409Conflict => Conflict(new { message = result.ErrorMessage }),
                    _ => BadRequest(new { message = result.ErrorMessage })
                };
            }

            return CreatedAtAction(nameof(GetBookingById), new { id = result.Booking!.BookingId }, result.Booking);
        }

        // GET: /api/bookings/me
        [HttpGet("me")]
        [ProducesResponseType(typeof(IReadOnlyList<BookingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetMyBookings(
            [FromQuery] string? status = null,
            [FromQuery] string? itemType = null,
            CancellationToken cancellationToken = default)
        {
            var customerId = GetAuthenticatedCustomerId();
            if (!customerId.HasValue)
            {
                return Unauthorized(new { message = "Customer account claim not found in token." });
            }

            var bookings = await _bookingService.GetCustomerBookingsAsync(customerId.Value, status, itemType, cancellationToken);
            return Ok(bookings);
        }

        // GET: /api/bookings/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> GetBookingById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Booking ID must be a positive integer." });
            }

            var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken);
            if (booking == null)
            {
                return NotFound(new { message = $"Booking with ID {id} was not found." });
            }

            if (!CanAccessBooking(booking.CustomerId))
            {
                return Forbid();
            }

            return Ok(_bookingService.MapBooking(booking));
        }

        // GET: /api/bookings/reference/TRV-20261217-ABC123
        [HttpGet("reference/{bookingReference}")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> GetBookingByReference(
            string bookingReference,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(bookingReference))
            {
                return BadRequest(new { message = "Booking reference is required." });
            }

            var booking = await _bookingRepository.GetByReferenceAsync(bookingReference, cancellationToken);
            if (booking == null)
            {
                return NotFound(new { message = $"Booking '{bookingReference}' was not found." });
            }

            if (!CanAccessBooking(booking.CustomerId))
            {
                return Forbid();
            }

            return Ok(_bookingService.MapBooking(booking));
        }

        // PATCH: /api/bookings/5/cancel
        [HttpPatch("{id:int}/cancel")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public Task<ActionResult<BookingDto>> CancelBookingPatch(int id, CancellationToken cancellationToken) =>
            CancelBookingCoreAsync(id, cancellationToken);

        // POST: /api/bookings/5/cancel
        [HttpPost("{id:int}/cancel")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public Task<ActionResult<BookingDto>> CancelBookingPost(int id, CancellationToken cancellationToken) =>
            CancelBookingCoreAsync(id, cancellationToken);

        private async Task<ActionResult<BookingDto>> CancelBookingCoreAsync(int id, CancellationToken cancellationToken)
        {
            var result = await _bookingService.CancelBookingAsync(
                id,
                GetAuthenticatedCustomerId(),
                User.IsInRole("Admin"),
                cancellationToken);

            if (!result.Succeeded)
            {
                return result.StatusCode switch
                {
                    StatusCodes.Status403Forbidden => Forbid(),
                    StatusCodes.Status404NotFound => NotFound(new { message = result.ErrorMessage }),
                    _ => BadRequest(new { message = result.ErrorMessage })
                };
            }

            return Ok(result.Booking);
        }

        private int? GetAuthenticatedCustomerId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) && id > 0 ? id : null;
        }

        private bool CanAccessBooking(int bookingCustomerId)
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

            var callerId = GetAuthenticatedCustomerId();
            return callerId.HasValue && callerId.Value == bookingCustomerId;
        }
    }
}
