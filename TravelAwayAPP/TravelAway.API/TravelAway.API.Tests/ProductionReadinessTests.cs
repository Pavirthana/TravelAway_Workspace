using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using TravelAway.API.Controllers;
using TravelAway.API.Data;
using TravelAway.API.Middleware;
using TravelAway.API.Services;
using Xunit;

namespace TravelAway.API.Tests
{
    public class ProductionReadinessTests
    {
        [Fact]
        public async Task DevDataSeeder_SeedsCatalogIdempotentlyAndNeverSeedsCustomersOrPasswords()
        {
            var options = new DbContextOptionsBuilder<TravelAwayDbContext>()
                .UseInMemoryDatabase($"SeederTest_{Guid.NewGuid():N}")
                .Options;

            await using var context = new TravelAwayDbContext(options);

            // First seed populates hotels, packages, and vehicles
            await DevDataSeeder.SeedCatalogAsync(context, NullLogger.Instance);

            var hotelsCount = await context.Hotels.CountAsync();
            var packagesCount = await context.Packages.CountAsync();
            var vehiclesCount = await context.Vehicles.CountAsync();
            var customersCount = await context.Customers.CountAsync();

            Assert.True(hotelsCount >= 3);
            Assert.True(packagesCount >= 3);
            Assert.True(vehiclesCount >= 3);
            Assert.Equal(0, customersCount); // Never seeds user credentials or passwords

            // Second seed is a no-op (idempotent)
            await DevDataSeeder.SeedCatalogAsync(context, NullLogger.Instance);

            Assert.Equal(hotelsCount, await context.Hotels.CountAsync());
            Assert.Equal(packagesCount, await context.Packages.CountAsync());
            Assert.Equal(vehiclesCount, await context.Vehicles.CountAsync());
        }

        [Fact]
        public async Task GlobalExceptionHandler_Production_WritesProblemDetailsWithTraceIdAndRedactsMessage()
        {
            var handler = new GlobalExceptionHandler(
                NullLogger<GlobalExceptionHandler>.Instance,
                new FakeHostEnvironment(Environments.Production));

            var context = new DefaultHttpContext();
            context.Request.Method = HttpMethods.Get;
            context.Request.Path = "/api/bookings/me";
            context.TraceIdentifier = "trace-prod-123";
            context.Response.Body = new MemoryStream();

            var handled = await handler.TryHandleAsync(
                context,
                new InvalidOperationException("Internal SQL detail that must never leak"),
                CancellationToken.None);

            Assert.True(handled);
            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
            Assert.StartsWith("application/problem+json", context.Response.ContentType);

            context.Response.Body.Position = 0;
            using var doc = await JsonDocument.ParseAsync(context.Response.Body);
            var root = doc.RootElement;

            Assert.Equal(500, root.GetProperty("status").GetInt32());
            Assert.Equal("trace-prod-123", root.GetProperty("traceId").GetString());
            Assert.DoesNotContain("Internal SQL detail", root.GetProperty("detail").GetString() ?? string.Empty);
        }

        [Fact]
        public async Task GlobalExceptionHandler_Development_IncludesExceptionDetailForDiagnostics()
        {
            var handler = new GlobalExceptionHandler(
                NullLogger<GlobalExceptionHandler>.Instance,
                new FakeHostEnvironment(Environments.Development));

            var context = new DefaultHttpContext();
            context.Request.Method = HttpMethods.Post;
            context.Request.Path = "/api/bookings";
            context.TraceIdentifier = "trace-dev-456";
            context.Response.Body = new MemoryStream();

            var handled = await handler.TryHandleAsync(
                context,
                new ArgumentException("Invalid date format passed."),
                CancellationToken.None);

            Assert.True(handled);
            Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);

            context.Response.Body.Position = 0;
            using var doc = await JsonDocument.ParseAsync(context.Response.Body);
            Assert.Equal("Invalid date format passed.", doc.RootElement.GetProperty("detail").GetString());
        }

        [Fact]
        public async Task DatabaseHealthCheck_ReturnsHealthyWhenDatabaseIsReachable()
        {
            var options = new DbContextOptionsBuilder<TravelAwayDbContext>()
                .UseInMemoryDatabase($"HealthTest_{Guid.NewGuid():N}")
                .Options;

            await using var context = new TravelAwayDbContext(options);
            var healthCheck = new DatabaseHealthCheck(context);

            var result = await healthCheck.CheckHealthAsync(new HealthCheckContext());

            Assert.Equal(HealthStatus.Healthy, result.Status);
        }

        [Theory]
        [InlineData(typeof(CustomerController), nameof(CustomerController.Login))]
        [InlineData(typeof(CustomerController), nameof(CustomerController.Register))]
        [InlineData(typeof(CustomerController), nameof(CustomerController.AddCustomer))]
        [InlineData(typeof(AdminController), nameof(AdminController.Login))]
        public void AuthEndpoints_HaveAuthRateLimitingAttributeApplied(Type controllerType, string actionName)
        {
            var method = controllerType.GetMethod(actionName);
            Assert.NotNull(method);

            var rateLimitAttr = method!.GetCustomAttribute<EnableRateLimitingAttribute>();
            Assert.NotNull(rateLimitAttr);
            Assert.Equal(RateLimitPolicies.Auth, rateLimitAttr!.PolicyName);
        }

        private sealed class FakeHostEnvironment : IHostEnvironment
        {
            public FakeHostEnvironment(string environmentName)
            {
                EnvironmentName = environmentName;
            }

            public string EnvironmentName { get; set; }
            public string ApplicationName { get; set; } = "TravelAway.API";
            public string ContentRootPath { get; set; } = string.Empty;
            public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        }
    }
}
