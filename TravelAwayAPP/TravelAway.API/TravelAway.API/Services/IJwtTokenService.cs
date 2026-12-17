using System;

namespace TravelAway.API.Services
{
    public sealed record JwtTokenResult(string Token, DateTime ExpiresAtUtc);

    public interface IJwtTokenService
    {
        JwtTokenResult GenerateToken(string subjectId, string email, string fullName, string role);
    }
}
