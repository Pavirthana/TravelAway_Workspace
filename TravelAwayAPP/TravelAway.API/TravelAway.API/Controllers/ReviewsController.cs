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
    /// Thin HTTP boundary for public item review/rating queries and authenticated customer review submissions.
    /// </summary>
    [Route("api/[controller]")]
    public class ReviewsController : ApiControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET: /api/reviews/{itemType}/{itemId}
        [AllowAnonymous]
        [HttpGet("{itemType}/{itemId:int}")]
        [ProducesResponseType(typeof(ReviewSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReviewSummaryDto>> GetItemReviews(
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default) =>
            ToActionResult(await _reviewService.GetItemReviewsAsync(itemType, itemId, cancellationToken));

        // GET: /api/packages/{itemId}/reviews
        [AllowAnonymous]
        [HttpGet("/api/packages/{itemId:int}/reviews")]
        [ProducesResponseType(typeof(ReviewSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public Task<ActionResult<ReviewSummaryDto>> GetPackageReviews(
            int itemId,
            CancellationToken cancellationToken = default) =>
            GetItemReviews("Package", itemId, cancellationToken);

        // GET: /api/hotels/{itemId}/reviews
        [AllowAnonymous]
        [HttpGet("/api/hotels/{itemId:int}/reviews")]
        [ProducesResponseType(typeof(ReviewSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public Task<ActionResult<ReviewSummaryDto>> GetHotelReviews(
            int itemId,
            CancellationToken cancellationToken = default) =>
            GetItemReviews("Hotel", itemId, cancellationToken);

        // GET: /api/vehicles/{itemId}/reviews
        [AllowAnonymous]
        [HttpGet("/api/vehicles/{itemId:int}/reviews")]
        [ProducesResponseType(typeof(ReviewSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public Task<ActionResult<ReviewSummaryDto>> GetVehicleReviews(
            int itemId,
            CancellationToken cancellationToken = default) =>
            GetItemReviews("Vehicle", itemId, cancellationToken);

        // POST: /api/reviews
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReviewDto>> CreateReview(
            [FromBody] CreateReviewDto dto,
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
                    "Authenticated customer account is required to submit a review.");
            }

            var result = await _reviewService.CreateReviewAsync(customerId.Value, dto, cancellationToken);
            return ToCreatedActionResult(
                result,
                nameof(GetItemReviews),
                null,
                r => new { itemType = r.ItemType, itemId = r.ItemId });
        }
    }
}
