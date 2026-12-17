using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
    public class AuthAndSecurityTests
    {
        private const string TestSigningKey = "TravelAway-UnitTest-SuperSecret-SigningKey-32Bytes+!";
        private const string TestIssuer = "TravelAway.API.Tests";
        private const string TestAudience = "TravelAway.Web.Tests";

        private readonly BcryptPasswordService _passwordService = new();
        private readonly JwtOptions _jwtOptions = new()
        {
            Issuer = TestIssuer,
            Audience = TestAudience,
            SigningKey = TestSigningKey,
            AccessTokenExpirationMinutes = 45
        };

        private JwtTokenService CreateJwtTokenService(JwtOptions? options = null) =>
            new(Options.Create(options ?? _jwtOptions));

        private TokenValidationParameters CreateValidationParameters(
            string? signingKey = null,
            string? issuer = null,
            string? audience = null) => new()
            {
                ValidateIssuer = true,
                ValidIssuer = issuer ?? TestIssuer,
                ValidateAudience = true,
                ValidAudience = audience ?? TestAudience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey ?? TestSigningKey)),
                ClockSkew = TimeSpan.Zero,
                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.NameIdentifier
            };

        // =====================================================================
        // BCRYPT PASSWORD HASHING & VERIFICATION
        // =====================================================================

        [Fact]
        public void BcryptPasswordService_HashPassword_ProducesUniqueSaltedBcryptHashes()
        {
            var hash1 = _passwordService.HashPassword("S3cur3P@ssword!");
            var hash2 = _passwordService.HashPassword("S3cur3P@ssword!");

            Assert.NotEqual("S3cur3P@ssword!", hash1);
            Assert.NotEqual(hash1, hash2); // Unique random salt per hash
            Assert.True(hash1.StartsWith("$2a$") || hash1.StartsWith("$2b$") || hash1.StartsWith("$2y$"));
            Assert.True(_passwordService.VerifyPassword("S3cur3P@ssword!", hash1));
            Assert.True(_passwordService.VerifyPassword("S3cur3P@ssword!", hash2));
            Assert.False(_passwordService.VerifyPassword("WrongPassword!", hash1));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void BcryptPasswordService_HashPassword_ThrowsForEmptyOrWhitespace(string invalidPassword)
        {
            Assert.Throws<ArgumentException>(() => _passwordService.HashPassword(invalidPassword));
        }

        [Theory]
        [InlineData("PlainText123", "PlainText123")]
        [InlineData("PlainText123", "not-a-valid-bcrypt-hash")]
        [InlineData("PlainText123", "$2a$11$malformedhash")]
        [InlineData("", "$2a$11$abcdefghijklmnopqrstuuABCDEFGHIJKLMNOPQRSTUVWXYZ01234")]
        [InlineData("PlainText123", "")]
        public void BcryptPasswordService_VerifyPassword_RejectsPlaintextMalformedAndEmptyInputs(
            string inputPassword,
            string storedHash)
        {
            Assert.False(_passwordService.VerifyPassword(inputPassword, storedHash));
        }

        // =====================================================================
        // JWT TOKEN GENERATION & VALIDATION
        // =====================================================================

        [Theory]
        [InlineData("42", "alice@example.com", "Alice Traveler", "Customer")]
        [InlineData("admin", "admin@travelaway.local", "Administrator", "Admin")]
        public void JwtTokenService_GenerateToken_IssuesValidSignedJwtWithExpectedClaims(
            string subjectId,
            string email,
            string fullName,
            string role)
        {
            var service = CreateJwtTokenService();
            var result = service.GenerateToken(subjectId, email, fullName, role);

            Assert.False(string.IsNullOrWhiteSpace(result.Token));
            Assert.InRange(result.ExpiresAtUtc, DateTime.UtcNow.AddMinutes(44), DateTime.UtcNow.AddMinutes(46));

            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(result.Token, CreateValidationParameters(), out var validatedToken);

            var jwt = Assert.IsType<JwtSecurityToken>(validatedToken);
            Assert.Equal(SecurityAlgorithms.HmacSha256, jwt.Header.Alg);
            Assert.Equal(TestIssuer, jwt.Issuer);
            Assert.Contains(TestAudience, jwt.Audiences);
            Assert.Equal(subjectId, principal.FindFirstValue(ClaimTypes.NameIdentifier));
            Assert.Equal(email, principal.FindFirstValue(ClaimTypes.Email));
            Assert.Equal(fullName, principal.FindFirstValue(ClaimTypes.Name));
            Assert.Equal(role, principal.FindFirstValue(ClaimTypes.Role));
            Assert.True(principal.IsInRole(role));
        }

        [Theory]
        [InlineData(5, 15)]   // Clamped to minimum 15 min
        [InlineData(30, 30)]  // Within bounds
        [InlineData(120, 60)] // Clamped to maximum 60 min
        [InlineData(0, 45)]   // Default fallback 45 min
        public void JwtTokenService_GenerateToken_ClampsTokenLifetimeBetween15And60Minutes(
            int configuredMinutes,
            int expectedMinutes)
        {
            var service = CreateJwtTokenService(new JwtOptions
            {
                Issuer = TestIssuer,
                Audience = TestAudience,
                SigningKey = TestSigningKey,
                AccessTokenExpirationMinutes = configuredMinutes
            });

            var before = DateTime.UtcNow;
            var result = service.GenerateToken("7", "user@example.com", "User", "Customer");

            var actualMinutes = (result.ExpiresAtUtc - before).TotalMinutes;
            Assert.InRange(actualMinutes, expectedMinutes - 1, expectedMinutes + 1);
        }

        [Theory]
        [InlineData("")]
        [InlineData("too-short-key")]
        public void JwtTokenService_GenerateToken_ThrowsWhenSigningKeyIsMissingOrTooShort(string badKey)
        {
            var service = CreateJwtTokenService(new JwtOptions
            {
                Issuer = TestIssuer,
                Audience = TestAudience,
                SigningKey = badKey
            });

            Assert.Throws<InvalidOperationException>(() =>
                service.GenerateToken("1", "user@example.com", "User", "Customer"));
        }

        [Fact]
        public void JwtTokenValidation_RejectsWrongSigningKeyIssuerOrAudience()
        {
            var service = CreateJwtTokenService();
            var token = service.GenerateToken("1", "alice@example.com", "Alice", "Customer").Token;
            var handler = new JwtSecurityTokenHandler();

            Assert.ThrowsAny<SecurityTokenException>(() =>
                handler.ValidateToken(token, CreateValidationParameters(signingKey: "Different-Key-That-Is-At-Least-32-Bytes-Long!"), out _));

            Assert.ThrowsAny<SecurityTokenException>(() =>
                handler.ValidateToken(token, CreateValidationParameters(issuer: "UntrustedIssuer"), out _));

            Assert.ThrowsAny<SecurityTokenException>(() =>
                handler.ValidateToken(token, CreateValidationParameters(audience: "UntrustedAudience"), out _));
        }

        // =====================================================================
        // CUSTOMER LOGIN / REGISTER & SENSITIVE FIELD NON-EXPOSURE
        // =====================================================================

        [Fact]
        public async Task CustomerLogin_ValidCredentials_ReturnsJwtAndNeverExposesPasswordOrHash()
        {
            var customers = new FakeCustomerRepository();
            var storedHash = _passwordService.HashPassword("ValidPass123!");
            customers.Seed(new Customer
            {
                CustomerId = 1,
                FirstName = "Alice",
                LastName = "Traveler",
                EmailId = "alice@example.com",
                Password = storedHash,
                Role = "Customer",
                IsActive = true
            });

            var controller = CreateCustomerController(customers);
            var actionResult = await controller.Login(
                new LoginDto { Email = "ALICE@EXAMPLE.COM", Password = "ValidPass123!" },
                CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var auth = Assert.IsType<AuthResponseDto>(ok.Value);
            Assert.True(auth.Authenticated);
            Assert.Equal(1, auth.CustomerId);
            Assert.Equal("Customer", auth.Role);
            Assert.Equal("Bearer", auth.TokenType);
            Assert.NotNull(auth.Profile);
            Assert.Equal("alice@example.com", auth.Profile!.Email);

            // Validate the returned JWT token
            var principal = new JwtSecurityTokenHandler().ValidateToken(
                auth.Token,
                CreateValidationParameters(),
                out _);
            Assert.Equal("1", principal.FindFirstValue(ClaimTypes.NameIdentifier));
            Assert.True(principal.IsInRole("Customer"));

            // Ensure serialized JSON never contains password fields or hash values
            var json = JsonSerializer.Serialize(auth);
            Assert.DoesNotContain(storedHash, json, StringComparison.Ordinal);
            Assert.DoesNotContain("ValidPass123!", json, StringComparison.Ordinal);
            Assert.DoesNotContain("\"Password\"", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("PasswordHash", json, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task CustomerLogin_InvalidPasswordUnknownEmailInactiveOrPlaintextHash_ReturnsUnauthorized()
        {
            var customers = new FakeCustomerRepository();
            customers.Seed(
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "Alice",
                    LastName = "Active",
                    EmailId = "alice@example.com",
                    Password = _passwordService.HashPassword("CorrectPass!"),
                    Role = "Customer",
                    IsActive = true
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Deactivated",
                    LastName = "User",
                    EmailId = "inactive@example.com",
                    Password = _passwordService.HashPassword("CorrectPass!"),
                    Role = "Customer",
                    IsActive = false
                },
                new Customer
                {
                    CustomerId = 3,
                    FirstName = "Legacy",
                    LastName = "Plaintext",
                    EmailId = "legacy@example.com",
                    Password = "PlainTextPassword",
                    Role = "Customer",
                    IsActive = true
                });

            var controller = CreateCustomerController(customers);

            var wrongPass = await controller.Login(new LoginDto { Email = "alice@example.com", Password = "Wrong!" }, CancellationToken.None);
            var unknownEmail = await controller.Login(new LoginDto { Email = "nobody@example.com", Password = "CorrectPass!" }, CancellationToken.None);
            var inactiveUser = await controller.Login(new LoginDto { Email = "inactive@example.com", Password = "CorrectPass!" }, CancellationToken.None);
            var plaintextStored = await controller.Login(new LoginDto { Email = "legacy@example.com", Password = "PlainTextPassword" }, CancellationToken.None);

            Assert.IsType<UnauthorizedObjectResult>(wrongPass.Result);
            Assert.IsType<UnauthorizedObjectResult>(unknownEmail.Result);
            Assert.IsType<UnauthorizedObjectResult>(inactiveUser.Result);
            Assert.IsType<UnauthorizedObjectResult>(plaintextStored.Result);
        }

        [Fact]
        public async Task CustomerRegister_HashesPasswordAssignsCustomerRoleAndRejectsDuplicateEmail()
        {
            var customers = new FakeCustomerRepository();
            var controller = CreateCustomerController(customers);

            var registerDto = new RegisterDto
            {
                FirstName = "Priya",
                LastName = "Sharma",
                Email = "priya@example.com",
                Password = "MySecretPassword99!"
            };

            var createResult = await controller.Register(registerDto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(createResult.Result);
            var auth = Assert.IsType<AuthResponseDto>(created.Value);
            Assert.Equal("Customer", auth.Role);
            Assert.False(string.IsNullOrWhiteSpace(auth.Token));

            var stored = Assert.Single(customers.StoredItems);
            Assert.NotEqual("MySecretPassword99!", stored.Password);
            Assert.True(_passwordService.VerifyPassword("MySecretPassword99!", stored.Password));

            var json = JsonSerializer.Serialize(auth);
            Assert.DoesNotContain(stored.Password, json, StringComparison.Ordinal);
            Assert.DoesNotContain("MySecretPassword99!", json, StringComparison.Ordinal);

            // Duplicate registration with different casing returns 409 Conflict
            var duplicateResult = await controller.Register(new RegisterDto
            {
                FirstName = "Priya",
                LastName = "Duplicate",
                Email = "PRIYA@example.com",
                Password = "AnotherPassword99!"
            }, CancellationToken.None);

            Assert.IsType<ConflictObjectResult>(duplicateResult.Result);
        }

        // =====================================================================
        // ADMIN LOGIN CREDENTIAL VALIDATION & RESPONSE SAFETY
        // =====================================================================

        [Fact]
        public void AdminLogin_ValidCredentials_ReturnsAdminJwtWithoutExposingHash()
        {
            var adminHash = _passwordService.HashPassword("AdminStr0ng#Pass");
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AdminAuth:Email"] = "admin@travelaway.local",
                    ["AdminAuth:PasswordHash"] = adminHash
                })
                .Build();

            var controller = CreateAdminController(config);
            var result = controller.Login(new LoginDto
            {
                Email = "ADMIN@travelaway.local",
                Password = "AdminStr0ng#Pass"
            });

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var auth = Assert.IsType<AuthResponseDto>(ok.Value);
            Assert.True(auth.Authenticated);
            Assert.Null(auth.CustomerId);
            Assert.Equal("Admin", auth.Role);

            var principal = new JwtSecurityTokenHandler().ValidateToken(
                auth.Token,
                CreateValidationParameters(),
                out _);
            Assert.True(principal.IsInRole("Admin"));
            Assert.Equal("admin", principal.FindFirstValue(ClaimTypes.NameIdentifier));

            var json = JsonSerializer.Serialize(auth);
            Assert.DoesNotContain(adminHash, json, StringComparison.Ordinal);
            Assert.DoesNotContain("AdminStr0ng#Pass", json, StringComparison.Ordinal);
        }

        [Fact]
        public void AdminLogin_InvalidCredentialsOrPlaintextHash_ReturnsUnauthorized()
        {
            var validHash = _passwordService.HashPassword("AdminStr0ng#Pass");
            var validConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AdminAuth:Email"] = "admin@travelaway.local",
                    ["AdminAuth:PasswordHash"] = validHash
                })
                .Build();

            var controller = CreateAdminController(validConfig);

            var wrongPass = controller.Login(new LoginDto { Email = "admin@travelaway.local", Password = "Wrong" });
            var wrongEmail = controller.Login(new LoginDto { Email = "wrong@travelaway.local", Password = "AdminStr0ng#Pass" });
            Assert.IsType<UnauthorizedObjectResult>(wrongPass.Result);
            Assert.IsType<UnauthorizedObjectResult>(wrongEmail.Result);

            // Plaintext stored in AdminAuth:PasswordHash must also be rejected
            var plaintextConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AdminAuth:Email"] = "admin@travelaway.local",
                    ["AdminAuth:PasswordHash"] = "AdminStr0ng#Pass"
                })
                .Build();
            var plaintextController = CreateAdminController(plaintextConfig);
            var plaintextResult = plaintextController.Login(new LoginDto { Email = "admin@travelaway.local", Password = "AdminStr0ng#Pass" });
            Assert.IsType<UnauthorizedObjectResult>(plaintextResult.Result);
        }

        [Fact]
        public void AdminLogin_MissingConfiguration_Returns503ServiceUnavailable()
        {
            var emptyConfig = new ConfigurationBuilder().Build();
            var controller = CreateAdminController(emptyConfig);

            var result = controller.Login(new LoginDto { Email = "admin@travelaway.local", Password = "anything" });

            var status = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(StatusCodes.Status503ServiceUnavailable, status.StatusCode);
        }

        [Fact]
        public void AuthAndProfileDtos_DoNotDefineSensitivePasswordProperties()
        {
            var authProps = typeof(AuthResponseDto).GetProperties().Select(p => p.Name).ToList();
            var profileProps = typeof(CustomerProfileDto).GetProperties().Select(p => p.Name).ToList();

            Assert.DoesNotContain(authProps, n => n.Contains("Password", StringComparison.OrdinalIgnoreCase));
            Assert.DoesNotContain(profileProps, n => n.Contains("Password", StringComparison.OrdinalIgnoreCase));
        }

        private CustomerController CreateCustomerController(FakeCustomerRepository customers)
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
                _passwordService,
                CreateJwtTokenService(),
                bookingService);
        }

        private AdminController CreateAdminController(IConfiguration configuration)
        {
            return new AdminController(
                new FakeHotelRepository(),
                new FakeVehicleRepository(),
                new FakePackageRepository(),
                new FakeCustomerRepository(),
                new FakeBookingRepository(),
                new FakeContactRepository(),
                _passwordService,
                CreateJwtTokenService(),
                configuration);
        }
    }
}
