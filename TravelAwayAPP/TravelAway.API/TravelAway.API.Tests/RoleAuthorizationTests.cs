using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TravelAway.API.Controllers;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Services;
using TravelAway.API.Tests.Fakes;
using Xunit;

namespace TravelAway.API.Tests
{
    public class RoleAuthorizationTests
    {
        private const string TestSigningKey = "TravelAway-RBAC-UnitTest-SigningKey-32Bytes+!";
        private const string TestIssuer = "TravelAway.API";
        private const string TestAudience = "TravelAway.Web";

        private readonly JwtTokenService _jwtTokenService;
        private readonly IAuthorizationService _authorizationService;

        public RoleAuthorizationTests()
        {
            _jwtTokenService = new JwtTokenService(Options.Create(new JwtOptions
            {
                Issuer = TestIssuer,
                Audience = TestAudience,
                SigningKey = TestSigningKey,
                AccessTokenExpirationMinutes = 45
            }));

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddAuthorization();
            _authorizationService = services.BuildServiceProvider().GetRequiredService<IAuthorizationService>();
        }

        private ClaimsPrincipal ValidateTokenToPrincipal(string jwtToken)
        {
            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = TestIssuer,
                ValidateAudience = true,
                ValidAudience = TestAudience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestSigningKey)),
                ClockSkew = TimeSpan.Zero,
                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.NameIdentifier
            };

            return new JwtSecurityTokenHandler().ValidateToken(jwtToken, parameters, out _);
        }

        // =====================================================================
        // ADMIN CONTROLLER VS CUSTOMER CONTROLLER RBAC ATTRIBUTES
        // =====================================================================

        [Fact]
        public void AdminController_RequiresAdminRoleAndOnlyLoginAllowsAnonymous()
        {
            var classAuth = typeof(AdminController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(classAuth);
            Assert.Equal("Admin", classAuth!.Roles);

            var httpActions = typeof(AdminController)
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any())
                .ToList();

            Assert.NotEmpty(httpActions);

            foreach (var action in httpActions)
            {
                var allowAnon = action.GetCustomAttribute<AllowAnonymousAttribute>();
                if (action.Name == nameof(AdminController.Login))
                {
                    Assert.NotNull(allowAnon);
                }
                else
                {
                    Assert.Null(allowAnon);
                }
            }
        }

        [Fact]
        public void CustomerController_PublicCatalogAndAuthEndpointsAreAllowAnonymous_ProfileAndBookingEndpointsRequireAuth()
        {
            var expectedAnonymous = new HashSet<string>
            {
                nameof(CustomerController.SearchPackages),
                nameof(CustomerController.GetFeaturedPackages),
                nameof(CustomerController.GetPackageById),
                nameof(CustomerController.GetAllPackageDetailsByPackageType),
                nameof(CustomerController.GetPackageDetailsByPackageId),
                nameof(CustomerController.SearchHotels),
                nameof(CustomerController.SearchVehicles),
                nameof(CustomerController.Login),
                nameof(CustomerController.Register),
                nameof(CustomerController.AddCustomer),
                nameof(CustomerController.SubmitContact)
            };

            var expectedAuthorized = new HashSet<string>
            {
                nameof(CustomerController.GetCustomerById),
                nameof(CustomerController.UpdateProfile),
                nameof(CustomerController.UpdateCustomer),
                nameof(CustomerController.CreateBooking),
                nameof(CustomerController.GetCustomerBookings),
                nameof(CustomerController.GetBookingByReference),
                nameof(CustomerController.CancelBooking)
            };

            var httpActions = typeof(CustomerController)
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any())
                .ToList();

            // Verify every action on CustomerController has explicit auth metadata (no accidental unprotected gaps)
            foreach (var action in httpActions)
            {
                var hasAllowAnon = action.GetCustomAttribute<AllowAnonymousAttribute>() != null;
                var hasAuthorize = action.GetCustomAttribute<AuthorizeAttribute>() != null;

                if (expectedAnonymous.Contains(action.Name))
                {
                    Assert.True(hasAllowAnon, $"{action.Name} should allow anonymous access.");
                    Assert.False(hasAuthorize, $"{action.Name} should not require authorization.");
                }
                else if (expectedAuthorized.Contains(action.Name))
                {
                    Assert.True(hasAuthorize, $"{action.Name} should require [Authorize].");
                    Assert.False(hasAllowAnon, $"{action.Name} must not have [AllowAnonymous].");
                }
                else
                {
                    Assert.Fail($"Unexpected CustomerController HTTP action '{action.Name}' without explicit RBAC test coverage.");
                }
            }
        }

        [Fact]
        public void CatalogController_IsExplicitlyPublicAllowAnonymous()
        {
            Assert.NotNull(typeof(CatalogController).GetCustomAttribute<AllowAnonymousAttribute>());
        }

        // =====================================================================
        // REAL ASP.NET CORE AUTHORIZATION POLICY EVALUATION WITH SIGNED JWTS
        // =====================================================================

        [Fact]
        public async Task AdminRolePolicy_RejectsCustomerJwtAndAnonymous_AllowsAdminJwt()
        {
            var adminAttr = typeof(AdminController).GetCustomAttribute<AuthorizeAttribute>()!;
            var adminRoles = adminAttr.Roles!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var adminPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireRole(adminRoles)
                .Build();

            var customerJwt = _jwtTokenService.GenerateToken("1", "alice@example.com", "Alice", "Customer").Token;
            var adminJwt = _jwtTokenService.GenerateToken("admin", "admin@travelaway.local", "Administrator", "Admin").Token;

            var customerPrincipal = ValidateTokenToPrincipal(customerJwt);
            var adminPrincipal = ValidateTokenToPrincipal(adminJwt);
            var anonymousPrincipal = new ClaimsPrincipal(new ClaimsIdentity());

            var customerEval = await _authorizationService.AuthorizeAsync(customerPrincipal, adminPolicy);
            var adminEval = await _authorizationService.AuthorizeAsync(adminPrincipal, adminPolicy);
            var anonEval = await _authorizationService.AuthorizeAsync(anonymousPrincipal, adminPolicy);

            Assert.False(customerEval.Succeeded);
            Assert.Contains(customerEval.Failure!.FailedRequirements, r => r is RolesAuthorizationRequirement);

            Assert.True(adminEval.Succeeded);

            Assert.False(anonEval.Succeeded);
        }

        [Fact]
        public async Task CustomerAuthenticatedPolicy_AllowsCustomerAndAdminJwts_RejectsAnonymous()
        {
            var authenticatedPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            var customerJwt = _jwtTokenService.GenerateToken("1", "alice@example.com", "Alice", "Customer").Token;
            var adminJwt = _jwtTokenService.GenerateToken("admin", "admin@travelaway.local", "Administrator", "Admin").Token;

            var customerEval = await _authorizationService.AuthorizeAsync(ValidateTokenToPrincipal(customerJwt), authenticatedPolicy);
            var adminEval = await _authorizationService.AuthorizeAsync(ValidateTokenToPrincipal(adminJwt), authenticatedPolicy);
            var anonEval = await _authorizationService.AuthorizeAsync(new ClaimsPrincipal(new ClaimsIdentity()), authenticatedPolicy);

            Assert.True(customerEval.Succeeded);
            Assert.True(adminEval.Succeeded);
            Assert.False(anonEval.Succeeded);
        }

        // =====================================================================
        // RUNTIME CROSS-USER ISOLATION (CUSTOMER VS ADMIN) ON PROFILE ENDPOINTS
        // =====================================================================

        [Fact]
        public async Task CustomerController_ProfileAccess_CustomerCannotReadOrEditAnotherCustomer()
        {
            var customers = new FakeCustomerRepository();
            var passwordService = new BcryptPasswordService();
            var secretHash = passwordService.HashPassword("BobSecret#1");

            customers.Seed(
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "Alice",
                    LastName = "One",
                    EmailId = "alice@example.com",
                    Password = passwordService.HashPassword("AliceSecret#1"),
                    Role = "Customer",
                    IsActive = true
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Bob",
                    LastName = "Two",
                    EmailId = "bob@example.com",
                    Password = secretHash,
                    Role = "Customer",
                    IsActive = true
                });

            var alicePrincipal = ValidateTokenToPrincipal(
                _jwtTokenService.GenerateToken("1", "alice@example.com", "Alice One", "Customer").Token);
            var adminPrincipal = ValidateTokenToPrincipal(
                _jwtTokenService.GenerateToken("admin", "admin@travelaway.local", "Administrator", "Admin").Token);

            var aliceController = CreateCustomerController(customers, passwordService, alicePrincipal);
            var adminController = CreateCustomerController(customers, passwordService, adminPrincipal);

            // Alice cannot view or update Bob's profile
            Assert.IsType<ForbidResult>((await aliceController.GetCustomerById(2, CancellationToken.None)).Result);
            Assert.IsType<ForbidResult>((await aliceController.UpdateProfile(2, new CustomerUpdateDto
            {
                FirstName = "Hacked",
                LastName = "Name"
            }, CancellationToken.None)).Result);
            Assert.IsType<ForbidResult>((await aliceController.UpdateCustomer(new CustomerController.CustomerUpdateRequest
            {
                CustomerId = 2,
                FirstName = "Hacked",
                LastName = "Name",
                EmailId = "bob@example.com"
            }, CancellationToken.None)).Result);

            // Verify Bob was untouched
            var bob = await customers.GetByIdAsync(2);
            Assert.Equal("Bob", bob!.FirstName);

            // Alice can read & update her own profile without exposing password hash
            var ownProfileResult = await aliceController.GetCustomerById(1, CancellationToken.None);
            var ownOk = Assert.IsType<OkObjectResult>(ownProfileResult.Result);
            var ownDto = Assert.IsType<CustomerProfileDto>(ownOk.Value);
            Assert.Equal("alice@example.com", ownDto.Email);

            // Admin can inspect and update any customer profile safely
            var adminReadBob = await adminController.GetCustomerById(2, CancellationToken.None);
            var adminOk = Assert.IsType<OkObjectResult>(adminReadBob.Result);
            var bobProfile = Assert.IsType<CustomerProfileDto>(adminOk.Value);
            Assert.Equal("bob@example.com", bobProfile.Email);
            Assert.DoesNotContain(secretHash, JsonSerializer.Serialize(bobProfile), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AdminController_GetCustomers_ReturnsSafeProfilesWithoutPasswordHashes()
        {
            var customers = new FakeCustomerRepository();
            var passwordService = new BcryptPasswordService();
            var hash = passwordService.HashPassword("TopSecret123!");
            customers.Seed(new Customer
            {
                CustomerId = 1,
                FirstName = "Alice",
                LastName = "Traveler",
                EmailId = "alice@example.com",
                Password = hash,
                Role = "Customer",
                IsActive = true
            });

            var adminController = new AdminController(
                new FakeHotelRepository(),
                new FakeVehicleRepository(),
                new FakePackageRepository(),
                customers,
                new FakeBookingRepository(),
                new FakeContactRepository(),
                passwordService,
                _jwtTokenService,
                new ConfigurationBuilder().Build());

            var result = await adminController.GetCustomers(null, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var profiles = Assert.IsAssignableFrom<IReadOnlyList<CustomerProfileDto>>(ok.Value);
            var profile = Assert.Single(profiles);
            Assert.Equal("alice@example.com", profile.Email);
            Assert.DoesNotContain(hash, JsonSerializer.Serialize(profiles), StringComparison.Ordinal);
        }

        private CustomerController CreateCustomerController(
            FakeCustomerRepository customers,
            IPasswordService passwordService,
            ClaimsPrincipal user)
        {
            var packages = new FakePackageRepository();
            var hotels = new FakeHotelRepository();
            var vehicles = new FakeVehicleRepository();
            var bookings = new FakeBookingRepository();
            var contacts = new FakeContactRepository();
            var bookingService = new BookingService(customers, packages, hotels, vehicles, bookings);

            return new CustomerController(
                customers,
                packages,
                hotels,
                vehicles,
                bookings,
                contacts,
                passwordService,
                _jwtTokenService,
                bookingService)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = user }
                }
            };
        }
    }
}
