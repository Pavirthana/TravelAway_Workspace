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
    /// Authenticated customer-scoped Wishlist (Saved Trips) endpoints.
    /// </summary>
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ApiControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        // GET: /api/wishlist/me
        [HttpGet("me")]
        [ProducesResponseType(typeof(IReadOnlyList<WishlistItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IReadOnlyList<WishlistItemDto>>> GetMyWishlist(
            CancellationToken cancellationToken = default)
        {
            var customerId = GetAuthenticatedCustomerId();
            if (!customerId.HasValue)
            {
                return CreateErrorResult(
                    StatusCodes.Status401Unauthorized,
                    "Customer account claim not found in token.");
            }

            var items = await _wishlistService.GetCustomerWishlistAsync(customerId.Value, cancellationToken);
            return Ok(items);
        }

        // POST: /api/wishlist/toggle
        [HttpPost("toggle")]
        [ProducesResponseType(typeof(WishlistToggleResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WishlistToggleResponseDto>> ToggleWishlist(
            [FromBody] ToggleWishlistDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var customerId = GetAuthenticatedCustomerId();
            if (!customerId.HasValue)
            {
                return CreateErrorResult(
                    StatusCodes.Status401Unauthorized,
                    "Customer account claim not found in token.");
            }

            return ToActionResult(await _wishlistService.ToggleWishlistAsync(customerId.Value, dto, cancellationToken));
        }

        // DELETE: /api/wishlist/{id}
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteWishlistItem(
            int id,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _wishlistService.DeleteWishlistItemAsync(
                id,
                GetAuthenticatedCustomerId(),
                IsAdmin,
                cancellationToken));
    }
}
