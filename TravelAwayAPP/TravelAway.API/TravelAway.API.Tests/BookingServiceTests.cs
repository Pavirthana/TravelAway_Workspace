using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Services;
using TravelAway.API.Tests.Fakes;
using Xunit;

namespace TravelAway.API.Tests
{
    public class BookingServiceTests
    {
        private readonly FakeCustomerRepository _customers = new();
        private readonly FakePackageRepository _packages = new();
        private readonly FakeHotelRepository _hotels = new();
        private readonly FakeVehicleRepository _vehicles = new();
        private readonly FakeBookingRepository _bookings = new();
        private readonly BookingService _service;

        public BookingServiceTests()
        {
            _customers.Seed(
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "Alice",
                    LastName = "Traveler",
                    EmailId = "alice@example.com",
                    Password = "hashed-password",
                    Role = "Customer",
                    IsActive = true
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Bob",
                    LastName = "Explorer",
                    EmailId = "bob@example.com",
                    Password = "hashed-password",
                    Role = "Customer",
                    IsActive = true
                },
                new Customer
                {
                    CustomerId = 3,
                    FirstName = "Inactive",
                    LastName = "User",
                    EmailId = "inactive@example.com",
                    Password = "hashed-password",
                    Role = "Customer",
                    IsActive = false
                });

            _packages.Seed(
                new Package
                {
                    PackageId = 10,
                    PackageName = "Goa Beach Retreat",
                    Destination = "Goa",
                    City = "Goa",
                    PackageType = "Domestic",
                    Descriptions = "Relaxing beach getaway",
                    PlacesToVisit = "Baga, Calangute",
                    NumberOfDays = 4,
                    NumberOfNights = 3,
                    Price = 10000m,
                    Currency = "INR",
                    MinGuests = 1,
                    MaxGuests = 6,
                    AvailableSeats = 5,
                    IsActive = true,
                    IsAvailable = true
                },
                new Package
                {
                    PackageId = 11,
                    PackageName = "Closed Package",
                    Destination = "Shimla",
                    PackageType = "Domestic",
                    Descriptions = "Seasonal",
                    PlacesToVisit = "Mall Road",
                    NumberOfDays = 3,
                    NumberOfNights = 2,
                    Price = 8000m,
                    IsActive = false,
                    IsAvailable = false
                });

            _hotels.Seed(
                new Hotel
                {
                    HotelId = 20,
                    HotelName = "Seaside Grand Resort",
                    City = "Goa",
                    Price = 4500m,
                    Currency = "INR",
                    Rating = 5,
                    MaxGuestsPerRoom = 2,
                    AvailableRooms = 3,
                    IsAvailable = true
                },
                new Hotel
                {
                    HotelId = 21,
                    HotelName = "Sold Out Inn",
                    City = "Mumbai",
                    Price = 3000m,
                    Currency = "INR",
                    Rating = 3,
                    MaxGuestsPerRoom = 2,
                    AvailableRooms = 5,
                    IsAvailable = false
                });

            _vehicles.Seed(
                new Vehicle
                {
                    VehicleId = 30,
                    VehicleName = "Toyota Innova Crysta",
                    VehicleType = "SUV",
                    City = "Goa",
                    PricePerDay = 3200m,
                    RatePerHour = 450m,
                    RatePerKm = 18m,
                    Currency = "INR",
                    SeatingCapacity = 7,
                    IsAvailable = true
                },
                new Vehicle
                {
                    VehicleId = 31,
                    VehicleName = "City Compact Hatchback",
                    VehicleType = "Four-Wheeler",
                    City = "Bengaluru",
                    PricePerDay = 0m, // Forces fallback to RatePerHour * 8
                    RatePerHour = 250m,
                    RatePerKm = 12m,
                    Currency = "usd",
                    SeatingCapacity = 4,
                    IsAvailable = true
                },
                new Vehicle
                {
                    VehicleId = 32,
                    VehicleName = "Under Maintenance Van",
                    VehicleType = "Mini-Bus",
                    PricePerDay = 5000m,
                    SeatingCapacity = 12,
                    IsAvailable = false
                });

