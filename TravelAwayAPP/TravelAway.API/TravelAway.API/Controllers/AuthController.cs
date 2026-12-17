using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TravelAway.API.DTOs;
using TravelAway.API.Services;

namespace TravelAway.API.Controllers
{
    /// <summary>
    /// Dedicated authentication and registration controller exposing canonical /api/auth/* endpoints
    /// alongside backward-compatible /api/Customer/* and /api/Admin/login route aliases.
    /// </summary>
    [Route("api/[controller]")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: /api/auth/login  (legacy alias: /api/Customer/login)
        [HttpPost("login")]
        [HttpPost("/api/Customer/login")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<AuthResponseDto>> CustomerLogin(
            [FromBody] LoginDto loginDto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _authService.LoginCustomerAsync(loginDto, cancellationToken);
            return ToActionResult(result);
        }

        // POST: /api/auth/register  (legacy alias: /api/Customer/register)
        [HttpPost("register")]
        [HttpPost("/api/Customer/register")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<AuthResponseDto>> Register(
            [FromBody] RegisterDto dto,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _authService.RegisterCustomerAsync(dto, cancellationToken);
            return ToCreatedActionResult(
                result,
                nameof(CustomerController.GetCustomerById),
                "Customer",
                auth => new { id = auth.CustomerId });
        }

        // Legacy-compatible POST: /api/Customer/AddCustomer
        [HttpPost("/api/Customer/AddCustomer")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<AuthResponseDto>> AddCustomer(
            [FromBody] CustomerRegistrationRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _authService.RegisterCustomerLegacyAsync(request, cancellationToken);
            return ToCreatedActionResult(
                result,
                nameof(CustomerController.GetCustomerById),
                "Customer",
                auth => new { id = auth.CustomerId });
        }

        // POST: /api/auth/admin/login  (legacy alias: /api/Admin/login)
        [HttpPost("admin/login")]
        [HttpPost("/api/Admin/login")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
        public ActionResult<AuthResponseDto> AdminLogin([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = _authService.LoginAdmin(loginDto);
            return ToActionResult(result);
        }
    }
}
