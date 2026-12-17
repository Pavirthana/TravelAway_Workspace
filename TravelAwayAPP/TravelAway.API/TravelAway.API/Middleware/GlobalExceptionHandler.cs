using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TravelAway.API.Middleware
{
    /// <summary>
    /// Global RFC 7807 ProblemDetails exception handler that logs structured error diagnostics
    /// and never leaks internal exception details or stack traces outside Development.
    /// </summary>
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var traceId = httpContext.TraceIdentifier;

            var (statusCode, title, type) = exception switch
            {
                ArgumentException => (
                    StatusCodes.Status400BadRequest,
                    "Invalid request parameter.",
                    "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
                UnauthorizedAccessException => (
                    StatusCodes.Status403Forbidden,
                    "Access denied.",
                    "https://tools.ietf.org/html/rfc9110#section-15.5.4"),
                OperationCanceledException => (
                    StatusCodes.Status499ClientClosedRequest,
                    "Request cancelled by client.",
                    "https://httpstatuses.io/499"),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "An unexpected server error occurred.",
                    "https://tools.ietf.org/html/rfc9110#section-15.6.1")
            };

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    exception,
                    "Unhandled exception for {Method} {Path} (Status: {StatusCode}, TraceId: {TraceId})",
                    httpContext.Request.Method,
                    httpContext.Request.Path.Value,
                    statusCode,
                    traceId);
            }
            else
            {
                _logger.LogWarning(
                    exception,
                    "Handled exception for {Method} {Path} (Status: {StatusCode}, TraceId: {TraceId})",
                    httpContext.Request.Method,
                    httpContext.Request.Path.Value,
                    statusCode,
                    traceId);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = type,
                Instance = httpContext.Request.Path.Value,
                Detail = _environment.IsDevelopment()
                    ? exception.Message
                    : "Please contact support with the provided traceId if the issue persists."
            };
            problemDetails.Extensions["traceId"] = traceId;

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);

            return true;
        }
    }
}
