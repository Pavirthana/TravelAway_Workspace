using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TravelAway.API.Services;

namespace TravelAway.API.Controllers
{
    /// <summary>
    /// Shared thin-controller base providing authenticated claims helpers and uniform RFC 7807 ProblemDetails mapping.
    /// </summary>
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected bool IsAdmin => User?.IsInRole("Admin") == true;

        protected int? GetAuthenticatedCustomerId()
        {
            var claim = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) && id > 0 ? id : null;
        }

        protected bool CanAccessCustomer(int targetCustomerId)
        {
            if (IsAdmin)
            {
                return true;
            }

            var callerId = GetAuthenticatedCustomerId();
            return callerId.HasValue && callerId.Value == targetCustomerId;
        }

        protected bool TryResolveBookingCustomerId(
            int? requestedCustomerId,
            out int targetCustomerId,
            out ActionResult? errorResult)
        {
            var callerId = GetAuthenticatedCustomerId();

            if (IsAdmin && requestedCustomerId.HasValue && requestedCustomerId.Value > 0)
            {
                targetCustomerId = requestedCustomerId.Value;
                errorResult = null;
                return true;
            }

            if (callerId.HasValue)
            {
                if (requestedCustomerId.HasValue && requestedCustomerId.Value != callerId.Value)
                {
                    targetCustomerId = 0;
                    errorResult = Forbid();
                    return false;
                }

                targetCustomerId = callerId.Value;
                errorResult = null;
                return true;
            }

            targetCustomerId = 0;
            errorResult = CreateErrorResult(
                StatusCodes.Status401Unauthorized,
                "Authenticated customer identity is required.");
            return false;
        }

        protected ActionResult<T> ToActionResult<T>(ServiceResult<T> result)
        {
            if (!result.Succeeded)
            {
                return CreateErrorResult(result.StatusCode, result.ErrorMessage);
            }

            return result.StatusCode == StatusCodes.Status201Created
                ? StatusCode(StatusCodes.Status201Created, result.Data)
                : Ok(result.Data);
        }

        protected ActionResult<T> ToCreatedActionResult<T>(
            ServiceResult<T> result,
            string actionName,
            string? controllerName,
            Func<T, object> routeValuesFactory)
        {
            if (!result.Succeeded)
            {
                return CreateErrorResult(result.StatusCode, result.ErrorMessage);
            }

            return CreatedAtAction(actionName, controllerName, routeValuesFactory(result.Data!), result.Data);
        }

        protected IActionResult ToActionResult(ServiceResult result)
        {
            if (!result.Succeeded)
            {
                return CreateErrorResult(result.StatusCode, result.ErrorMessage);
            }

            return NoContent();
        }

        protected ActionResult CreateErrorResult(int statusCode, string? detail)
        {
            if (statusCode == StatusCodes.Status403Forbidden)
            {
                return Forbid();
            }

            var problem = CreateProblemDetails(statusCode, detail);

            return statusCode switch
            {
                StatusCodes.Status400BadRequest => BadRequest(problem),
                StatusCodes.Status401Unauthorized => Unauthorized(problem),
                StatusCodes.Status404NotFound => NotFound(problem),
                StatusCodes.Status409Conflict => Conflict(problem),
                _ => StatusCode(statusCode, problem)
            };
        }

        protected ProblemDetails CreateProblemDetails(int statusCode, string? detail)
        {
            var (title, type) = statusCode switch
            {
                StatusCodes.Status400BadRequest => ("Bad Request", "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
                StatusCodes.Status401Unauthorized => ("Unauthorized", "https://tools.ietf.org/html/rfc9110#section-15.5.2"),
                StatusCodes.Status403Forbidden => ("Forbidden", "https://tools.ietf.org/html/rfc9110#section-15.5.4"),
                StatusCodes.Status404NotFound => ("Not Found", "https://tools.ietf.org/html/rfc9110#section-15.5.5"),
                StatusCodes.Status409Conflict => ("Conflict", "https://tools.ietf.org/html/rfc9110#section-15.5.10"),
                StatusCodes.Status503ServiceUnavailable => ("Service Unavailable", "https://tools.ietf.org/html/rfc9110#section-15.6.4"),
                _ => ("An error occurred.", "https://tools.ietf.org/html/rfc9110#section-15.6.1")
            };

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = type,
                Detail = detail,
                Instance = HttpContext?.Request?.Path.Value
            };

            if (HttpContext != null)
            {
                problem.Extensions["traceId"] = HttpContext.TraceIdentifier;
            }

            return problem;
        }
    }
}
