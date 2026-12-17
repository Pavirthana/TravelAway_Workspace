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
    public class BookingsAuthorizationTests
    {
        private readonly FakeCustomerRepository _customers = new();
        private readonly FakePackageRepository _packages = new();
        private readonly FakeHotelRepository _hotels = new();
        private readonly FakeVehicleRepository _vehicles = new();
        private readonly FakeBookingRepository _bookings = new();
        private readonly FakeContactRepository _contacts = new();
        private readonly BookingService _bookingService;

        public BookingsAuthorizationTests()
        {
            _customers.Seed(
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "Alice",
                    LastName = "Owner",
                    EmailId = "alice@example.com",
                    Password = "hash",
                    Role = "Customer",
                    IsActive = true
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Bob",
                    LastName = "Other",
                    EmailId = "bob@example.com",
                    Password = "hash",
                    Role = "Customer",
                    IsActive = true
                });

            _hotels.Seed(new Hotel
            {
                HotelId = 20,
                HotelName = "Ocean View Hotel",
                City = "Goa",
                Price = 5000m,
                Currency = "INR",
                MaxGuestsPerRoom = 2,
                AvailableRooms = 5,
                IsAvailable = true
            });

            _bookings.Seed(
                new Booking
                {
                    BookingId = 101,
                    BookingReference = "TRV-ALICE-101",
                    CustomerId = 1,
                    ItemType = "Hotel",
                    ItemId = 20,
                    HotelId = 20,
                    StartDate = new DateTime(2027, 6, 1),
                    EndDate = new DateTime(2027, 6, 4),
                    Adults = 2,
                    GuestCount = 2,
                    RoomsCount = 1,
                    UnitPrice = 15000m,
                    ServiceFee = 750m,
                    TaxAmount = 1890m,
                    TotalPrice = 17640m,
                    Status = "Confirmed",
                    CreatedAt = new DateTime(2027, 5, 1)
                },
                new Booking
                {
                    BookingId = 202,
                    BookingReference = "TRV-BOB-202",
                    CustomerId = 2,
                    ItemType = "Hotel",
                    ItemId = 20,
                    HotelId = 20,
                    StartDate = new DateTime(2027, 6, 10),
                    EndDate = new DateTime(2027, 6, 12),
                    Adults = 1,
                    GuestCount = 1,
                    RoomsCount = 1,
                    UnitPrice = 10000m,
                    ServiceFee = 500m,
                    TaxAmount = 1260m,
                    TotalPrice = 11760m,
                    Status = "Confirmed",
                    CreatedAt = new DateTime(2027, 5, 2)
                });

            _bookingService = new BookingService(_customers, _packages, _hotels, _vehicles, _bookings);
        }

        private static ClaimsPrincipal CreatePrincipal(int? customerId, string role)
        {
            var claims = new List<Claim>();
            if (customerId.HasValue)
            {
                claims.Add(new Claim(ClaimTypes.NameIdentifier, customerId.Value.ToString()));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var identity = new ClaimsIdentity(claims, "TestJwt");
            return new ClaimsPrincipal(identity);
        }

        private BookingsController CreateBookingsController(ClaimsPrincipal user)
        {
            return new BookingsController(_bookingService, _bookings)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = user }
                }
            };
        }

        private CustomerController CreateCustomerController(ClaimsPrincipal user)
        {
            var customerService = new CustomerService(
                _customers,
                _bookings,
                _contacts,
                new StubPasswordService(),
                _bookingService);
            var catalogService = new CatalogService(_packages, _hotels, _vehicles);

            return new CustomerController(customerService, catalogService, _bookingService)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = user }
                }
            };
        }

        // =====================================================================
        // AUTHORIZATION METADATA CHECKS
        // =====================================================================

        [Fact]
        public void BookingsController_RequiresAuthorizationAtControllerLevel()
        {
            var authorizeAttr = typeof(BookingsController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(authorizeAttr);
        }

        [Theory]
        [InlineData(nameof(CustomerController.CreateBooking))]
        [InlineData(nameof(CustomerController.GetCustomerBookings))]
        [InlineData(nameof(CustomerController.GetBookingByReference))]
        [InlineData(nameof(CustomerController.CancelBooking))]
        public void CustomerController_BookingEndpoints_RequireAuthorization(string actionName)
        {
            var method = typeof(CustomerController).GetMethod(actionName);
            Assert.NotNull(method);
            Assert.NotNull(method!.GetCustomAttribute<AuthorizeAttribute>());
        }

        // =====================================================================
        // BOOKINGS CONTROLLER: CREATE, LIST, VIEW, CANCEL OWNERSHIP CHECKS
        // =====================================================================

        [Fact]
        public async Task CreateBooking_CustomerCannotCreateBookingForAnotherCustomer_ReturnsForbid()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: 1, role: "Customer"));
            var dto = new CreateBookingDto
            {
                CustomerId = 2, // Attempting to spoof another customer's ID
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 7, 3),
                Adults = 2
            };

            var actionResult = await controller.CreateBooking(dto, CancellationToken.None);

            Assert.IsType<ForbidResult>(actionResult.Result);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CreateBooking_CustomerWithoutClaim_ReturnsUnauthorized()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: null, role: "Customer"));
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 7, 3),
                Adults = 2
            };

            var actionResult = await controller.CreateBooking(dto, CancellationToken.None);

            Assert.IsType<UnauthorizedObjectResult>(actionResult.Result);
        }

        [Fact]
        public async Task CreateBooking_CustomerCreatesOwnBooking_ReturnsCreatedWithComputedServerPrice()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: 1, role: "Customer"));
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 7, 3), // 2 nights * 5000 = 10000; +5% = 500; +12% = 1260; total = 11760
                Adults = 2,
                RoomsCount = 1
            };

            var actionResult = await controller.CreateBooking(dto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var booking = Assert.IsType<BookingDto>(created.Value);
            Assert.Equal(1, booking.CustomerId);
            Assert.Equal(11760m, booking.TotalPrice);
        }

        [Fact]
        public async Task CreateBooking_AdminCanCreateBookingForTargetCustomer()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: null, role: "Admin"));
            var dto = new CreateBookingDto
            {
                CustomerId = 2,
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 8, 1),
                EndDate = new DateTime(2027, 8, 2),
                Adults = 1,
                RoomsCount = 1
            };

            var actionResult = await controller.CreateBooking(dto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var booking = Assert.IsType<BookingDto>(created.Value);
            Assert.Equal(2, booking.CustomerId);
            Assert.Equal(5880m, booking.TotalPrice);
        }

        [Fact]
        public async Task GetMyBookings_ReturnsOnlyAuthenticatedCustomersBookings()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: 1, role: "Customer"));

            var actionResult = await controller.GetMyBookings();

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var list = Assert.IsAssignableFrom<IReadOnlyList<BookingDto>>(ok.Value);
            var single = Assert.Single(list);
            Assert.Equal(101, single.BookingId);
            Assert.Equal(1, single.CustomerId);
        }

        [Fact]
        public async Task GetMyBookings_WithoutCustomerClaim_ReturnsUnauthorized()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: null, role: "Customer"));

            var actionResult = await controller.GetMyBookings();

            Assert.IsType<UnauthorizedObjectResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetBookingById_OtherCustomer_ReturnsForbid()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: 2, role: "Customer"));

            var actionResult = await controller.GetBookingById(101, CancellationToken.None);

            Assert.IsType<ForbidResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetBookingById_OwnerAndAdmin_CanAccessBooking()
        {
            var ownerController = CreateBookingsController(CreatePrincipal(customerId: 1, role: "Customer"));
            var adminController = CreateBookingsController(CreatePrincipal(customerId: null, role: "Admin"));

            var ownerResult = await ownerController.GetBookingById(101, CancellationToken.None);
            var adminResult = await adminController.GetBookingById(101, CancellationToken.None);

            var ownerOk = Assert.IsType<OkObjectResult>(ownerResult.Result);
            var adminOk = Assert.IsType<OkObjectResult>(adminResult.Result);
            Assert.Equal(101, Assert.IsType<BookingDto>(ownerOk.Value).BookingId);
            Assert.Equal(101, Assert.IsType<BookingDto>(adminOk.Value).BookingId);
        }

        [Fact]
        public async Task GetBookingByReference_OtherCustomer_ReturnsForbid()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: 2, role: "Customer"));

            var actionResult = await controller.GetBookingByReference("TRV-ALICE-101", CancellationToken.None);

            Assert.IsType<ForbidResult>(actionResult.Result);
        }

        [Fact]
        public async Task CancelBooking_OtherCustomer_ReturnsForbidAndLeavesBookingConfirmed()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: 2, role: "Customer"));

            var patchResult = await controller.CancelBookingPatch(101, CancellationToken.None);
            var postResult = await controller.CancelBookingPost(101, CancellationToken.None);

            Assert.IsType<ForbidResult>(patchResult.Result);
            Assert.IsType<ForbidResult>(postResult.Result);

            var stored = await _bookings.GetByIdAsync(101);
            Assert.Equal("Confirmed", stored!.Status);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CancelBooking_Owner_CancelsOwnBooking()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: 1, role: "Customer"));

            var actionResult = await controller.CancelBookingPatch(101, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var dto = Assert.IsType<BookingDto>(ok.Value);
            Assert.Equal("Cancelled", dto.Status);
            Assert.Equal(1, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CancelBooking_Admin_CanCancelAnyCustomersBooking()
        {
            var controller = CreateBookingsController(CreatePrincipal(customerId: null, role: "Admin"));

            var actionResult = await controller.CancelBookingPost(202, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var dto = Assert.IsType<BookingDto>(ok.Value);
            Assert.Equal("Cancelled", dto.Status);
        }

        // =====================================================================
        // CUSTOMER CONTROLLER: OWNERSHIP CHECKS FOR LISTING & CANCELLING
        // =====================================================================

        [Fact]
        public async Task CustomerController_GetCustomerBookings_OtherCustomer_ReturnsForbid()
        {
            var controller = CreateCustomerController(CreatePrincipal(customerId: 1, role: "Customer"));

            var actionResult = await controller.GetCustomerBookings(customerId: 2, CancellationToken.None);

            Assert.IsType<ForbidResult>(actionResult.Result);
        }

        [Fact]
        public async Task CustomerController_GetCustomerBookings_OwnerAndAdmin_ReturnOk()
        {
            var ownerController = CreateCustomerController(CreatePrincipal(customerId: 2, role: "Customer"));
            var adminController = CreateCustomerController(CreatePrincipal(customerId: null, role: "Admin"));

            var ownerResult = await ownerController.GetCustomerBookings(2, CancellationToken.None);
            var adminResult = await adminController.GetCustomerBookings(2, CancellationToken.None);

            var ownerOk = Assert.IsType<OkObjectResult>(ownerResult.Result);
            var adminOk = Assert.IsType<OkObjectResult>(adminResult.Result);
            Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<BookingDto>>(ownerOk.Value));
            Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<BookingDto>>(adminOk.Value));
        }

        [Fact]
        public async Task CustomerController_CancelBooking_OtherCustomer_ReturnsForbid()
        {
            var controller = CreateCustomerController(CreatePrincipal(customerId: 1, role: "Customer"));

            var actionResult = await controller.CancelBooking(bookingId: 202, CancellationToken.None);

            Assert.IsType<ForbidResult>(actionResult.Result);
            var bobBooking = await _bookings.GetByIdAsync(202);
            Assert.Equal("Confirmed", bobBooking!.Status);
        }

        private sealed class StubPasswordService : IPasswordService
        {
            public string HashPassword(string plainTextPassword) => plainTextPassword;
            public bool VerifyPassword(string plainTextPassword, string storedHash) => plainTextPassword == storedHash;
        }

        private sealed class StubJwtTokenService : IJwtTokenService
        {
            public JwtTokenResult GenerateToken(string subjectId, string email, string fullName, string role) =>
                new("stub-token", DateTime.UtcNow.AddMinutes(60));
        }
    }
}
