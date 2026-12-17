using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using TravelAway.API.Controllers;
using TravelAway.API.Data;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;
using TravelAway.API.Services;
using Xunit;

namespace TravelAway.API.Tests
{
    public class CatalogQueryAndValidationTests : IDisposable
    {
        private readonly TravelAwayDbContext _context;
        private readonly PackageRepository _packageRepository;
        private readonly HotelRepository _hotelRepository;
        private readonly VehicleRepository _vehicleRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly BookingRepository _bookingRepository;
        private readonly ContactRepository _contactRepository;
        private readonly CatalogController _catalogController;
        private readonly CustomerController _customerController;
        private readonly AdminController _adminController;

        public CatalogQueryAndValidationTests()
        {
            var options = new DbContextOptionsBuilder<TravelAwayDbContext>()
                .UseInMemoryDatabase(databaseName: $"TravelAwayCatalogTests_{Guid.NewGuid():N}")
                .Options;

            _context = new TravelAwayDbContext(options);
            SeedCatalogData(_context);

            _packageRepository = new PackageRepository(_context);
            _hotelRepository = new HotelRepository(_context);
            _vehicleRepository = new VehicleRepository(_context);
            _customerRepository = new CustomerRepository(_context);
            _bookingRepository = new BookingRepository(_context);
            _contactRepository = new ContactRepository(_context);

            var passwordService = new BcryptPasswordService();
            var jwtService = new JwtTokenService(Options.Create(new JwtOptions
            {
                Issuer = "TravelAway.API",
                Audience = "TravelAway.Web",
                SigningKey = "TravelAway-Catalog-Test-SigningKey-32Bytes+!"
            }));
            var bookingService = new BookingService(
                _customerRepository,
                _packageRepository,
                _hotelRepository,
                _vehicleRepository,
                _bookingRepository);

            _catalogController = new CatalogController(_packageRepository, _hotelRepository, _vehicleRepository);
            _customerController = new CustomerController(
                _customerRepository,
                _packageRepository,
                _hotelRepository,
                _vehicleRepository,
                _bookingRepository,
                _contactRepository,
                passwordService,
                jwtService,
                bookingService);
            _adminController = new AdminController(
                _hotelRepository,
                _vehicleRepository,
                _packageRepository,
                _customerRepository,
                _bookingRepository,
                _contactRepository,
                passwordService,
                jwtService,
                new ConfigurationBuilder().Build());
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        private static void SeedCatalogData(TravelAwayDbContext db)
        {
            var customer = new Customer
            {
                CustomerId = 1,
                FirstName = "Alice",
                LastName = "Tester",
                EmailId = "alice@example.com",
                Password = "$2a$11$dummyhashdummyhashdummyhashdummyhashdummyhashdummyha",
                Role = "Customer",
                IsActive = true
            };
            db.Customers.Add(customer);

            db.Packages.AddRange(
                new Package
                {
                    PackageId = 1,
                    PackageName = "Goa Sunset Escape",
                    Destination = "Goa",
                    City = "Panaji",
                    Country = "India",
                    PackageType = "Domestic",
                    Descriptions = "Beaches and seafood",
                    PlacesToVisit = "Baga, Calangute",
                    NumberOfDays = 4,
                    NumberOfNights = 3,
                    Price = 12000m,
                    Rating = 4.6m,
                    MinGuests = 1,
                    MaxGuests = 6,
                    AvailableSeats = 10,
                    AvailableFrom = new DateTime(2027, 1, 1),
                    AvailableTo = new DateTime(2027, 12, 31),
                    IsFeatured = true,
                    IsActive = true,
                    IsAvailable = true
                },
                new Package
                {
                    PackageId = 2,
                    PackageName = "Swiss Alpine Odyssey",
                    Destination = "Swiss Alps",
                    City = "Zurich",
                    Country = "Switzerland",
                    PackageType = "International",
                    Descriptions = "Scenic mountain rail tour",
                    PlacesToVisit = "Zurich, Interlaken, Lucerne",
                    NumberOfDays = 7,
                    NumberOfNights = 6,
                    Price = 85000m,
                    Rating = 4.9m,
                    MinGuests = 2,
                    MaxGuests = 8,
                    AvailableSeats = 8,
                    AvailableFrom = new DateTime(2027, 4, 1),
                    AvailableTo = new DateTime(2027, 10, 31),
                    IsFeatured = true,
                    IsActive = true,
                    IsAvailable = true
                },
                new Package
                {
                    PackageId = 3,
                    PackageName = "Jaipur Royal Heritage",
                    Destination = "Jaipur",
                    City = "Jaipur",
                    Country = "India",
                    PackageType = "Domestic",
                    Descriptions = "Forts and palaces",
                    PlacesToVisit = "Amber Fort, Hawa Mahal",
                    NumberOfDays = 3,
                    NumberOfNights = 2,
                    Price = 9500m,
                    Rating = 4.3m,
                    MinGuests = 1,
                    MaxGuests = 4,
                    AvailableSeats = 3,
                    IsFeatured = false,
                    IsActive = true,
                    IsAvailable = true
                },
                new Package
                {
                    PackageId = 4,
                    PackageName = "Kerala Backwaters Cruise",
                    Destination = "Alleppey",
                    City = "Kochi",
                    Country = "India",
                    PackageType = "Domestic",
                    Descriptions = "Houseboat retreat",
                    PlacesToVisit = "Alleppey, Munnar",
                    NumberOfDays = 5,
                    NumberOfNights = 4,
                    Price = 18000m,
                    Rating = 4.8m,
                    MinGuests = 1,
                    MaxGuests = 10,
                    AvailableSeats = 12,
                    IsFeatured = false,
                    IsActive = true,
                    IsAvailable = true
                },
                new Package
                {
                    PackageId = 5,
                    PackageName = "Archived Winter Trek",
                    Destination = "Manali",
                    City = "Manali",
                    Country = "India",
                    PackageType = "Domestic",
                    Descriptions = "Closed season trek",
                    PlacesToVisit = "Solang Valley",
                    NumberOfDays = 5,
                    NumberOfNights = 4,
                    Price = 7000m,
                    Rating = 4.1m,
                    MinGuests = 1,
                    MaxGuests = 6,
                    AvailableSeats = 10,
                    IsFeatured = false,
                    IsActive = false,
                    IsAvailable = false
                });

            db.Hotels.AddRange(
                new Hotel
                {
                    HotelId = 1,
                    HotelName = "Goa Palm Resort",
                    City = "Goa",
                    Country = "India",
                    Rating = 5,
                    Price = 6000m,
                    Amenities = "Pool, Spa, WiFi, Beachfront",
                    MaxGuestsPerRoom = 3,
                    AvailableRooms = 2,
                    IsAvailable = true
                },
                new Hotel
                {
                    HotelId = 2,
                    HotelName = "Goa Budget Inn",
                    City = "Goa",
                    Country = "India",
                    Rating = 3,
                    Price = 2200m,
                    Amenities = "WiFi, Breakfast",
                    MaxGuestsPerRoom = 2,
                    AvailableRooms = 5,
                    IsAvailable = true
                },
                new Hotel
                {
                    HotelId = 3,
                    HotelName = "Jaipur Haveli Palace",
                    City = "Jaipur",
                    Country = "India",
                    Rating = 4,
                    Price = 4500m,
                    Amenities = "Pool, WiFi, Rooftop Dining",
                    MaxGuestsPerRoom = 2,
                    AvailableRooms = 4,
                    IsAvailable = true
                },
                new Hotel
                {
                    HotelId = 4,
                    HotelName = "Zurich Lake Suites",
                    City = "Zurich",
                    Country = "Switzerland",
                    Rating = 5,
                    Price = 14000m,
                    Amenities = "Spa, Gym, WiFi",
                    MaxGuestsPerRoom = 2,
                    AvailableRooms = 3,
                    IsAvailable = true
                },
                new Hotel
                {
                    HotelId = 5,
                    HotelName = "Closed Renovation Lodge",
                    City = "Goa",
                    Country = "India",
                    Rating = 4,
                    Price = 3000m,
                    Amenities = "WiFi",
                    MaxGuestsPerRoom = 2,
                    AvailableRooms = 0,
                    IsAvailable = false
                });

            db.Vehicles.AddRange(
                new Vehicle
                {
                    VehicleId = 1,
                    VehicleName = "Toyota Innova Crysta",
                    VehicleType = "SUV",
                    City = "Goa",
                    PricePerDay = 3500m,
                    RatePerHour = 450m,
                    RatePerKm = 18m,
                    SeatingCapacity = 7,
                    Rating = 4.8m,
                    FuelType = "Diesel",
                    Transmission = "Automatic",
                    DriverIncluded = true,
                    IsAvailable = true
                },
                new Vehicle
                {
                    VehicleId = 2,
                    VehicleName = "Honda Activa Scooter",
                    VehicleType = "Two-Wheeler",
                    City = "Goa",
                    PricePerDay = 600m,
                    RatePerHour = 90m,
                    RatePerKm = 6m,
                    SeatingCapacity = 2,
                    Rating = 4.2m,
                    FuelType = "Petrol",
                    Transmission = "Automatic",
                    DriverIncluded = false,
                    IsAvailable = true
                },
                new Vehicle
                {
                    VehicleId = 3,
                    VehicleName = "Swift City Hatchback",
                    VehicleType = "Four-Wheeler",
                    City = "Jaipur",
                    PricePerDay = 0m, // Effective daily rate = RatePerHour * 8 = 2000
                    RatePerHour = 250m,
                    RatePerKm = 12m,
                    SeatingCapacity = 5,
                    Rating = 4.5m,
                    FuelType = "Petrol",
                    Transmission = "Manual",
                    DriverIncluded = false,
                    IsAvailable = true
                },
                new Vehicle
                {
                    VehicleId = 4,
                    VehicleName = "Force Traveller Mini-Bus",
                    VehicleType = "Mini-Bus",
                    City = "Goa",
                    PricePerDay = 6500m,
                    RatePerHour = 850m,
                    RatePerKm = 28m,
                    SeatingCapacity = 14,
                    Rating = 4.7m,
                    FuelType = "Diesel",
                    Transmission = "Manual",
                    DriverIncluded = true,
                    IsAvailable = true
                },
                new Vehicle
                {
                    VehicleId = 5,
                    VehicleName = "Unavailable Repair Sedan",
                    VehicleType = "Four-Wheeler",
                    City = "Goa",
                    PricePerDay = 2500m,
                    RatePerHour = 320m,
                    RatePerKm = 14m,
                    SeatingCapacity = 5,
                    Rating = 4.0m,
                    FuelType = "Petrol",
                    Transmission = "Automatic",
                    DriverIncluded = true,
                    IsAvailable = false
                });

            // Seed bookings for date-availability filtering tests:
            // Hotel 1 has 2 rooms; 2 rooms booked July 10-15 (fully booked) + 1 cancelled booking July 20-22
            db.Bookings.AddRange(
                new Booking
                {
                    BookingId = 1,
                    BookingReference = "TRV-HOT-001",
                    CustomerId = 1,
                    ItemType = "Hotel",
                    ItemId = 1,
                    HotelId = 1,
                    StartDate = new DateTime(2027, 7, 10),
                    EndDate = new DateTime(2027, 7, 15),
                    RoomsCount = 2,
                    Status = "Confirmed"
                },
                new Booking
                {
                    BookingId = 2,
                    BookingReference = "TRV-VEH-001",
                    CustomerId = 1,
                    ItemType = "Vehicle",
                    ItemId = 1,
                    VehicleId = 1,
                    StartDate = new DateTime(2027, 7, 10),
                    EndDate = new DateTime(2027, 7, 15),
                    Status = "Confirmed"
                },
                new Booking
                {
                    BookingId = 3,
                    BookingReference = "TRV-VEH-002",
                    CustomerId = 1,
                    ItemType = "Vehicle",
                    ItemId = 2,
                    VehicleId = 2,
                    StartDate = new DateTime(2027, 7, 10),
                    EndDate = new DateTime(2027, 7, 15),
                    Status = "Cancelled"
                });

            db.SaveChanges();
        }

        // =====================================================================
        // PACKAGES: FILTERING, PRICE BOUNDS, SORTING, PAGINATION
        // =====================================================================

        [Fact]
        public async Task GetPackages_FiltersBySearchCityPriceBoundsGuestsAndActiveOnly()
        {
            var result = await _catalogController.GetPackages(new PackageFilterDto
            {
                PackageType = "Domestic",
                MinPrice = 10000m,
                MaxPrice = 20000m,
                Guests = 4,
                ActiveOnly = true,
                SortBy = "price_asc"
            }, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var paged = Assert.IsType<PagedResultDto<PackageDto>>(ok.Value);

            // Excludes Archived (inactive), Jaipur (9500 & only 3 seats), Swiss Alps (International & 85000)
            Assert.Equal(2, paged.TotalCount);
            Assert.Equal(new[] { 1, 4 }, paged.Items.Select(p => p.PackageId).ToArray());

            // Text search across destination/places
            var searchResult = await _catalogController.GetPackages(new PackageFilterDto
            {
                Search = "interlaken"
            }, CancellationToken.None);
            var searchPaged = Assert.IsType<PagedResultDto<PackageDto>>(Assert.IsType<OkObjectResult>(searchResult.Result).Value);
            Assert.Equal(2, Assert.Single(searchPaged.Items).PackageId);

            // City filter
            var cityResult = await _catalogController.GetPackages(new PackageFilterDto
            {
                City = "panaji"
            }, CancellationToken.None);
            var cityPaged = Assert.IsType<PagedResultDto<PackageDto>>(Assert.IsType<OkObjectResult>(cityResult.Result).Value);
            Assert.Equal(1, Assert.Single(cityPaged.Items).PackageId);
        }

        [Theory]
        [InlineData("price_asc", new[] { 3, 1, 4, 2 })]
        [InlineData("price_desc", new[] { 2, 4, 1, 3 })]
        [InlineData("rating_desc", new[] { 2, 4, 1, 3 })]
        [InlineData("duration_desc", new[] { 2, 4, 1, 3 })]
        public async Task GetPackages_SortsCorrectlyByPriceRatingAndDuration(string sortBy, int[] expectedIds)
        {
            var result = await _catalogController.GetPackages(new PackageFilterDto
            {
                ActiveOnly = true,
                SortBy = sortBy
            }, CancellationToken.None);

            var paged = Assert.IsType<PagedResultDto<PackageDto>>(Assert.IsType<OkObjectResult>(result.Result).Value);
            Assert.Equal(expectedIds, paged.Items.Select(p => p.PackageId).ToArray());
        }

        [Fact]
        public async Task GetPackages_PaginatesAndClampsOutOfRangePageParameters()
        {
            // 4 active packages sorted by price_asc: [3 (9500), 1 (12000), 4 (18000), 2 (85000)]
            var page1 = Assert.IsType<PagedResultDto<PackageDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetPackages(new PackageFilterDto
                {
                    SortBy = "price_asc",
                    Page = 1,
                    PageSize = 2
                }, CancellationToken.None)).Result).Value);