            _service = new BookingService(_customers, _packages, _hotels, _vehicles, _bookings);
        }

        // =====================================================================
        // BOOKING CREATION & SERVER-SIDE TOTAL PRICE CALCULATION
        // =====================================================================

        [Theory]
        [InlineData(1, 0, 10000, 500, 1260, 11760)]
        [InlineData(2, 0, 20000, 1000, 2520, 23520)]
        [InlineData(2, 1, 25000, 1250, 3150, 29400)]
        [InlineData(3, 2, 40000, 2000, 5040, 47040)]
        public async Task CreateBookingAsync_Package_ComputesServerSideTotalFromAdultsAndChildren(
            int adults,
            int children,
            decimal expectedBase,
            decimal expectedServiceFee,
            decimal expectedTax,
            decimal expectedTotal)
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10,
                StartDate = new DateTime(2027, 3, 10),
                EndDate = new DateTime(2027, 3, 14),
                Adults = adults,
                Children = children,
                SpecialRequests = "  Vegetarian meals  "
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.True(result.Succeeded);
            Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
            Assert.NotNull(result.Booking);

            var booking = result.Booking!;
            Assert.Equal("Package", booking.ItemType);
            Assert.Equal(10, booking.ItemId);
            Assert.Equal(10, booking.PackageId);
            Assert.Equal("Goa Beach Retreat", booking.ItemName);
            Assert.Equal(1, booking.CustomerId);
            Assert.Equal(adults, booking.Adults);
            Assert.Equal(children, booking.Children);
            Assert.Equal(adults + children, booking.GuestCount);
            Assert.Equal(expectedBase, booking.UnitPrice);
            Assert.Equal(expectedServiceFee, booking.ServiceFee);
            Assert.Equal(expectedTax, booking.TaxAmount);
            Assert.Equal(expectedTotal, booking.TotalPrice);
            Assert.Equal("Confirmed", booking.Status);
            Assert.Equal("INR", booking.Currency);
            Assert.Equal("Vegetarian meals", booking.SpecialRequests);
            Assert.StartsWith("TRV-", booking.BookingReference);
            Assert.Equal(1, _bookings.SaveChangesCallCount);
            Assert.Single(_bookings.StoredItems);
        }

        [Fact]
        public async Task CreateBookingAsync_Package_RoundsFractionalFeesAndTaxesToTwoDecimals()
        {
            _packages.Seed(new Package
            {
                PackageId = 15,
                PackageName = "Precision Rate Tour",
                Destination = "Jaipur",
                PackageType = "Domestic",
                Descriptions = "Heritage tour",
                PlacesToVisit = "Amber Fort",
                NumberOfDays = 2,
                NumberOfNights = 1,
                Price = 3333.33m,
                Currency = "INR",
                MinGuests = 1,
                MaxGuests = 10,
                AvailableSeats = 10,
                IsActive = true,
                IsAvailable = true
            });

            var dto = new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 15,
                StartDate = new DateTime(2027, 4, 1),
                EndDate = new DateTime(2027, 4, 3),
                Adults = 1,
                Children = 1
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
            var booking = result.Booking!;
            // Base = 3333.33 + (3333.33 * 0.5) = 4999.995 -> Math.Round(..., 2) = 5000.00 (banker's rounding to even)
            Assert.Equal(5000.00m, booking.UnitPrice);
            Assert.Equal(250.00m, booking.ServiceFee);
            Assert.Equal(630.00m, booking.TaxAmount);
            Assert.Equal(5880.00m, booking.TotalPrice);
        }

        [Theory]
        [InlineData(1, 1, 2, 4500, 225, 567, 5292)]
        [InlineData(3, 1, 2, 13500, 675, 1701, 15876)]
        [InlineData(2, 2, 4, 18000, 900, 2268, 21168)]
        [InlineData(4, 3, 5, 54000, 2700, 6804, 63504)]
        public async Task CreateBookingAsync_Hotel_ComputesServerSideTotalFromNightsRoomsAndRate(
            int nights,
            int rooms,
            int guests,
            decimal expectedBase,
            decimal expectedServiceFee,
            decimal expectedTax,
            decimal expectedTotal)
        {
            var start = new DateTime(2027, 5, 1);
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = start,
                EndDate = start.AddDays(nights),
                Adults = guests,
                GuestCount = guests,
                RoomsCount = rooms
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
            var booking = result.Booking!;
            Assert.Equal("Hotel", booking.ItemType);
            Assert.Equal(20, booking.HotelId);
            Assert.Equal(rooms, booking.RoomsCount);
            Assert.Equal(guests, booking.GuestCount);
            Assert.Equal(expectedBase, booking.UnitPrice);
            Assert.Equal(expectedServiceFee, booking.ServiceFee);
            Assert.Equal(expectedTax, booking.TaxAmount);
            Assert.Equal(expectedTotal, booking.TotalPrice);
        }

        [Fact]
        public async Task CreateBookingAsync_Hotel_AutoCalculatesRoomsWhenOmittedAndCeilsPartialDayDuration()
        {
            // 5 guests with MaxGuestsPerRoom = 2 => needs 3 rooms; 2.5 days => Ceiling = 3 nights
            // Base = 4500 * 3 nights * 3 rooms = 40500
            var dto = new CreateBookingDto
            {
                HotelId = 20, // Also tests legacy HotelId resolution without explicit ItemType
                StartDate = new DateTime(2027, 6, 1, 14, 0, 0),
                EndDate = new DateTime(2027, 6, 4, 2, 0, 0), // 2.5 days -> 3 nights
                Adults = 5,
                GuestCount = 5
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
            var booking = result.Booking!;
            Assert.Equal("Hotel", booking.ItemType);
            Assert.Equal(3, booking.RoomsCount);
            Assert.Equal(40500m, booking.UnitPrice);
            Assert.Equal(2025m, booking.ServiceFee);
            Assert.Equal(5103m, booking.TaxAmount);
            Assert.Equal(47628m, booking.TotalPrice);
        }

        [Fact]
        public async Task CreateBookingAsync_Vehicle_UsesPricePerDayWhenPositive()
        {
            // 3 days * 3200/day = 9600; 5% fee = 480; 12% tax on 10080 = 1209.60; total = 11289.60
            var dto = new CreateBookingDto
            {
                ItemType = "Vehicle",
                ItemId = 30,
                StartDate = new DateTime(2027, 7, 10),
                EndDate = new DateTime(2027, 7, 13),
                GuestCount = 5,
                Adults = 5
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
            var booking = result.Booking!;
            Assert.Equal("Vehicle", booking.ItemType);
            Assert.Equal(30, booking.VehicleId);
            Assert.Equal("Toyota Innova Crysta", booking.ItemName);
            Assert.Equal(9600m, booking.UnitPrice);
            Assert.Equal(480m, booking.ServiceFee);
            Assert.Equal(1209.60m, booking.TaxAmount);
            Assert.Equal(11289.60m, booking.TotalPrice);
        }

        [Fact]
        public async Task CreateBookingAsync_Vehicle_FallsBackToHourlyRateTimesEightWhenPricePerDayIsZero()
        {
            // RatePerHour = 250 -> dailyRate = 2000; 2 days -> base = 4000; fee = 200; tax = 504; total = 4704
            var dto = new CreateBookingDto
            {
                BookingType = "vehicle",
                VehicleId = 31,
                StartDate = new DateTime(2027, 7, 15),
                EndDate = new DateTime(2027, 7, 17),
                Adults = 2
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
            var booking = result.Booking!;
            Assert.Equal("Vehicle", booking.ItemType);
            Assert.Equal("USD", booking.Currency);
            Assert.Equal(4000m, booking.UnitPrice);
            Assert.Equal(200m, booking.ServiceFee);
            Assert.Equal(504m, booking.TaxAmount);
            Assert.Equal(4704m, booking.TotalPrice);
        }

        [Fact]
        public void CreateBookingDto_DoesNotExposeClientEditablePricingFields()
        {
            var propertyNames = typeof(CreateBookingDto).GetProperties().Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

            Assert.DoesNotContain("TotalPrice", propertyNames);
            Assert.DoesNotContain("UnitPrice", propertyNames);
            Assert.DoesNotContain("ServiceFee", propertyNames);
            Assert.DoesNotContain("TaxAmount", propertyNames);
            Assert.DoesNotContain("DiscountAmount", propertyNames);
        }

        // =====================================================================
        // INVALID DATE RANGES, QUANTITIES, CAPACITY & CONFLICTS
        // =====================================================================

        [Fact]
        public async Task CreateBookingAsync_EndDateEqualToStartDate_ReturnsBadRequest()
        {
            var date = new DateTime(2027, 8, 1);
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = date,
                EndDate = date,
                Adults = 2
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("EndDate must be after StartDate", result.ErrorMessage);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CreateBookingAsync_EndDateBeforeStartDate_ReturnsBadRequest()
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10,
                StartDate = new DateTime(2027, 8, 10),
                EndDate = new DateTime(2027, 8, 5),
                Adults = 2
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CreateBookingAsync_DefaultStartOrEndDate_ReturnsBadRequest()
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = default,
                EndDate = new DateTime(2027, 8, 5),
                Adults = 1
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Theory]
        [InlineData(0, 0, null, null)]
        [InlineData(-2, 0, null, null)]
        [InlineData(1, -1, null, null)]
        [InlineData(1, 0, 0, null)]
        [InlineData(1, 0, -3, null)]
        [InlineData(1, 0, 2, 0)]
        [InlineData(1, 0, 2, -1)]
        public async Task CreateBookingAsync_InvalidQuantities_ReturnsBadRequest(
            int adults,
            int children,
            int? guestCount,
            int? roomsCount)
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 9, 1),
                EndDate = new DateTime(2027, 9, 3),
                Adults = adults,
                Children = children,
                GuestCount = guestCount,
                RoomsCount = roomsCount
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Theory]
        [InlineData("Flight", 1)]
        [InlineData("", 1)]
        [InlineData("Hotel", 0)]
        [InlineData("Package", -5)]
        public async Task CreateBookingAsync_InvalidItemTypeOrId_ReturnsBadRequest(string itemType, int itemId)
        {
            var dto = new CreateBookingDto
            {
                ItemType = itemType,
                ItemId = itemId,
                StartDate = new DateTime(2027, 9, 1),
                EndDate = new DateTime(2027, 9, 4),
                Adults = 1
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CreateBookingAsync_InactiveOrMissingCustomer_ReturnsNotFound()
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10,
                StartDate = new DateTime(2027, 9, 1),
                EndDate = new DateTime(2027, 9, 5),
                Adults = 1
            };

            var inactiveResult = await _service.CreateBookingAsync(3, dto);
            var missingResult = await _service.CreateBookingAsync(999, dto);

            Assert.Equal(StatusCodes.Status404NotFound, inactiveResult.StatusCode);
            Assert.Equal(StatusCodes.Status404NotFound, missingResult.StatusCode);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CreateBookingAsync_Package_GuestCountExceedsMaxGuests_ReturnsBadRequest()
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10, // MaxGuests = 6, AvailableSeats = 5
                StartDate = new DateTime(2027, 9, 10),
                EndDate = new DateTime(2027, 9, 14),
                Adults = 7
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("Guest count must be between", result.ErrorMessage);
        }

        [Fact]
        public async Task CreateBookingAsync_Package_GuestCountExceedsAvailableSeats_ReturnsConflict()
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10, // MaxGuests = 6, AvailableSeats = 5
                StartDate = new DateTime(2027, 9, 10),
                EndDate = new DateTime(2027, 9, 14),
                Adults = 6
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status409Conflict, result.StatusCode);
            Assert.Contains("seat(s) available", result.ErrorMessage);
        }

        [Fact]
        public async Task CreateBookingAsync_Hotel_GuestsExceedRoomCapacity_ReturnsBadRequest()
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20, // MaxGuestsPerRoom = 2
                StartDate = new DateTime(2027, 10, 1),
                EndDate = new DateTime(2027, 10, 3),
                Adults = 3,
                GuestCount = 3,
                RoomsCount = 1
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("exceed capacity", result.ErrorMessage);
        }

        [Fact]
        public async Task CreateBookingAsync_Hotel_InsufficientRemainingRoomsForOverlappingDates_ReturnsConflict()
        {
            // Hotel 20 has 3 available rooms; seed 2 confirmed rooms overlapping Oct 10-15
            _bookings.Seed(new Booking
            {
                BookingId = 100,
                BookingReference = "TRV-EXISTING-1",
                CustomerId = 2,
                ItemType = "Hotel",
                ItemId = 20,
                HotelId = 20,
                StartDate = new DateTime(2027, 10, 10),
                EndDate = new DateTime(2027, 10, 15),
                RoomsCount = 2,
                Status = "Confirmed"
            });

            var conflictDto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 10, 12),
                EndDate = new DateTime(2027, 10, 16),
                Adults = 4,
                RoomsCount = 2 // Only 1 room left during overlap
            };

            var conflictResult = await _service.CreateBookingAsync(1, conflictDto);
            Assert.Equal(StatusCodes.Status409Conflict, conflictResult.StatusCode);

            // Non-overlapping checkout/checkin boundary (Oct 15-17) should have all 3 rooms available
            var nonOverlappingDto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 10, 15),
                EndDate = new DateTime(2027, 10, 17),
                Adults = 4,
                RoomsCount = 2
            };

            var successResult = await _service.CreateBookingAsync(1, nonOverlappingDto);
            Assert.Equal(StatusCodes.Status201Created, successResult.StatusCode);
        }

        [Fact]
        public async Task CreateBookingAsync_Vehicle_ExceedsSeatingCapacity_ReturnsBadRequest()
        {
            var dto = new CreateBookingDto
            {
                ItemType = "Vehicle",
                ItemId = 30, // SeatingCapacity = 7
                StartDate = new DateTime(2027, 11, 1),
                EndDate = new DateTime(2027, 11, 3),
                Adults = 8,
                GuestCount = 8
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("seating capacity", result.ErrorMessage);
        }

        [Fact]
        public async Task CreateBookingAsync_Vehicle_OverlappingReservation_ReturnsConflictUnlessCancelled()
        {
            var existingBooking = new Booking
            {
                BookingId = 200,
                BookingReference = "TRV-VEH-1",
                CustomerId = 2,
                ItemType = "Vehicle",
                ItemId = 30,
                VehicleId = 30,
                StartDate = new DateTime(2027, 11, 10),
                EndDate = new DateTime(2027, 11, 14),
                Status = "Confirmed"
            };
            _bookings.Seed(existingBooking);

            var overlapDto = new CreateBookingDto
            {
                ItemType = "Vehicle",
                ItemId = 30,
                StartDate = new DateTime(2027, 11, 12),
                EndDate = new DateTime(2027, 11, 15),
                Adults = 4
            };

            var conflict = await _service.CreateBookingAsync(1, overlapDto);
            Assert.Equal(StatusCodes.Status409Conflict, conflict.StatusCode);

            // Once existing booking is cancelled, the vehicle can be booked again
            existingBooking.Status = "Cancelled";
            var afterCancel = await _service.CreateBookingAsync(1, overlapDto);
            Assert.Equal(StatusCodes.Status201Created, afterCancel.StatusCode);
        }

        // =====================================================================
        // OWNERSHIP, LISTING & CANCELLATION RULES
        // =====================================================================

        [Fact]
        public async Task CancelBookingAsync_OwnerCancelsOwnConfirmedBooking_Succeeds()
        {
            _bookings.Seed(new Booking
            {
                BookingId = 50,
                BookingReference = "TRV-OWN-50",
                CustomerId = 1,
                ItemType = "Hotel",
                ItemId = 20,
                HotelId = 20,
                StartDate = new DateTime(2027, 12, 1),
                EndDate = new DateTime(2027, 12, 3),
                Status = "Confirmed"
            });

            var result = await _service.CancelBookingAsync(bookingId: 50, callerCustomerId: 1, isAdmin: false);

            Assert.True(result.Succeeded);
            Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
            Assert.NotNull(result.Booking);
            Assert.Equal("Cancelled", result.Booking!.Status);
            Assert.NotNull(result.Booking.UpdatedAt);
            Assert.Equal(1, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CancelBookingAsync_DifferentCustomer_ReturnsForbiddenAndDoesNotMutate()
        {
            var booking = new Booking
            {
                BookingId = 51,
                BookingReference = "TRV-OWN-51",
                CustomerId = 1,
                ItemType = "Package",
                ItemId = 10,
                PackageId = 10,
                StartDate = new DateTime(2027, 12, 1),
                EndDate = new DateTime(2027, 12, 4),
                Status = "Confirmed"
            };
            _bookings.Seed(booking);

            var result = await _service.CancelBookingAsync(bookingId: 51, callerCustomerId: 2, isAdmin: false);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
            Assert.Equal("Confirmed", booking.Status);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CancelBookingAsync_MissingCallerIdentityAndNotAdmin_ReturnsForbidden()
        {
            var booking = new Booking
            {
                BookingId = 52,
                BookingReference = "TRV-OWN-52",
                CustomerId = 1,
                ItemType = "Hotel",
                ItemId = 20,
                HotelId = 20,
                StartDate = new DateTime(2027, 12, 1),
                EndDate = new DateTime(2027, 12, 2),
                Status = "Confirmed"
            };
            _bookings.Seed(booking);

            var result = await _service.CancelBookingAsync(bookingId: 52, callerCustomerId: null, isAdmin: false);

            Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
            Assert.Equal("Confirmed", booking.Status);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CancelBookingAsync_AdminCanCancelAnyCustomersBooking()
        {
            var booking = new Booking
            {
                BookingId = 53,
                BookingReference = "TRV-OWN-53",
                CustomerId = 1,
                ItemType = "Vehicle",
                ItemId = 30,
                VehicleId = 30,
                StartDate = new DateTime(2027, 12, 1),
                EndDate = new DateTime(2027, 12, 2),
                Status = "Confirmed"
            };
            _bookings.Seed(booking);

            var result = await _service.CancelBookingAsync(bookingId: 53, callerCustomerId: null, isAdmin: true);

            Assert.True(result.Succeeded);
            Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
            Assert.Equal("Cancelled", booking.Status);
            Assert.Equal(1, _bookings.SaveChangesCallCount);
        }

        [Theory]
        [InlineData("Cancelled")]
        [InlineData("Completed")]
        public async Task CancelBookingAsync_AlreadyCancelledOrCompleted_ReturnsBadRequest(string initialStatus)
        {
            _bookings.Seed(new Booking
            {
                BookingId = 54,
                BookingReference = "TRV-STATE-54",
                CustomerId = 1,
                ItemType = "Hotel",
                ItemId = 20,
                HotelId = 20,
                StartDate = new DateTime(2027, 12, 1),
                EndDate = new DateTime(2027, 12, 2),
                Status = initialStatus
            });

            var result = await _service.CancelBookingAsync(bookingId: 54, callerCustomerId: 1, isAdmin: false);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task GetCustomerBookingsAsync_ReturnsOnlyRequestedCustomersBookingsAndSupportsFilters()
        {
            _bookings.Seed(
                new Booking
                {
                    BookingId = 60,
                    BookingReference = "TRV-A-1",
                    CustomerId = 1,
                    ItemType = "Hotel",
                    ItemId = 20,
                    Status = "Confirmed",
                    CreatedAt = new DateTime(2027, 1, 2)
                },
                new Booking
                {
                    BookingId = 61,
                    BookingReference = "TRV-A-2",
                    CustomerId = 1,
                    ItemType = "Package",
                    ItemId = 10,
                    Status = "Cancelled",
                    CreatedAt = new DateTime(2027, 1, 1)
                },
                new Booking
                {
                    BookingId = 62,
                    BookingReference = "TRV-B-1",
                    CustomerId = 2,
                    ItemType = "Hotel",
                    ItemId = 20,
                    Status = "Confirmed",
                    CreatedAt = new DateTime(2027, 1, 3)
                });

            var aliceAll = await _service.GetCustomerBookingsAsync(1);
            Assert.Equal(2, aliceAll.Count);
            Assert.All(aliceAll, b => Assert.Equal(1, b.CustomerId));

            var aliceConfirmedHotels = await _service.GetCustomerBookingsAsync(1, status: "confirmed", itemType: "hotel");
            var match = Assert.Single(aliceConfirmedHotels);
            Assert.Equal(60, match.BookingId);
        }

        // =====================================================================
        // DATE BOUNDS, OVERLAP & INVENTORY RESTORE ON CANCELLATION
        // =====================================================================

        [Fact]
        public async Task CreateBookingAsync_PastStartDate_ReturnsBadRequest()
        {
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = yesterday,
                EndDate = yesterday.AddDays(2),
                Adults = 2
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("in the past", result.ErrorMessage);
            Assert.Equal(0, _bookings.SaveChangesCallCount);
        }

        [Fact]
        public async Task CreateBookingAsync_DurationExceeds365Days_ReturnsBadRequest()
        {
            var start = DateTime.UtcNow.Date.AddDays(5);
            var dto = new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = start,
                EndDate = start.AddDays(400),
                Adults = 2
            };

            var result = await _service.CreateBookingAsync(1, dto);

            Assert.False(result.Succeeded);
            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("365 days", result.ErrorMessage);
        }

        [Fact]
        public async Task CreateBookingAsync_PackageOutsideAvailabilityWindow_ReturnsBadRequest()
        {
            _packages.Seed(new Package
            {
                PackageId = 18,
                PackageName = "Seasonal Ladakh Expedition",
                Destination = "Ladakh",
                PackageType = "Domestic",
                Descriptions = "Summer window only",
                PlacesToVisit = "Pangong Lake",
                NumberOfDays = 5,
                NumberOfNights = 4,
                Price = 25000m,
                MinGuests = 1,
                MaxGuests = 6,
                AvailableSeats = 10,
                AvailableFrom = new DateTime(2027, 5, 1),
                AvailableTo = new DateTime(2027, 9, 30),
                IsActive = true,
                IsAvailable = true
            });

            var tooEarly = await _service.CreateBookingAsync(1, new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 18,
                StartDate = new DateTime(2027, 4, 15),
                EndDate = new DateTime(2027, 4, 20),
                Adults = 2
            });

            var tooLate = await _service.CreateBookingAsync(1, new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 18,
                StartDate = new DateTime(2027, 9, 28),
                EndDate = new DateTime(2027, 10, 3),
                Adults = 2
            });

            Assert.Equal(StatusCodes.Status400BadRequest, tooEarly.StatusCode);
            Assert.Contains("2027-05-01", tooEarly.ErrorMessage);
            Assert.Equal(StatusCodes.Status400BadRequest, tooLate.StatusCode);
            Assert.Contains("2027-09-30", tooLate.ErrorMessage);
        }

        [Fact]
        public async Task PackageBooking_DecrementsSeats_BlocksDuplicateOverlap_AndRestoresSeatsOnCancel()
        {
            // Package 10 starts with AvailableSeats = 5
            var package = await _packages.GetByIdAsync(10);
            Assert.NotNull(package);
            Assert.Equal(5, package!.AvailableSeats);

            var first = await _service.CreateBookingAsync(1, new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10,
                StartDate = new DateTime(2027, 6, 10),
                EndDate = new DateTime(2027, 6, 14),
                Adults = 3
            });

            Assert.Equal(StatusCodes.Status201Created, first.StatusCode);
            Assert.Equal(2, package.AvailableSeats); // 5 - 3 = 2 seats left

            // Same customer overlapping dates is blocked (409 Conflict)
            var duplicateOverlap = await _service.CreateBookingAsync(1, new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10,
                StartDate = new DateTime(2027, 6, 12),
                EndDate = new DateTime(2027, 6, 16),
                Adults = 1
            });
            Assert.Equal(StatusCodes.Status409Conflict, duplicateOverlap.StatusCode);
            Assert.Equal(2, package.AvailableSeats);

            // Another customer asking for 3 seats fails (only 2 left)
            var insufficientSeats = await _service.CreateBookingAsync(2, new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10,
                StartDate = new DateTime(2027, 6, 10),
                EndDate = new DateTime(2027, 6, 14),
                Adults = 3
            });
            Assert.Equal(StatusCodes.Status409Conflict, insufficientSeats.StatusCode);

            // Cancelling customer 1's booking restores all 3 seats back to 5
            var cancelResult = await _service.CancelBookingAsync(first.Booking!.BookingId, callerCustomerId: 1, isAdmin: false);
            Assert.Equal(StatusCodes.Status200OK, cancelResult.StatusCode);
            Assert.Equal(5, package.AvailableSeats);

            // Now customer 2 can successfully book 3 seats on those same dates
            var afterRestore = await _service.CreateBookingAsync(2, new CreateBookingDto
            {
                ItemType = "Package",
                ItemId = 10,
                StartDate = new DateTime(2027, 6, 10),
                EndDate = new DateTime(2027, 6, 14),
                Adults = 3
            });
            Assert.Equal(StatusCodes.Status201Created, afterRestore.StatusCode);
            Assert.Equal(2, package.AvailableSeats);
        }

        [Fact]
        public async Task HotelAndVehicleCancellation_RestoresOverlappingDateCapacityImmediately()
        {
            // Hotel 20 has 3 rooms; customer 1 reserves all 3 rooms
            var hotelBooking = await _service.CreateBookingAsync(1, new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 11, 20),
                EndDate = new DateTime(2027, 11, 23),
                Adults = 6,
                RoomsCount = 3
            });
            Assert.Equal(StatusCodes.Status201Created, hotelBooking.StatusCode);

            // Customer 2 cannot book 1 room during overlap
            var blockedHotel = await _service.CreateBookingAsync(2, new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 11, 21),
                EndDate = new DateTime(2027, 11, 22),
                Adults = 2,
                RoomsCount = 1
            });
            Assert.Equal(StatusCodes.Status409Conflict, blockedHotel.StatusCode);

            // Cancel customer 1's hotel booking via CancelBookingAsync -> capacity restored!
            var cancelHotel = await _service.CancelBookingAsync(hotelBooking.Booking!.BookingId, callerCustomerId: 1, isAdmin: false);
            Assert.Equal(StatusCodes.Status200OK, cancelHotel.StatusCode);

            var rebookedHotel = await _service.CreateBookingAsync(2, new CreateBookingDto
            {
                ItemType = "Hotel",
                ItemId = 20,
                StartDate = new DateTime(2027, 11, 21),
                EndDate = new DateTime(2027, 11, 22),
                Adults = 2,
                RoomsCount = 1
            });
            Assert.Equal(StatusCodes.Status201Created, rebookedHotel.StatusCode);

            // Vehicle 30: customer 1 reserves it, customer 2 is blocked, cancel restores availability
            var vehicleBooking = await _service.CreateBookingAsync(1, new CreateBookingDto
            {
                ItemType = "Vehicle",
                ItemId = 30,
                StartDate = new DateTime(2027, 11, 20),
                EndDate = new DateTime(2027, 11, 23),
                Adults = 4
            });
            Assert.Equal(StatusCodes.Status201Created, vehicleBooking.StatusCode);

            var blockedVehicle = await _service.CreateBookingAsync(2, new CreateBookingDto
            {
                ItemType = "Vehicle",
                ItemId = 30,
                StartDate = new DateTime(2027, 11, 21),
                EndDate = new DateTime(2027, 11, 24),
                Adults = 2
            });
            Assert.Equal(StatusCodes.Status409Conflict, blockedVehicle.StatusCode);

            var cancelVehicle = await _service.CancelBookingAsync(vehicleBooking.Booking!.BookingId, callerCustomerId: 1, isAdmin: false);
            Assert.Equal(StatusCodes.Status200OK, cancelVehicle.StatusCode);

            var rebookedVehicle = await _service.CreateBookingAsync(2, new CreateBookingDto
            {
                ItemType = "Vehicle",
                ItemId = 30,
                StartDate = new DateTime(2027, 11, 21),
                EndDate = new DateTime(2027, 11, 24),
                Adults = 2
            });
            Assert.Equal(StatusCodes.Status201Created, rebookedVehicle.StatusCode);
        }
    }
}
