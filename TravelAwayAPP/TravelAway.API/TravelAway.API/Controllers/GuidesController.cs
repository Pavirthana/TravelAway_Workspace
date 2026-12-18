using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAway.API.Services;

namespace TravelAway.API.Controllers
{
    [Route("api/guides")]
    [ApiController]
    [AllowAnonymous]
    public class GuidesController : ApiControllerBase
    {
        private readonly IDestinationGuideService _guideService;

        public GuidesController(IDestinationGuideService guideService)
        {
            _guideService = guideService;
        }

        /// <summary>Lists all available Door-to-Door Trip Companion destination guides.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAllGuides(CancellationToken ct)
        {
            var guides = await _guideService.GetAllGuidesAsync(ct);
            return Ok(guides);
        }

        /// <summary>Returns the full Door-to-Door Trip Companion survival guide for a destination slug or city keyword.</summary>
        [HttpGet("{destinationSlug}")]
        public async Task<IActionResult> GetGuideBySlug(string destinationSlug, CancellationToken ct)
        {
            var guide = await _guideService.GetGuideBySlugAsync(destinationSlug, ct);
            if (guide == null)
            {
                return CreateErrorResult(
                    StatusCodes.Status404NotFound,
                    $"No Door-to-Door Trip Companion guide found for '{destinationSlug}'.");
            }

            return Ok(guide);
        }
    }
}
