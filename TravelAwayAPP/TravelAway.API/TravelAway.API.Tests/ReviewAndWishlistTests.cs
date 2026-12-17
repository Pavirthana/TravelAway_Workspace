using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TravelAway.API.Controllers;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Services;
using TravelAway.API.Tests.Fakes;
using Xunit;

namespace TravelAway.API.Tests
{
    public class ReviewAndWishlistTests
    {
        private readonly FakeCustomerRepository _customers = new();
        private readonly FakePackageRepository _packages = new();
        private readonly FakeHotelRepository _hotels = new();
        private readonly FakeVehicleRepository _vehicles = new();
        private readonly FakeReviewRepository _reviews = new();
        private readonly FakeWishlistRepository _wishlist = new();

        private readonly ReviewService _reviewService;
        private readonly WishlistService _wishlistService;

        public ReviewAndWishlistTests()
        {
            _customers.Seed(
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "Alice",
                    LastName = "Explorer",
                    EmailId = "alice@example.com",
                    Password = "hash",
                    Role = "Customer",
                    IsActive = true
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Bob",
                    LastName = "Nomad",
                    EmailId = "bob@example.com",
                    Password = "hash",
                    Role = "Customer",
                    IsActive = true
                });

            _packages.Seed(new Package
            {
                PackageId = 10,
                PackageName = "Goa Sunset Escape",
                Destination = "Goa",
                City = "Panaji",
                PackageType = "Domestic",
                Descriptions = "Beaches and sunsets",
                PlacesToVisit = "Baga, Calangute",
                NumberOfDays = 4,
                NumberOfNights = 3,
                Price = 15000m,
                Rating = 4.5m,
                IsActive = true,
                IsAvailable = true
            });

            _hotels.Seed(new Hotel
            {
                HotelId = 20,
                HotelName = "Ocean View Resort",
                City = "Goa",
                Country = "India",
                Price = 5500m,
                Rating = 3,
                IsAvailable = true
            });

            _vehicles.Seed(new Vehicle
            {
                VehicleId = 30,
                VehicleName = "Toyota Innova Crysta",
                VehicleType = "SUV",
                City = "Goa",
                RatePerHour = 400m,
                RatePerKm = 18m,
                PricePerDay = 3500m,
                Rating = 4.0m,
                IsAvailable = true
            });

            _reviewService = new ReviewService(_reviews, _customers, _packages, _hotels, _vehicles);
            _wishlistService = new WishlistService(_wishlist, _customers, _packages, _hotels, _vehicles);
        }

        // =====================================================================
        // REVIEWS: SUBMISSION, AVERAGE RECOMPUTATION & VALIDATION
        // =====================================================================

        [Fact]
        public async Task CreateReview_ForPackage_PersistsAndUpdatesPackageAverageRatingServerSide()
        {
            var first = await _reviewService.CreateReviewAsync(1, new CreateReviewDto
            {
                ItemType = "Package",
                ItemId = 10,
                Rating = 5,
                Comment = "Unforgettable beach itinerary and smooth transfers!"
            });

            var second = await _reviewService.CreateReviewAsync(2, new CreateReviewDto
            {
                ItemType = "package", // case-insensitive normalization
                ItemId = 10,
                Rating = 4,
                Comment = "Great value for money, loved the sunset cruise."
            });

            Assert.True(first.Succeeded);
            Assert.Equal(StatusCodes.Status201Created, first.StatusCode);
            Assert.Equal("Alice Explorer", first.Data!.CustomerName);

            Assert.True(second.Succeeded);
            Assert.Equal("Package", second.Data!.ItemType);

            var updatedPackage = await _packages.GetByIdAsync(10);
            Assert.Equal(4.5m, updatedPackage!.Rating);

            var summary = await _reviewService.GetItemReviewsAsync("Package", 10);
            Assert.True(summary.Succeeded);
            Assert.Equal(2, summary.Data!.ReviewCount);
            Assert.Equal(4.5m, summary.Data.AverageRating);
            Assert.Equal(2, summary.Data.Reviews.Count);
        }

