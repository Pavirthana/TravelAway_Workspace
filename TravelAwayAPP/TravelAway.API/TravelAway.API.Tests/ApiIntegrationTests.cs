using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TravelAway.API.Data;
using TravelAway.API.DTOs;
using TravelAway.API.Services;
using Xunit;

namespace TravelAway.API.Tests
{
    /// <summary>
    /// End-to-end HTTP integration tests hosting the full ASP.NET Core pipeline via WebApplicationFactory&lt;Program&gt;,
    /// exercising real routing, JWT authentication, RBAC authorization, health checks, and RFC 7807 ProblemDetails.
    /// </summary>
    public class ApiIntegrationTests : IClassFixture<ApiIntegrationTests.TravelAwayApiFactory>
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly TravelAwayApiFactory _factory;
        private readonly HttpClient _client;

        public ApiIntegrationTests(TravelAwayApiFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
        }

        // =====================================================================
        // HEALTH CHECK PROBES
        // =====================================================================

        [Fact]
        public async Task HealthEndpoint_Returns200HealthyWithDatabaseCheck()
        {
            var response = await _client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = doc.RootElement;
            Assert.Equal("Healthy", root.GetProperty("status").GetString());
            Assert.Equal("Healthy", root.GetProperty("checks").GetProperty("database").GetProperty("status").GetString());
        }

        [Fact]
        public async Task HealthLiveEndpoint_Returns200Healthy()
        {
            var response = await _client.GetAsync("/health/live");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal("Healthy", doc.RootElement.GetProperty("status").GetString());
        }

        // =====================================================================
        // 401 UNAUTHORIZED ON PROTECTED ROUTES
        // =====================================================================

        [Theory]
        [InlineData("/api/bookings/me")]
        [InlineData("/api/wishlist/me")]
        [InlineData("/api/Customer/1")]
        [InlineData("/api/Admin/hotels")]
        [InlineData("/api/Admin/customers")]
        [InlineData("/api/Admin/bookings")]
        [InlineData("/api/Admin/contacts")]
        public async Task ProtectedRoutes_WithoutBearerToken_Return401WithProblemDetails(string route)
        {
            var response = await _client.GetAsync(route);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            await AssertProblemDetailsAsync(response, HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ProtectedRoute_WithInvalidBearerToken_Returns401WithProblemDetails()
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/api/bookings/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "not.a.valid.jwt.token");

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            await AssertProblemDetailsAsync(response, HttpStatusCode.Unauthorized);
        }

        // =====================================================================
        // 403 FORBIDDEN ON ADMIN ROUTES FOR AUTHENTICATED CUSTOMERS
        // =====================================================================

        [Theory]
        [InlineData("/api/Admin/hotels")]
        [InlineData("/api/Admin/vehicles")]
        [InlineData("/api/Admin/packages")]
        [InlineData("/api/Admin/customers")]
        [InlineData("/api/Admin/bookings")]
        [InlineData("/api/Admin/contacts")]
        public async Task AdminRoutes_WithCustomerJwt_Return403ForbiddenWithProblemDetails(string adminRoute)
        {
            var customerAuth = await RegisterCustomerAsync($"cust-{Guid.NewGuid():N}@example.com");

            using var request = new HttpRequestMessage(HttpMethod.Get, adminRoute);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", customerAuth.Token);

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            await AssertProblemDetailsAsync(response, HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task AdminRoutes_WithAdminJwt_Return200Ok()
        {
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/admin/login", new LoginDto
            {
                Email = TravelAwayApiFactory.AdminEmail,
                Password = TravelAwayApiFactory.AdminPassword
            });

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
            var adminAuth = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>(JsonOptions);
            Assert.NotNull(adminAuth);
            Assert.Equal("Admin", adminAuth!.Role);
            Assert.False(string.IsNullOrWhiteSpace(adminAuth.Token));

            using var hotelsRequest = new HttpRequestMessage(HttpMethod.Get, "/api/Admin/hotels");
            hotelsRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.Token);
            var hotelsResponse = await _client.SendAsync(hotelsRequest);

            Assert.Equal(HttpStatusCode.OK, hotelsResponse.StatusCode);

            using var customersRequest = new HttpRequestMessage(HttpMethod.Get, "/api/Admin/customers");
            customersRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.Token);
            var customersResponse = await _client.SendAsync(customersRequest);

