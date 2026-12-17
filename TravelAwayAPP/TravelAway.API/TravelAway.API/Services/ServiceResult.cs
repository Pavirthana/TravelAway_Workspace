using Microsoft.AspNetCore.Http;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Represents the outcome of an application service operation without a response payload.
    /// </summary>
    public sealed record ServiceResult(
        int StatusCode,
        string? ErrorMessage = null)
    {
        public bool Succeeded => StatusCode is >= 200 and < 300;

        public static ServiceResult NoContent() => new(StatusCodes.Status204NoContent);

        public static ServiceResult BadRequest(string message) => new(StatusCodes.Status400BadRequest, message);

        public static ServiceResult Unauthorized(string message) => new(StatusCodes.Status401Unauthorized, message);

        public static ServiceResult Forbidden(string? message = null) => new(StatusCodes.Status403Forbidden, message);

        public static ServiceResult NotFound(string message) => new(StatusCodes.Status404NotFound, message);

        public static ServiceResult Conflict(string message) => new(StatusCodes.Status409Conflict, message);

        public static ServiceResult ServiceUnavailable(string message) => new(StatusCodes.Status503ServiceUnavailable, message);
    }

    /// <summary>
    /// Represents the outcome of an application service operation returning a typed payload.
    /// </summary>
    public sealed record ServiceResult<T>(
        int StatusCode,
        T? Data = default,
        string? ErrorMessage = null)
    {
        public bool Succeeded => StatusCode is >= 200 and < 300;

        public static ServiceResult<T> Ok(T data) => new(StatusCodes.Status200OK, data);

        public static ServiceResult<T> Created(T data) => new(StatusCodes.Status201Created, data);

        public static ServiceResult<T> BadRequest(string message) => new(StatusCodes.Status400BadRequest, default, message);

        public static ServiceResult<T> Unauthorized(string message) => new(StatusCodes.Status401Unauthorized, default, message);

        public static ServiceResult<T> Forbidden(string? message = null) => new(StatusCodes.Status403Forbidden, default, message);

        public static ServiceResult<T> NotFound(string message) => new(StatusCodes.Status404NotFound, default, message);

        public static ServiceResult<T> Conflict(string message) => new(StatusCodes.Status409Conflict, default, message);

        public static ServiceResult<T> ServiceUnavailable(string message) => new(StatusCodes.Status503ServiceUnavailable, default, message);
    }
}