        [Fact]
        public async Task CreateReview_ForHotelAndVehicle_RecomputesRatingsProperly()
        {
            // Hotel rating is stored as rounded int (1..5): avg(5, 4) = 4.5 -> rounds away from zero to 5
            await _reviewService.CreateReviewAsync(1, new CreateReviewDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                Rating = 5,
                Comment = "Spotless rooms and friendly staff."
            });
            await _reviewService.CreateReviewAsync(2, new CreateReviewDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                Rating = 4,
                Comment = "Wonderful pool and breakfast spread."
            });

            var hotel = await _hotels.GetByIdAsync(20);
            Assert.Equal(5, hotel!.Rating);

            // Vehicle rating is decimal(3,2): avg(5, 3, 4) = 4.00 -> add 5 => avg(5,3,4,5) = 4.25
            await _reviewService.CreateReviewAsync(1, new CreateReviewDto { ItemType = "Vehicle", ItemId = 30, Rating = 5, Comment = "Super clean SUV." });
            await _reviewService.CreateReviewAsync(2, new CreateReviewDto { ItemType = "Vehicle", ItemId = 30, Rating = 3, Comment = "Good ride overall." });
            await _reviewService.CreateReviewAsync(1, new CreateReviewDto { ItemType = "Vehicle", ItemId = 30, Rating = 4, Comment = "Punctual pickup." });
            await _reviewService.CreateReviewAsync(2, new CreateReviewDto { ItemType = "Vehicle", ItemId = 30, Rating = 5, Comment = "Comfortable highway cruiser." });

            var vehicle = await _vehicles.GetByIdAsync(30);
            Assert.Equal(4.25m, vehicle!.Rating);
        }

        [Theory]
        [InlineData("Flight", 10, 5, "Nice trip", StatusCodes.Status400BadRequest)]
        [InlineData("Package", 0, 5, "Nice trip", StatusCodes.Status400BadRequest)]
        [InlineData("Package", 10, 0, "Nice trip", StatusCodes.Status400BadRequest)]
        [InlineData("Package", 10, 6, "Nice trip", StatusCodes.Status400BadRequest)]
        [InlineData("Package", 10, 4, "  ", StatusCodes.Status400BadRequest)]
        [InlineData("Package", 999, 5, "Does not exist", StatusCodes.Status404NotFound)]
        public async Task CreateReview_InvalidInputsOrMissingItem_ReturnsExpectedErrorStatus(
            string itemType,
            int itemId,
            int rating,
            string comment,
            int expectedStatus)
        {
            var result = await _reviewService.CreateReviewAsync(1, new CreateReviewDto
            {
                ItemType = itemType,
                ItemId = itemId,
                Rating = rating,
                Comment = comment
            });

            Assert.False(result.Succeeded);
            Assert.Equal(expectedStatus, result.StatusCode);
        }

        [Fact]
        public async Task GetItemReviews_WhenNoReviewsExist_ReturnsZeroAverageAndEmptyList()
        {
            var summary = await _reviewService.GetItemReviewsAsync("Hotel", 20);

            Assert.True(summary.Succeeded);
            Assert.Equal(0m, summary.Data!.AverageRating);
            Assert.Equal(0, summary.Data.ReviewCount);
            Assert.Empty(summary.Data.Reviews);
        }

        // =====================================================================
        // WISHLIST: TOGGLE, HYDRATION & OWNERSHIP ENFORCEMENT
        // =====================================================================

        [Fact]
        public async Task ToggleWishlist_AddsThenRemovesItemAndHydratesCatalogMetadata()
        {
            // First toggle saves the hotel
            var savedResult = await _wishlistService.ToggleWishlistAsync(1, new ToggleWishlistDto
            {
                ItemType = "Hotel",
                ItemId = 20
            });

            Assert.True(savedResult.Succeeded);
            Assert.True(savedResult.Data!.Saved);
            Assert.NotNull(savedResult.Data.Item);
            Assert.Equal("Ocean View Resort", savedResult.Data.Item!.ItemName);
            Assert.Equal(5500m, savedResult.Data.Item.Price);
            Assert.Equal("/ night", savedResult.Data.Item.PriceLabel);

            // GET /api/wishlist/me returns hydrated item for Customer 1 only
            var aliceList = await _wishlistService.GetCustomerWishlistAsync(1);
            var bobList = await _wishlistService.GetCustomerWishlistAsync(2);
            Assert.Single(aliceList);
            Assert.Empty(bobList);

            // Second toggle removes it
            var removedResult = await _wishlistService.ToggleWishlistAsync(1, new ToggleWishlistDto
            {
                ItemType = "hotel",
                ItemId = 20
            });

            Assert.True(removedResult.Succeeded);
            Assert.False(removedResult.Data!.Saved);
            Assert.Equal(savedResult.Data.Item.Id, removedResult.Data.RemovedItemId);
            Assert.Empty(await _wishlistService.GetCustomerWishlistAsync(1));
        }

        [Fact]
        public async Task DeleteWishlistItem_EnforcesCustomerOwnership()
        {
            var added = await _wishlistService.ToggleWishlistAsync(1, new ToggleWishlistDto
            {
                ItemType = "Package",
                ItemId = 10
            });
            var wishlistItemId = added.Data!.Item!.Id;

            // Customer 2 cannot delete Customer 1's wishlist item -> 403 Forbidden
            var otherCustomerAttempt = await _wishlistService.DeleteWishlistItemAsync(
                wishlistItemId,
                callerCustomerId: 2,
                isAdmin: false);
            Assert.Equal(StatusCodes.Status403Forbidden, otherCustomerAttempt.StatusCode);
            Assert.Single(await _wishlistService.GetCustomerWishlistAsync(1));

            // Customer 1 can delete their own wishlist item -> 204 NoContent
            var ownerAttempt = await _wishlistService.DeleteWishlistItemAsync(
                wishlistItemId,
                callerCustomerId: 1,
                isAdmin: false);
            Assert.Equal(StatusCodes.Status204NoContent, ownerAttempt.StatusCode);
            Assert.Empty(await _wishlistService.GetCustomerWishlistAsync(1));
        }

        [Fact]
        public void Controllers_EnforceExpectedAuthorizationMetadata()
        {
            Assert.NotNull(typeof(WishlistController).GetCustomAttribute<AuthorizeAttribute>());

            var getReviews = typeof(ReviewsController).GetMethod(nameof(ReviewsController.GetItemReviews));
            var postReview = typeof(ReviewsController).GetMethod(nameof(ReviewsController.CreateReview));

            Assert.NotNull(getReviews?.GetCustomAttribute<AllowAnonymousAttribute>());
            Assert.NotNull(postReview?.GetCustomAttribute<AuthorizeAttribute>());
        }

        [Fact]
        public async Task WishlistController_DeleteAnotherCustomersItem_ReturnsForbidResult()
        {
            var saved = await _wishlistService.ToggleWishlistAsync(1, new ToggleWishlistDto
            {
                ItemType = "Vehicle",
                ItemId = 30
            });

            var bobClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "2"),
                new Claim(ClaimTypes.Role, "Customer")
            }, "TestJwt"));

            var controller = new WishlistController(_wishlistService)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = bobClaims }
                }
            };

            var actionResult = await controller.DeleteWishlistItem(saved.Data!.Item!.Id, CancellationToken.None);
            Assert.IsType<ForbidResult>(actionResult);
        }
    }
}