            Assert.Equal(HttpStatusCode.OK, customersResponse.StatusCode);
        }

        // =====================================================================
        // RFC 7807 PROBLEMDETAILS ERROR FORMAT (400, 404, 409, VALIDATION)
        // =====================================================================

        [Fact]
        public async Task InvalidId_Returns400WithProblemDetails()
        {
            var response = await _client.GetAsync("/api/packages/0");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var root = await AssertProblemDetailsAsync(response, HttpStatusCode.BadRequest);
            Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("detail").GetString()));
        }

        [Fact]
        public async Task MissingResource_Returns404WithProblemDetails()
        {
            var response = await _client.GetAsync("/api/packages/999999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            var root = await AssertProblemDetailsAsync(response, HttpStatusCode.NotFound);
            Assert.Contains("999999", root.GetProperty("detail").GetString() ?? string.Empty);
        }

        [Fact]
        public async Task ModelValidationError_Returns400WithValidationProblemDetails()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterDto
            {
                FirstName = "",
                LastName = "",
                Email = "not-an-email",
                Password = "123"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var root = await AssertProblemDetailsAsync(response, HttpStatusCode.BadRequest);
            Assert.True(root.TryGetProperty("errors", out var errorsElement));
            Assert.Equal(JsonValueKind.Object, errorsElement.ValueKind);
        }

        [Fact]
        public async Task DuplicateRegistration_Returns409ConflictWithProblemDetails()
        {
            var email = $"dup-{Guid.NewGuid():N}@example.com";
            await RegisterCustomerAsync(email);

            var duplicateResponse = await _client.PostAsJsonAsync("/api/auth/register", new RegisterDto
            {
                FirstName = "Duplicate",
                LastName = "User",
                Email = email,
                Password = "StrongPassword#123"
            });

            Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
            var root = await AssertProblemDetailsAsync(duplicateResponse, HttpStatusCode.Conflict);
            Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("detail").GetString()));
        }

        // =====================================================================
        // CROSS-CUSTOMER ISOLATION & BACKWARD-COMPATIBLE AUTH ROUTE ALIASES
        // =====================================================================

        [Fact]
        public async Task CustomerAuthAliasesAndCrossCustomerIsolation_WorkEndToEnd()
        {
            var emailA = $"alice-{Guid.NewGuid():N}@example.com";
            var emailB = $"bob-{Guid.NewGuid():N}@example.com";

            // Register via legacy alias (/api/Customer/register) and canonical (/api/auth/register)
            var registerAResponse = await _client.PostAsJsonAsync("/api/Customer/register", new RegisterDto
            {
                FirstName = "Alice",
                LastName = "Traveler",
                Email = emailA,
                Password = "AlicePassword#123"
            });
            Assert.Equal(HttpStatusCode.Created, registerAResponse.StatusCode);
            var authA = await registerAResponse.Content.ReadFromJsonAsync<AuthResponseDto>(JsonOptions);
            Assert.NotNull(authA?.CustomerId);

            var authB = await RegisterCustomerAsync(emailB);
            Assert.NotNull(authB.CustomerId);

            // Customer A can read own profile
            using var ownReq = new HttpRequestMessage(HttpMethod.Get, $"/api/Customer/{authA!.CustomerId}");
            ownReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authA.Token);
            var ownResp = await _client.SendAsync(ownReq);
            Assert.Equal(HttpStatusCode.OK, ownResp.StatusCode);

            // Customer A cannot read Customer B's profile (403 Forbidden)
            using var otherReq = new HttpRequestMessage(HttpMethod.Get, $"/api/Customer/{authB.CustomerId}");
            otherReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authA.Token);
            var otherResp = await _client.SendAsync(otherReq);
            Assert.Equal(HttpStatusCode.Forbidden, otherResp.StatusCode);

            // Legacy login alias (/api/Customer/login) & canonical (/api/auth/login) both succeed
            var legacyLogin = await _client.PostAsJsonAsync("/api/Customer/login", new LoginDto
            {
                Email = emailA,
                Password = "AlicePassword#123"
            });
            Assert.Equal(HttpStatusCode.OK, legacyLogin.StatusCode);

            var canonicalLogin = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = emailA,
                Password = "AlicePassword#123"
            });
            Assert.Equal(HttpStatusCode.OK, canonicalLogin.StatusCode);

            // Legacy admin login alias (/api/Admin/login) still succeeds
            var legacyAdminLogin = await _client.PostAsJsonAsync("/api/Admin/login", new LoginDto
            {
                Email = TravelAwayApiFactory.AdminEmail,
                Password = TravelAwayApiFactory.AdminPassword
            });
            Assert.Equal(HttpStatusCode.OK, legacyAdminLogin.StatusCode);
        }

        // =====================================================================
        // HELPERS & CUSTOM WEBAPPLICATIONFACTORY
        // =====================================================================

        private async Task<AuthResponseDto> RegisterCustomerAsync(string email)
        {
            var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterDto
            {
                FirstName = "Test",
                LastName = "Customer",
                Email = email,
                Password = "StrongPassword#123"
            });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>(JsonOptions);
            Assert.NotNull(auth);
            Assert.False(string.IsNullOrWhiteSpace(auth!.Token));
            return auth;
        }

        private static async Task<JsonElement> AssertProblemDetailsAsync(
            HttpResponseMessage response,
            HttpStatusCode expectedStatus)
        {
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

            var payload = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrWhiteSpace(payload));

            using var doc = JsonDocument.Parse(payload);
            var root = doc.RootElement.Clone();

            Assert.Equal((int)expectedStatus, root.GetProperty("status").GetInt32());
            Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("title").GetString()));
            Assert.True(root.TryGetProperty("traceId", out var traceIdProp));
            Assert.False(string.IsNullOrWhiteSpace(traceIdProp.GetString()));

            return root;
        }

        public sealed class TravelAwayApiFactory : WebApplicationFactory<Program>
        {
            public const string AdminEmail = "admin@travelaway.local";
            public const string AdminPassword = "AdminIntegrationPass#2026!";

            private readonly string _databaseName = $"TravelAwayIntegration_{Guid.NewGuid():N}";
            private readonly string _adminPasswordHash = new BcryptPasswordService().HashPassword(AdminPassword);

            protected override void ConfigureWebHost(IWebHostBuilder builder)
            {
                builder.UseEnvironment("Testing");

                builder.UseSetting("Jwt:Issuer", "TravelAway.API");
                builder.UseSetting("Jwt:Audience", "TravelAway.Frontend");
                builder.UseSetting("Jwt:SigningKey", "TravelAway-IntegrationTest-SuperSecret-SigningKey-32Bytes+!");
                builder.UseSetting("Jwt:AccessTokenExpirationMinutes", "45");
                builder.UseSetting("AdminAuth:Email", AdminEmail);
                builder.UseSetting("AdminAuth:PasswordHash", _adminPasswordHash);
                builder.UseSetting("Database:AutoMigrate", "false");
                builder.UseSetting("RateLimiting:AuthPermitLimit", "200");
                builder.UseSetting("RateLimiting:AuthWindowSeconds", "60");

                builder.ConfigureServices(services =>
                {
                    var dbContextDescriptors = services
                        .Where(d =>
                            d.ServiceType == typeof(DbContextOptions<TravelAwayDbContext>) ||
                            d.ServiceType == typeof(TravelAwayDbContext))
                        .ToList();

                    foreach (var descriptor in dbContextDescriptors)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddDbContext<TravelAwayDbContext>(options =>
                        options.UseInMemoryDatabase(_databaseName));
                });
            }
        }
    }
}
