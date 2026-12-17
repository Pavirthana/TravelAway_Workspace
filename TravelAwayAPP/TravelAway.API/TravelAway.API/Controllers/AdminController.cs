using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;
using TravelAway.API.Services;

namespace TravelAway.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private static readonly HashSet<string> AllowedBookingStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Pending",
            "Confirmed",
            "Cancelled",
            "Completed"
        };

        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IContactRepository _contactRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IConfiguration _configuration;

        public AdminController(
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository,
            IPackageRepository packageRepository,
            ICustomerRepository customerRepository,
            IBookingRepository bookingRepository,
            IContactRepository contactRepository,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService,
            IConfiguration configuration)
        {
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
            _packageRepository = packageRepository;
            _customerRepository = customerRepository;
            _bookingRepository = bookingRepository;
            _contactRepository = contactRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
        }

        // ====================================================================
        // ADMIN AUTHENTICATION (BCrypt Hash Verification + Short-Lived JWT)
        // ====================================================================

        // POST: /api/Admin/login
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public ActionResult<AuthResponseDto> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var expectedEmail = _configuration["AdminAuth:Email"];
            var expectedPasswordHash = _configuration["AdminAuth:PasswordHash"];

            if (string.IsNullOrWhiteSpace(expectedEmail) || string.IsNullOrWhiteSpace(expectedPasswordHash))
            {
                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    new { message = "Admin credentials are not configured. Set AdminAuth:Email and AdminAuth:PasswordHash via User Secrets or environment variables." });
            }

            var emailMatches = string.Equals(loginDto.Email.Trim(), expectedEmail.Trim(), StringComparison.OrdinalIgnoreCase);
            var passwordMatches = _passwordService.VerifyPassword(loginDto.Password, expectedPasswordHash);

            if (!emailMatches || !passwordMatches)
            {
                return Unauthorized(new { message = "Invalid admin credentials." });
            }

            var normalizedEmail = expectedEmail.Trim().ToLowerInvariant();
            var tokenResult = _jwtTokenService.GenerateToken(
                subjectId: "admin",
                email: normalizedEmail,
                fullName: "Administrator",
                role: "Admin");

            return Ok(new AuthResponseDto
            {
                Authenticated = true,
                CustomerId = null,
                FirstName = "TravelAway",
                LastName = "Administrator",
                FullName = "Administrator",
                Email = normalizedEmail,
                Role = "Admin",
                TokenType = "Bearer",
                Token = tokenResult.Token,
                ExpiresAt = tokenResult.ExpiresAtUtc
            });
        }

        // ====================================================================
        // HOTELS (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/hotels
        [HttpGet("hotels")]
        [ProducesResponseType(typeof(PagedResultDto<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<HotelDto>>> SearchHotels(
            [FromQuery] HotelFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return BadRequest(new { message = "MinPrice cannot be greater than MaxPrice." });
            }

            if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue && filter.CheckOutDate <= filter.CheckInDate)
            {
                return BadRequest(new { message = "CheckOutDate must be after CheckInDate." });
            }

            var paged = await _hotelRepository.SearchAsync(filter, cancellationToken);
            return Ok(new PagedResultDto<HotelDto>
            {
                Items = paged.Items.Select(MapHotel).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        // Legacy-compatible GET: /api/Admin/GetAllHotel
        [HttpGet("GetAllHotel")]
        [ProducesResponseType(typeof(IReadOnlyList<HotelDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<HotelDto>>> GetAllHotel(
            [FromQuery] string? city = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? minRating = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            var paged = await _hotelRepository.SearchAsync(new HotelFilterDto
            {
                City = city,
                SearchTerm = searchTerm,
                MinRating = minRating,
                MaxPrice = maxPrice,
                OnlyAvailable = null,
                SortBy = sortBy,
                SortDescending = sortDescending,
                Page = 1,
                PageSize = 100
            }, cancellationToken);

            return Ok(paged.Items.Select(MapHotel).ToList());
        }

        // GET: /api/Admin/hotels/1
        [HttpGet("hotels/{id:int}")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HotelDto>> GetHotelById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Hotel ID must be a positive integer." });
            }

            var hotel = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (hotel == null)
            {
                return NotFound(new { message = $"Hotel with ID {id} was not found." });
            }

            return Ok(MapHotel(hotel));
        }

        // POST: /api/Admin/hotels
        [HttpPost("hotels")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public Task<ActionResult<HotelDto>> CreateHotel(
            [FromBody] CreateHotelDto dto,
            CancellationToken cancellationToken) =>
            CreateHotelCoreAsync(dto, cancellationToken);

        // Legacy-compatible POST: /api/Admin/AddHotel
        [HttpPost("AddHotel")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public Task<ActionResult<HotelDto>> AddHotel(
            [FromBody] CreateHotelDto dto,
            CancellationToken cancellationToken) =>
            CreateHotelCoreAsync(dto, cancellationToken);

        // PUT: /api/Admin/hotels/1
        [HttpPut("hotels/{id:int}")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HotelDto>> UpdateHotel(
            int id,
            [FromBody] CreateHotelDto dto,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Hotel ID must be a positive integer." });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var existing = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Hotel with ID {id} was not found." });
            }

            existing.HotelName = dto.HotelName.Trim();
            existing.City = dto.City.Trim();
            existing.Country = dto.Country?.Trim();
            existing.Address = dto.Address?.Trim();
            existing.Description = dto.Description?.Trim();
            existing.Rating = dto.Rating;
            existing.Price = dto.PricePerNight ?? dto.Price;
            existing.Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant();
            existing.Amenities = dto.Amenities?.Trim();
            existing.ContactNumber = dto.ContactNumber?.Trim();
            existing.ImageUrl = dto.ImageUrl?.Trim();
            existing.MaxGuestsPerRoom = dto.MaxGuestsPerRoom;
            existing.AvailableRooms = dto.AvailableRooms;
            existing.IsAvailable = dto.IsAvailable;

            _hotelRepository.Update(existing);
            await _hotelRepository.SaveChangesAsync(cancellationToken);

            return Ok(MapHotel(existing));
        }

        // DELETE: /api/Admin/hotels/1
        [HttpDelete("hotels/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteHotel(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Hotel ID must be a positive integer." });
            }

            var existing = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Hotel with ID {id} was not found." });
            }

            _hotelRepository.Delete(existing);
            await _hotelRepository.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // ====================================================================
        // VEHICLES (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/vehicles
        [HttpGet("vehicles")]
        [ProducesResponseType(typeof(PagedResultDto<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<VehicleDto>>> SearchVehicles(
            [FromQuery] VehicleFilterDto filter,
            CancellationToken cancellationToken)
        {
            var effectiveMaxPrice = filter.MaxPrice ?? filter.MaxPricePerDay;
            if (filter.MinPrice.HasValue && effectiveMaxPrice.HasValue && filter.MinPrice > effectiveMaxPrice)
            {
                return BadRequest(new { message = "MinPrice cannot be greater than MaxPrice." });
            }

            if (filter.PickupDate.HasValue && filter.ReturnDate.HasValue && filter.ReturnDate <= filter.PickupDate)
            {
                return BadRequest(new { message = "ReturnDate must be after PickupDate." });
            }

            var paged = await _vehicleRepository.SearchAsync(filter, cancellationToken);
            return Ok(new PagedResultDto<VehicleDto>
            {
                Items = paged.Items.Select(MapVehicle).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        // Legacy-compatible GET: /api/Admin/GetAllVehicles
        [HttpGet("GetAllVehicles")]
        [ProducesResponseType(typeof(IReadOnlyList<VehicleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<VehicleDto>>> GetAllVehicles(
            [FromQuery] string? vehicleType = null,
            [FromQuery] string? city = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? minSeats = null,
            [FromQuery] bool? onlyAvailable = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            var paged = await _vehicleRepository.SearchAsync(new VehicleFilterDto
            {
                VehicleType = vehicleType,
                City = city,
                SearchTerm = searchTerm,
                MinSeats = minSeats,
                OnlyAvailable = onlyAvailable,
                SortBy = sortBy,
                SortDescending = sortDescending,
                Page = 1,
                PageSize = 100
            }, cancellationToken);

            return Ok(paged.Items.Select(MapVehicle).ToList());
        }

        // GET: /api/Admin/vehicles/1
        [HttpGet("vehicles/{id:int}")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleDto>> GetVehicleById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Vehicle ID must be a positive integer." });
            }

            var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (vehicle == null)
            {
                return NotFound(new { message = $"Vehicle with ID {id} was not found." });
            }

            return Ok(MapVehicle(vehicle));
        }

        // POST: /api/Admin/vehicles
        [HttpPost("vehicles")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public Task<ActionResult<VehicleDto>> CreateVehicle(
            [FromBody] CreateVehicleDto dto,
            CancellationToken cancellationToken) =>
            CreateVehicleCoreAsync(dto, cancellationToken);

        // Legacy-compatible POST: /api/Admin/AddVehicle
        [HttpPost("AddVehicle")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public Task<ActionResult<VehicleDto>> AddVehicle(
            [FromBody] CreateVehicleDto dto,
            CancellationToken cancellationToken) =>
            CreateVehicleCoreAsync(dto, cancellationToken);

        // PUT: /api/Admin/vehicles/1
        [HttpPut("vehicles/{id:int}")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleDto>> UpdateVehicle(
            int id,
            [FromBody] CreateVehicleDto dto,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Vehicle ID must be a positive integer." });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var existing = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Vehicle with ID {id} was not found." });
            }

            existing.VehicleName = dto.VehicleName.Trim();
            existing.VehicleType = dto.VehicleType.Trim();
            existing.RatePerHour = dto.RatePerHour;
            existing.RatePerKm = dto.RatePerKm;
            existing.PricePerDay = dto.PricePerDay > 0 ? dto.PricePerDay : dto.RatePerHour * 8m;
            existing.Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant();
            existing.SeatingCapacity = dto.AvailableSeats ?? dto.SeatingCapacity;
            existing.Rating = dto.Rating;
            existing.City = dto.City?.Trim();
            existing.FuelType = dto.FuelType?.Trim();
            existing.Transmission = dto.Transmission?.Trim();
            existing.DriverIncluded = dto.DriverIncluded;
            existing.ImageUrl = dto.ImageUrl?.Trim();
            existing.IsAvailable = dto.IsAvailable;

            _vehicleRepository.Update(existing);
            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return Ok(MapVehicle(existing));
        }

        // DELETE: /api/Admin/vehicles/1
        [HttpDelete("vehicles/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteVehicle(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Vehicle ID must be a positive integer." });
            }

            var existing = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Vehicle with ID {id} was not found." });
            }

            _vehicleRepository.Delete(existing);
            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // ====================================================================
        // PACKAGES (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/packages
        [HttpGet("packages")]
        [ProducesResponseType(typeof(PagedResultDto<PackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<PackageDto>>> SearchPackages(
            [FromQuery] PackageFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return BadRequest(new { message = "MinPrice cannot be greater than MaxPrice." });
            }

            var paged = await _packageRepository.SearchAsync(filter, cancellationToken);
            return Ok(new PagedResultDto<PackageDto>
            {
                Items = paged.Items.Select(MapPackage).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        // GET: /api/Admin/packages/1
        [HttpGet("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> GetPackageById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Package ID must be a positive integer." });
            }

            var package = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (package == null)
            {
                return NotFound(new { message = $"Package with ID {id} was not found." });
            }

            return Ok(MapPackage(package));
        }

        // POST: /api/Admin/packages
        [HttpPost("packages")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PackageDto>> CreatePackage(
            [FromBody] CreatePackageDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (dto.MinGuests > dto.MaxGuests)
            {
                return BadRequest(new { message = "MinGuests cannot be greater than MaxGuests." });
            }

            if (dto.AvailableFrom.HasValue && dto.AvailableTo.HasValue && dto.AvailableTo <= dto.AvailableFrom)
            {
                return BadRequest(new { message = "AvailableTo must be after AvailableFrom." });
            }

            var package = new Package
            {
                PackageName = dto.PackageName.Trim(),
                ImageSrc = (dto.ImageUrl ?? dto.ImageSrc)?.Trim(),
                CategoryId = dto.CategoryId,
                Descriptions = dto.Descriptions.Trim(),
                PlacesToVisit = dto.PlacesToVisit.Trim(),
                Destination = string.IsNullOrWhiteSpace(dto.Destination) ? dto.PlacesToVisit.Trim() : dto.Destination.Trim(),
                City = dto.City?.Trim(),
                Country = dto.Country?.Trim(),
                NumberOfDays = dto.NumberOfDays,
                NumberOfNights = dto.NumberOfNights,
                Price = dto.PricePerPerson ?? dto.Price,
                Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant(),
                PackageType = dto.PackageType.Trim(),
                Accommodation = string.IsNullOrWhiteSpace(dto.Accommodation) ? "Available" : dto.Accommodation.Trim(),
                AvailableFrom = dto.AvailableFrom,
                AvailableTo = dto.AvailableTo,
                MinGuests = dto.MinGuests,
                MaxGuests = dto.MaxGuests,
                AvailableSeats = dto.AvailableSeats,
                Rating = dto.Rating,
                IsFeatured = dto.IsFeatured,
                IsAvailable = dto.IsAvailable,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _packageRepository.AddAsync(package, cancellationToken);
            await _packageRepository.SaveChangesAsync(cancellationToken);

            var response = MapPackage(package);
            return CreatedAtAction(nameof(GetPackageById), new { id = package.PackageId }, response);
        }

        // PUT: /api/Admin/packages/1
        [HttpPut("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> UpdatePackage(
            int id,
            [FromBody] CreatePackageDto dto,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Package ID must be a positive integer." });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (dto.MinGuests > dto.MaxGuests)
            {
                return BadRequest(new { message = "MinGuests cannot be greater than MaxGuests." });
            }

            if (dto.AvailableFrom.HasValue && dto.AvailableTo.HasValue && dto.AvailableTo <= dto.AvailableFrom)
            {
                return BadRequest(new { message = "AvailableTo must be after AvailableFrom." });
            }

            var existing = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Package with ID {id} was not found." });
            }

            existing.PackageName = dto.PackageName.Trim();
            existing.ImageSrc = (dto.ImageUrl ?? dto.ImageSrc)?.Trim();
            existing.CategoryId = dto.CategoryId;
            existing.Descriptions = dto.Descriptions.Trim();
            existing.PlacesToVisit = dto.PlacesToVisit.Trim();
            existing.Destination = string.IsNullOrWhiteSpace(dto.Destination) ? dto.PlacesToVisit.Trim() : dto.Destination.Trim();
            existing.City = dto.City?.Trim();
            existing.Country = dto.Country?.Trim();
            existing.NumberOfDays = dto.NumberOfDays;
            existing.NumberOfNights = dto.NumberOfNights;
            existing.Price = dto.PricePerPerson ?? dto.Price;
            existing.Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant();
            existing.PackageType = dto.PackageType.Trim();
            existing.Accommodation = string.IsNullOrWhiteSpace(dto.Accommodation) ? "Available" : dto.Accommodation.Trim();
            existing.AvailableFrom = dto.AvailableFrom;
            existing.AvailableTo = dto.AvailableTo;
            existing.MinGuests = dto.MinGuests;
            existing.MaxGuests = dto.MaxGuests;
            existing.AvailableSeats = dto.AvailableSeats;
            existing.Rating = dto.Rating;
            existing.IsFeatured = dto.IsFeatured;
            existing.IsAvailable = dto.IsAvailable;

            _packageRepository.Update(existing);
            await _packageRepository.SaveChangesAsync(cancellationToken);

            return Ok(MapPackage(existing));
        }

        // DELETE: /api/Admin/packages/1
        [HttpDelete("packages/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePackage(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Package ID must be a positive integer." });
            }

            var existing = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Package with ID {id} was not found." });
            }

            _packageRepository.Delete(existing);
            await _packageRepository.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // ====================================================================
        // CUSTOMERS, BOOKINGS & CONTACTS (Protected: Admin Role Only)
        // ====================================================================

        // GET: /api/Admin/customers?searchTerm=...
        [HttpGet("customers")]
        [ProducesResponseType(typeof(IReadOnlyList<CustomerProfileDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<CustomerProfileDto>>> GetCustomers(
            [FromQuery] string? searchTerm = null,
            CancellationToken cancellationToken = default)
        {
            var customers = await _customerRepository.SearchAsync(searchTerm, cancellationToken);
            return Ok(customers.Select(MapCustomerProfile).ToList());
        }

        // GET: /api/Admin/bookings
        [HttpGet("bookings")]
        [ProducesResponseType(typeof(PagedResultDto<BookingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<BookingDto>>> SearchBookings(
            [FromQuery] BookingFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.ToDate < filter.FromDate)
            {
                return BadRequest(new { message = "ToDate cannot be earlier than FromDate." });
            }

            if (filter.MinTotalPrice.HasValue && filter.MaxTotalPrice.HasValue && filter.MinTotalPrice > filter.MaxTotalPrice)
            {
                return BadRequest(new { message = "MinTotalPrice cannot be greater than MaxTotalPrice." });
            }

            var paged = await _bookingRepository.SearchAsync(filter, cancellationToken);
            return Ok(new PagedResultDto<BookingDto>
            {
                Items = paged.Items.Select(MapBooking).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        // PATCH: /api/Admin/bookings/5/status
        [HttpPatch("bookings/{id:int}/status")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> UpdateBookingStatus(
            int id,
            [FromBody] UpdateBookingStatusDto dto,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Booking ID must be a positive integer." });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (!AllowedBookingStatuses.Contains(dto.Status))
            {
                return BadRequest(new { message = "Status must be one of: Pending, Confirmed, Cancelled, Completed." });
            }

            var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
            if (booking == null)
            {
                return NotFound(new { message = $"Booking with ID {id} was not found." });
            }

            booking.Status = dto.Status.Trim();
            booking.UpdatedAt = DateTime.UtcNow;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync(cancellationToken);

            return Ok(MapBooking(booking));
        }

        // GET: /api/Admin/contacts?status=New
        [HttpGet("contacts")]
        [ProducesResponseType(typeof(IReadOnlyList<ContactDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ContactDto>>> GetContacts(
            [FromQuery] string? status = null,
            CancellationToken cancellationToken = default)
        {
            var contacts = await _contactRepository.GetByStatusAsync(status ?? string.Empty, cancellationToken);
            return Ok(contacts.Select(MapContact).ToList());
        }

        // PATCH: /api/Admin/contacts/5/resolve
        [HttpPatch("contacts/{id:int}/resolve")]
        [ProducesResponseType(typeof(ContactDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ContactDto>> ResolveContact(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Contact ID must be a positive integer." });
            }

            var contact = await _contactRepository.GetByIdAsync(id, cancellationToken);
            if (contact == null)
            {
                return NotFound(new { message = $"Contact inquiry with ID {id} was not found." });
            }

            contact.Status = "Resolved";
            contact.ResolvedAt = DateTime.UtcNow;

            _contactRepository.Update(contact);
            await _contactRepository.SaveChangesAsync(cancellationToken);

            return Ok(MapContact(contact));
        }

        // ====================================================================
        // HELPERS & SAFE MAPPERS
        // ====================================================================

        private async Task<ActionResult<HotelDto>> CreateHotelCoreAsync(
            CreateHotelDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var hotel = new Hotel
            {
                HotelName = dto.HotelName.Trim(),
                City = dto.City.Trim(),
                Country = dto.Country?.Trim(),
                Address = dto.Address?.Trim(),
                Description = dto.Description?.Trim(),
                Rating = dto.Rating,
                Price = dto.PricePerNight ?? dto.Price,
                Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant(),
                Amenities = dto.Amenities?.Trim(),
                ContactNumber = dto.ContactNumber?.Trim(),
                ImageUrl = dto.ImageUrl?.Trim(),
                MaxGuestsPerRoom = dto.MaxGuestsPerRoom,
                AvailableRooms = dto.AvailableRooms,
                IsAvailable = dto.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            await _hotelRepository.AddAsync(hotel, cancellationToken);
            await _hotelRepository.SaveChangesAsync(cancellationToken);

            var response = MapHotel(hotel);
            return CreatedAtAction(nameof(GetHotelById), new { id = hotel.HotelId }, response);
        }

        private async Task<ActionResult<VehicleDto>> CreateVehicleCoreAsync(
            CreateVehicleDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var vehicle = new Vehicle
            {
                VehicleName = dto.VehicleName.Trim(),
                VehicleType = dto.VehicleType.Trim(),
                RatePerHour = dto.RatePerHour,
                RatePerKm = dto.RatePerKm,
                PricePerDay = dto.PricePerDay > 0 ? dto.PricePerDay : dto.RatePerHour * 8m,
                Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "INR" : dto.Currency.Trim().ToUpperInvariant(),
                SeatingCapacity = dto.AvailableSeats ?? dto.SeatingCapacity,
                Rating = dto.Rating,
                City = dto.City?.Trim(),
                FuelType = dto.FuelType?.Trim(),
                Transmission = dto.Transmission?.Trim(),
                DriverIncluded = dto.DriverIncluded,
                ImageUrl = dto.ImageUrl?.Trim(),
                IsAvailable = dto.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            await _vehicleRepository.AddAsync(vehicle, cancellationToken);
            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            var response = MapVehicle(vehicle);
            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.VehicleId }, response);
        }

        private static HotelDto MapHotel(Hotel hotel) => new()
        {
            HotelId = hotel.HotelId,
            HotelName = hotel.HotelName,
            City = hotel.City,
            Country = hotel.Country,
            Address = hotel.Address,
            Description = hotel.Description,
            Rating = hotel.Rating,
            Price = hotel.Price,
            Currency = hotel.Currency,
            Amenities = hotel.Amenities,
            ContactNumber = hotel.ContactNumber,
            ImageUrl = hotel.ImageUrl,
            MaxGuestsPerRoom = hotel.MaxGuestsPerRoom,
            AvailableRooms = hotel.AvailableRooms,
            CheckInTime = hotel.CheckInTime,
            CheckOutTime = hotel.CheckOutTime,
            IsAvailable = hotel.IsAvailable
        };

        private static VehicleDto MapVehicle(Vehicle vehicle) => new()
        {
            VehicleId = vehicle.VehicleId,
            VehicleName = vehicle.VehicleName,
            VehicleType = vehicle.VehicleType,
            RatePerHour = vehicle.RatePerHour,
            RatePerKm = vehicle.RatePerKm,
            PricePerDay = vehicle.PricePerDay,
            Currency = vehicle.Currency,
            SeatingCapacity = vehicle.SeatingCapacity,
            Rating = vehicle.Rating,
            City = vehicle.City,
            FuelType = vehicle.FuelType,
            Transmission = vehicle.Transmission,
            DriverIncluded = vehicle.DriverIncluded,
            ImageUrl = vehicle.ImageUrl,
            IsAvailable = vehicle.IsAvailable
        };

        private static PackageDto MapPackage(Package package) => new()
        {
            PackageId = package.PackageId,
            PackageName = package.PackageName,
            ImageSrc = package.ImageSrc,
            CategoryId = package.CategoryId,
            Descriptions = package.Descriptions,
            PlacesToVisit = package.PlacesToVisit,
            Destination = package.Destination,
            City = package.City,
            Country = package.Country,
            NumberOfDays = package.NumberOfDays,
            NumberOfNights = package.NumberOfNights,
            Price = package.Price,
            Currency = package.Currency,
            PackageType = package.PackageType,
            Accommodation = package.Accommodation,
            AvailableFrom = package.AvailableFrom,
            AvailableTo = package.AvailableTo,
            MinGuests = package.MinGuests,
            MaxGuests = package.MaxGuests,
            AvailableSeats = package.AvailableSeats,
            Rating = package.Rating,
            IsFeatured = package.IsFeatured,
            IsAvailable = package.IsAvailable,
            IsActive = package.IsActive
        };

        private static CustomerProfileDto MapCustomerProfile(Customer customer) => new()
        {
            CustomerId = customer.CustomerId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            FullName = customer.FullName,
            Email = customer.EmailId,
            Gender = customer.Gender,
            Contactno = customer.Contactno,
            PhoneNumber = customer.PhoneNumber,
            Address = customer.Cusaddress,
            Dob = customer.Dob,
            DateOfBirth = customer.DateOfBirth,
            Role = customer.Role,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };

        private static BookingDto MapBooking(Booking booking) => new()
        {
            BookingId = booking.BookingId,
            BookingReference = booking.BookingReference,
            CustomerId = booking.CustomerId,
            CustomerName = booking.Customer?.FullName,
            ItemType = booking.ItemType,
            ItemId = booking.ItemId > 0
                ? booking.ItemId
                : (booking.PackageId ?? booking.HotelId ?? booking.VehicleId ?? 0),
            ItemName = booking.Package?.PackageName ?? booking.Hotel?.HotelName ?? booking.Vehicle?.VehicleName,
            PackageId = booking.PackageId,
            PackageName = booking.Package?.PackageName,
            HotelId = booking.HotelId,
            HotelName = booking.Hotel?.HotelName,
            VehicleId = booking.VehicleId,
            VehicleName = booking.Vehicle?.VehicleName,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            Adults = booking.Adults,
            Children = booking.Children,
            GuestCount = booking.GuestCount,
            RoomsCount = booking.RoomsCount,
            UnitPrice = booking.UnitPrice,
            ServiceFee = booking.ServiceFee,
            TaxAmount = booking.TaxAmount,
            DiscountAmount = booking.DiscountAmount,
            TotalPrice = booking.TotalPrice,
            Currency = booking.Currency,
            Status = booking.Status,
            SpecialRequests = booking.SpecialRequests,
            CreatedAt = booking.CreatedAt,
            UpdatedAt = booking.UpdatedAt
        };

        private static ContactDto MapContact(Contact contact) => new()
        {
            ContactId = contact.ContactId,
            Name = contact.Name,
            Email = contact.Email,
            PhoneNumber = contact.PhoneNumber,
            Subject = contact.Subject,
            Message = contact.Message,
            Status = contact.Status,
            SubmittedAt = contact.SubmittedAt,
            ResolvedAt = contact.ResolvedAt
        };
    }
}