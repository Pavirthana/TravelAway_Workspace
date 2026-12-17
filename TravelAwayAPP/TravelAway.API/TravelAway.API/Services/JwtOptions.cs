namespace TravelAway.API.Services
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "TravelAway.API";
        public string Audience { get; set; } = "TravelAway.Frontend";
        public string SigningKey { get; set; } = string.Empty;
        public int AccessTokenExpirationMinutes { get; set; } = 45;
    }
}
