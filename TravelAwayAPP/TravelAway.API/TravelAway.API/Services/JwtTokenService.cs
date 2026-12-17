using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace TravelAway.API.Services
{
    public sealed class JwtTokenService : IJwtTokenService
    {
        private const int MinExpirationMinutes = 15;
        private const int MaxExpirationMinutes = 60;

        private readonly JwtOptions _options;

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public JwtTokenResult GenerateToken(string subjectId, string email, string fullName, string role)
        {
            if (string.IsNullOrWhiteSpace(_options.SigningKey) || Encoding.UTF8.GetByteCount(_options.SigningKey) < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:SigningKey must be configured via User Secrets or environment variables and be at least 32 bytes long.");
            }

            var lifetimeMinutes = Math.Clamp(
                _options.AccessTokenExpirationMinutes > 0 ? _options.AccessTokenExpirationMinutes : 45,
                MinExpirationMinutes,
                MaxExpirationMinutes);

            var nowUtc = DateTime.UtcNow;
            var expiresUtc = nowUtc.AddMinutes(lifetimeMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, subjectId),
                new(JwtRegisteredClaimNames.Email, email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new(ClaimTypes.NameIdentifier, subjectId),
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Name, string.IsNullOrWhiteSpace(fullName) ? email : fullName),
                new(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                notBefore: nowUtc,
                expires: expiresUtc,
                signingCredentials: credentials);

            var serialized = new JwtSecurityTokenHandler().WriteToken(token);
            return new JwtTokenResult(serialized, expiresUtc);
        }
    }
}