            var page2 = Assert.IsType<PagedResultDto<PackageDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetPackages(new PackageFilterDto
                {
                    SortBy = "price_asc",
                    Page = 2,
                    PageSize = 2
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(4, page1.TotalCount);
            Assert.Equal(2, page1.TotalPages);
            Assert.Equal(new[] { 3, 1 }, page1.Items.Select(p => p.PackageId).ToArray());
            Assert.Equal(new[] { 4, 2 }, page2.Items.Select(p => p.PackageId).ToArray());

            // Page < 1 clamps to 1; PageSize > 100 clamps to 100
            var clamped = await _packageRepository.SearchAsync(new PackageFilterDto
            {
                Page = -5,
                PageSize = 500
            });
            Assert.Equal(1, clamped.Page);
            Assert.Equal(100, clamped.PageSize);
        }

        [Fact]
        public async Task GetPackages_InvalidPriceDaysOrDateBounds_ReturnsBadRequest()
        {
            var badPrice = await _catalogController.GetPackages(new PackageFilterDto { MinPrice = 50000, MaxPrice = 10000 }, CancellationToken.None);
            var badDays = await _catalogController.GetPackages(new PackageFilterDto { MinDays = 10, MaxDays = 3 }, CancellationToken.None);
            var badDates = await _catalogController.GetPackages(new PackageFilterDto
            {
                TravelStartDate = new DateTime(2027, 6, 10),
                TravelEndDate = new DateTime(2027, 6, 5)
            }, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(badPrice.Result);
            Assert.IsType<BadRequestObjectResult>(badDays.Result);
            Assert.IsType<BadRequestObjectResult>(badDates.Result);
        }

        // =====================================================================
        // HOTELS: FILTERING, PRICE BOUNDS, DATE AVAILABILITY, SORTING, PAGINATION
        // =====================================================================

        [Fact]
        public async Task GetHotels_FiltersByCityRatingAmenityPriceAndOverlappingAvailability()
        {
            // City + price bounds + amenity
            var goaFiltered = Assert.IsType<PagedResultDto<HotelDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetHotels(new HotelFilterDto
                {
                    City = "Goa",
                    MinPrice = 2000m,
                    MaxPrice = 7000m,
                    MinRating = 4,
                    Amenity = "Spa"
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(1, Assert.Single(goaFiltered.Items).HotelId);

            // Date availability: Hotel 1 has 2/2 rooms booked July 10-15, so searching July 11-13 excludes Hotel 1
            var dateFiltered = Assert.IsType<PagedResultDto<HotelDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetHotels(new HotelFilterDto
                {
                    City = "Goa",
                    CheckInDate = new DateTime(2027, 7, 11),
                    CheckOutDate = new DateTime(2027, 7, 13),
                    Rooms = 1
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(2, Assert.Single(dateFiltered.Items).HotelId); // Only Goa Budget Inn remains available
        }

        [Theory]
        [InlineData("price_asc", new[] { 2, 3, 1, 4 })]
        [InlineData("price_desc", new[] { 4, 1, 3, 2 })]
        [InlineData("rating_asc", new[] { 2, 3, 1, 4 })]
        public async Task GetHotels_SortsAndPaginatesCorrectly(string sortBy, int[] expectedOrder)
        {
            var sorted = Assert.IsType<PagedResultDto<HotelDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetHotels(new HotelFilterDto
                {
                    OnlyAvailable = true,
                    SortBy = sortBy
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(expectedOrder, sorted.Items.Select(h => h.HotelId).ToArray());

            // Paginate page 2 of size 2
            var page2 = Assert.IsType<PagedResultDto<HotelDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetHotels(new HotelFilterDto
                {
                    OnlyAvailable = true,
                    SortBy = "price_asc",
                    Page = 2,
                    PageSize = 2
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(4, page2.TotalCount);
            Assert.Equal(2, page2.TotalPages);
            Assert.Equal(new[] { 1, 4 }, page2.Items.Select(h => h.HotelId).ToArray());
        }

        [Fact]
        public async Task GetHotels_InvalidPriceOrDateBounds_ReturnsBadRequest()
        {
            var badPrice = await _catalogController.GetHotels(new HotelFilterDto { MinPrice = 8000, MaxPrice = 3000 }, CancellationToken.None);
            var badDates = await _catalogController.GetHotels(new HotelFilterDto
            {
                CheckInDate = new DateTime(2027, 7, 10),
                CheckOutDate = new DateTime(2027, 7, 10)
            }, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(badPrice.Result);
            Assert.IsType<BadRequestObjectResult>(badDates.Result);
        }

        // =====================================================================
        // VEHICLES: FILTERING, EFFECTIVE DAILY PRICE, OVERLAPS, SORTING, PAGINATION
        // =====================================================================

        [Fact]
        public async Task GetVehicles_FiltersByEffectiveDailyPriceSeatsAndOverlappingBookings()
        {
            // Effective daily prices of available vehicles:
            // #2 Activa = 600, #3 Swift = 2000 (250*8), #1 Innova = 3500, #4 Mini-Bus = 6500
            var priceBounded = Assert.IsType<PagedResultDto<VehicleDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetVehicles(new VehicleFilterDto
                {
                    MinPrice = 1500m,
                    MaxPrice = 4000m,
                    SortBy = "price_asc"
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(new[] { 3, 1 }, priceBounded.Items.Select(v => v.VehicleId).ToArray());

            // Overlapping bookings July 11-13:
            // Vehicle 1 has Confirmed booking -> excluded; Vehicle 2 has Cancelled booking -> included!
            var availableInDates = Assert.IsType<PagedResultDto<VehicleDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetVehicles(new VehicleFilterDto
                {
                    City = "Goa",
                    PickupDate = new DateTime(2027, 7, 11),
                    ReturnDate = new DateTime(2027, 7, 13),
                    SortBy = "price_asc"
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(new[] { 2, 4 }, availableInDates.Items.Select(v => v.VehicleId).ToArray());

            // MinSeats + DriverIncluded filter
            var largeWithDriver = Assert.IsType<PagedResultDto<VehicleDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetVehicles(new VehicleFilterDto
                {
                    MinSeats = 7,
                    DriverIncluded = true,
                    SortBy = "seats",
                    SortDescending = true
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(new[] { 4, 1 }, largeWithDriver.Items.Select(v => v.VehicleId).ToArray());
        }

        [Fact]
        public async Task GetVehicles_SortsByPriceAndRatingAndPaginates()
        {
            var byPriceDesc = Assert.IsType<PagedResultDto<VehicleDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetVehicles(new VehicleFilterDto
                {
                    SortBy = "price_desc",
                    Page = 1,
                    PageSize = 2
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(4, byPriceDesc.TotalCount);
            Assert.Equal(2, byPriceDesc.TotalPages);
            Assert.Equal(new[] { 4, 1 }, byPriceDesc.Items.Select(v => v.VehicleId).ToArray());

            var byRatingDesc = Assert.IsType<PagedResultDto<VehicleDto>>(
                Assert.IsType<OkObjectResult>((await _catalogController.GetVehicles(new VehicleFilterDto
                {
                    SortBy = "rating_desc"
                }, CancellationToken.None)).Result).Value);

            Assert.Equal(new[] { 1, 4, 3, 2 }, byRatingDesc.Items.Select(v => v.VehicleId).ToArray());
        }

        [Fact]
        public async Task GetVehicles_InvalidPriceOrDateBounds_ReturnsBadRequestAcrossControllers()
        {
            var badPrice = new VehicleFilterDto { MinPrice = 5000, MaxPrice = 1000 };
            var badMaxPerDay = new VehicleFilterDto { MinPrice = 5000, MaxPricePerDay = 2000 };
            var badDates = new VehicleFilterDto
            {
                PickupDate = new DateTime(2027, 8, 5),
                ReturnDate = new DateTime(2027, 8, 1)
            };

            Assert.IsType<BadRequestObjectResult>((await _catalogController.GetVehicles(badPrice, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _catalogController.GetVehicles(badMaxPerDay, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _catalogController.GetVehicles(badDates, CancellationToken.None)).Result);

            Assert.IsType<BadRequestObjectResult>((await _customerController.SearchVehicles(badPrice, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _customerController.SearchVehicles(badDates, CancellationToken.None)).Result);

            Assert.IsType<BadRequestObjectResult>((await _adminController.SearchVehicles(badPrice, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _adminController.SearchVehicles(badDates, CancellationToken.None)).Result);
        }

        // =====================================================================
        // MISSING / INVALID ID HANDLING (400 BAD REQUEST & 404 NOT FOUND)
        // =====================================================================

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-99)]
        public async Task CatalogAndAdminEndpoints_NonPositiveIds_ReturnBadRequest(int invalidId)
        {
            Assert.IsType<BadRequestObjectResult>((await _catalogController.GetPackageById(invalidId, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _catalogController.GetHotelById(invalidId, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _catalogController.GetVehicleById(invalidId, CancellationToken.None)).Result);

            Assert.IsType<BadRequestObjectResult>((await _customerController.GetPackageById(invalidId, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _customerController.GetPackageDetailsByPackageId(invalidId, null, CancellationToken.None)).Result);

            Assert.IsType<BadRequestObjectResult>((await _adminController.GetHotelById(invalidId, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>(await _adminController.DeleteHotel(invalidId, CancellationToken.None));
            Assert.IsType<BadRequestObjectResult>((await _adminController.GetVehicleById(invalidId, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>(await _adminController.DeleteVehicle(invalidId, CancellationToken.None));
            Assert.IsType<BadRequestObjectResult>((await _adminController.GetPackageById(invalidId, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>(await _adminController.DeletePackage(invalidId, CancellationToken.None));
            Assert.IsType<BadRequestObjectResult>((await _adminController.UpdateBookingStatus(invalidId, new UpdateBookingStatusDto { Status = "Confirmed" }, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await _adminController.ResolveContact(invalidId, CancellationToken.None)).Result);
        }

        [Fact]
        public async Task CatalogAndAdminEndpoints_MissingPositiveIds_ReturnNotFound()
        {
            const int missingId = 99999;

            Assert.IsType<NotFoundObjectResult>((await _catalogController.GetPackageById(missingId, CancellationToken.None)).Result);
            Assert.IsType<NotFoundObjectResult>((await _catalogController.GetHotelById(missingId, CancellationToken.None)).Result);
            Assert.IsType<NotFoundObjectResult>((await _catalogController.GetVehicleById(missingId, CancellationToken.None)).Result);

            Assert.IsType<NotFoundObjectResult>((await _customerController.GetPackageById(missingId, CancellationToken.None)).Result);
            Assert.IsType<NotFoundObjectResult>((await _customerController.GetPackageDetailsByPackageId(missingId, null, CancellationToken.None)).Result);

            Assert.IsType<NotFoundObjectResult>((await _adminController.GetHotelById(missingId, CancellationToken.None)).Result);
            Assert.IsType<NotFoundObjectResult>(await _adminController.DeleteHotel(missingId, CancellationToken.None));
            Assert.IsType<NotFoundObjectResult>((await _adminController.GetVehicleById(missingId, CancellationToken.None)).Result);
            Assert.IsType<NotFoundObjectResult>(await _adminController.DeleteVehicle(missingId, CancellationToken.None));
            Assert.IsType<NotFoundObjectResult>((await _adminController.GetPackageById(missingId, CancellationToken.None)).Result);
            Assert.IsType<NotFoundObjectResult>(await _adminController.DeletePackage(missingId, CancellationToken.None));
            Assert.IsType<NotFoundObjectResult>((await _adminController.UpdateBookingStatus(missingId, new UpdateBookingStatusDto { Status = "Confirmed" }, CancellationToken.None)).Result);
            Assert.IsType<NotFoundObjectResult>((await _adminController.ResolveContact(missingId, CancellationToken.None)).Result);
        }

        [Fact]
        public async Task CatalogEndpoints_ExistingIds_ReturnOkWithMappedDtos()
        {
            var pkg = Assert.IsType<PackageDto>(Assert.IsType<OkObjectResult>((await _catalogController.GetPackageById(1, CancellationToken.None)).Result).Value);
            var hotel = Assert.IsType<HotelDto>(Assert.IsType<OkObjectResult>((await _catalogController.GetHotelById(1, CancellationToken.None)).Result).Value);
            var vehicle = Assert.IsType<VehicleDto>(Assert.IsType<OkObjectResult>((await _catalogController.GetVehicleById(1, CancellationToken.None)).Result).Value);

            Assert.Equal("Goa Sunset Escape", pkg.PackageName);
            Assert.Equal("Goa Palm Resort", hotel.HotelName);
            Assert.Equal("Toyota Innova Crysta", vehicle.VehicleName);
        }
    }
}
