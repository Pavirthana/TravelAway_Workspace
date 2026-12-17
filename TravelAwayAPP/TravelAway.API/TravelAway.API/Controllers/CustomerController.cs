using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;
using TravelAway.API.Services;

namespace TravelAway.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IContactRepository _contactRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IBookingService _bookingService;

        public CustomerController(
            ICustomerRepository customerRepository,
            IPackageRepository packageRepository,
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository,
            IBookingRepository bookingRepository,
            IContactRepository contactRepository,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService,
            IBookingService bookingService)
        {
            _customerRepository = customerRepository;
            _packageRepository = packageRepository;
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
            _bookingRepository = bookingRepository;
            _contactRepository = contactRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
            _bookingService = bookingService;
        }

        // ====================================================================
        // PUBLIC CATALOG BROWSING (AllowAnonymous)
        // ====================================================================

        // GET: /api/Customer/packages
        [AllowAnonymous]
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

            if (filter.MinDays.HasValue && filter.MaxDays.HasValue && filter.MinDays > filter.MaxDays)
            {
                return BadRequest(new { message = "MinDays cannot be greater than MaxDays." });
            }

            if (filter.TravelStartDate.HasValue && filter.TravelEndDate.HasValue && filter.TravelEndDate <= filter.TravelStartDate)
            {
                return BadRequest(new { message = "TravelEndDate must be after TravelStartDate." });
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

        // GET: /api/Customer/packages/featured
        [AllowAnonymous]
        [HttpGet("packages/featured")]
        [ProducesResponseType(typeof(IReadOnlyList<PackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<PackageDto>>> GetFeaturedPackages(CancellationToken cancellationToken)
        {
            var featured = await _packageRepository.GetFeaturedAsync(cancellationToken);
            return Ok(featured.Select(MapPackage).ToList());
        }

        // GET: /api/Customer/packages/1
        [AllowAnonymous]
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

        // Legacy-compatible public GET: /api/Customer/GetAllPackageDetailsByPackageType
        [AllowAnonymous]
        [HttpGet("GetAllPackageDetailsByPackageType")]
        [ProducesResponseType(typeof(IReadOnlyList<PackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<PackageDto>>> GetAllPackageDetailsByPackageType(
            [FromQuery] string? packagetype = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int? guests = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            {
                return BadRequest(new { message = "minPrice cannot be greater than maxPrice." });
            }

            var normalizedType = string.IsNullOrWhiteSpace(packagetype) ||
                                 string.Equals(packagetype.Trim(), "null", StringComparison.OrdinalIgnoreCase)
                ? null
                : packagetype.Trim();

            var filter = new PackageFilterDto
            {
                PackageType = normalizedType,
                SearchTerm = searchTerm,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Guests = guests,
                SortBy = sortBy,
                SortDescending = sortDescending,
                ActiveOnly = true,
                Page = 1,
                PageSize = 100
            };

            var result = await _packageRepository.SearchAsync(filter, cancellationToken);
            return Ok(result.Items.Select(MapPackage).ToList());
        }

        // Legacy-compatible public GET: /api/Customer/GetPackageDetailsByPackageId?packId=1
        [AllowAnonymous]
        [HttpGet("GetPackageDetailsByPackageId")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> GetPackageDetailsByPackageId(
            [FromQuery] int? packId,
            [FromQuery] int? id,
            CancellationToken cancellationToken)
        {
            var targetId = packId ?? id ?? 0;
            if (targetId <= 0)
            {
                return BadRequest(new { message = "Invalid or missing Package ID." });
            }

            var package = await _packageRepository.GetByIdAsync(targetId, cancellationToken);
            if (package == null)
            {
                return NotFound(new { message = $"Package with ID {targetId} was not found." });
            }

            return Ok(MapPackage(package));
        }

        // GET: /api/Customer/hotels
        [AllowAnonymous]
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

        // GET: /api/Customer/vehicles
        [AllowAnonymous]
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

        // ====================================================================
        // PUBLIC AUTHENTICATION & REGISTRATION (BCrypt + Short-Lived JWT)
        // ====================================================================

        // POST: /api/Customer/login
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<AuthResponseDto>> Login(
            [FromBody] LoginDto loginDto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var customer = await _customerRepository.GetByEmailAsync(loginDto.Email, cancellationToken);
            if (customer == null || !customer.IsActive || !_passwordService.VerifyPassword(loginDto.Password, customer.Password))
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(CreateAuthResponse(customer));
        }

        // POST: /api/Customer/register
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<AuthResponseDto>> Register(
            [FromBody] RegisterDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var normalizedEmail = dto.Email.Trim();
            if (await _customerRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
            {
                return Conflict(new { message = "A customer with this email already exists." });
            }

            var customer = new Customer
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                EmailId = normalizedEmail,
                Password = _passwordService.HashPassword(dto.Password),
                Gender = dto.Gender?.Trim(),
                Contactno = dto.Contactno ?? 0,
                PhoneNumber = dto.PhoneNumber?.Trim(),
                Cusaddress = dto.Address?.Trim(),
                DateOfBirth = dto.DateOfBirth,
                Dob = dto.DateOfBirth?.ToString("yyyy-MM-dd"),
                Role = "Customer",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _customerRepository.AddAsync(customer, cancellationToken);
            await _customerRepository.SaveChangesAsync(cancellationToken);

            var response = CreateAuthResponse(customer);
            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.CustomerId }, response);
        }

        // Legacy-compatible POST: /api/Customer/AddCustomer
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [HttpPost("AddCustomer")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<AuthResponseDto>> AddCustomer(
            [FromBody] CustomerRegistrationRequest request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var normalizedEmail = request.EmailId.Trim();
            if (await _customerRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
            {
                return Conflict(new { message = "A customer with this email already exists." });
            }

            DateTime? parsedDob = DateTime.TryParse(request.Dob, out var dt) ? dt : null;

            var customer = new Customer
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                EmailId = normalizedEmail,
                Password = _passwordService.HashPassword(request.Password),
                Dob = request.Dob?.Trim(),
                DateOfBirth = parsedDob,
                Gender = request.Gender?.Trim(),
                Contactno = request.Contactno,
                PhoneNumber = request.Contactno > 0 ? request.Contactno.ToString() : null,
                Cusaddress = request.Cusaddress?.Trim(),
                Role = "Customer",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _customerRepository.AddAsync(customer, cancellationToken);
            await _customerRepository.SaveChangesAsync(cancellationToken);

            var response = CreateAuthResponse(customer);
            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.CustomerId }, response);
        }

        // ====================================================================
        // PROTECTED CUSTOMER PROFILE & MUTATION ENDPOINTS ([Authorize])
        // ====================================================================

        // GET: /api/Customer/1
        [Authorize]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerProfileDto>> GetCustomerById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Customer ID must be a positive integer." });
            }

            if (!CanAccessCustomer(id))
            {
                return Forbid();
            }

            var customer = await _customerRepository.GetByIdAsync(id, cancellationToken);
            if (customer == null)
            {
                return NotFound(new { message = $"Customer with ID {id} was not found." });
            }

            return Ok(MapCustomerProfile(customer));
        }

        // PUT: /api/Customer/1
        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerProfileDto>> UpdateProfile(
            int id,
            [FromBody] CustomerUpdateDto dto,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Customer ID must be a positive integer." });
            }

            if (!CanAccessCustomer(id))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var existing = await _customerRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Customer with ID {id} was not found." });
            }

            existing.FirstName = dto.FirstName.Trim();
            existing.LastName = dto.LastName.Trim();
            existing.Gender = dto.Gender?.Trim();
            if (dto.Contactno.HasValue)
            {
                existing.Contactno = dto.Contactno.Value;
            }
            existing.PhoneNumber = dto.PhoneNumber?.Trim() ?? existing.PhoneNumber;
            existing.Cusaddress = dto.Address?.Trim();
            existing.Dob = dto.Dob?.Trim() ?? dto.DateOfBirth?.ToString("yyyy-MM-dd") ?? existing.Dob;
            existing.DateOfBirth = dto.DateOfBirth ?? (DateTime.TryParse(dto.Dob, out var dt) ? dt : existing.DateOfBirth);
            existing.UpdatedAt = DateTime.UtcNow;

            _customerRepository.Update(existing);
            await _customerRepository.SaveChangesAsync(cancellationToken);

            return Ok(MapCustomerProfile(existing));
        }

        // Legacy-compatible PUT: /api/Customer/UpdateCustomer
        [Authorize]
        [HttpPut("UpdateCustomer")]
        [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CustomerProfileDto>> UpdateCustomer(
            [FromBody] CustomerUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (!CanAccessCustomer(request.CustomerId))
            {
                return Forbid();
            }

            var existing = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
            if (existing == null)
            {
                return NotFound(new { message = $"Customer with ID {request.CustomerId} was not found." });
            }

            var normalizedEmail = request.EmailId.Trim();
            if (!string.Equals(existing.EmailId, normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
                await _customerRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
            {
                return Conflict(new { message = "Another customer is already using this email address." });
            }

            existing.FirstName = request.FirstName.Trim();
            existing.LastName = request.LastName.Trim();
            existing.EmailId = normalizedEmail;
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                existing.Password = _passwordService.HashPassword(request.Password);
            }
            existing.Dob = request.Dob?.Trim();
            if (DateTime.TryParse(request.Dob, out var parsedDob))
            {
                existing.DateOfBirth = parsedDob;
            }
            existing.Gender = request.Gender?.Trim();
            existing.Contactno = request.Contactno;
            existing.PhoneNumber = request.Contactno > 0 ? request.Contactno.ToString() : existing.PhoneNumber;
            existing.Cusaddress = request.Cusaddress?.Trim();
            existing.UpdatedAt = DateTime.UtcNow;

            _customerRepository.Update(existing);
            await _customerRepository.SaveChangesAsync(cancellationToken);

            return Ok(MapCustomerProfile(existing));
        }

        // ====================================================================
        // PROTECTED TRAVEL BOOKINGS ([Authorize]) & PUBLIC CONTACT INQUIRY
        // ====================================================================

        // POST: /api/Customer/bookings
        [Authorize]
        [HttpPost("bookings")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookingDto>> CreateBooking(
            [FromBody] CreateBookingDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var isAdmin = User.IsInRole("Admin");
            var callerId = GetAuthenticatedCustomerId();
            int targetCustomerId;

            if (isAdmin && dto.CustomerId.HasValue && dto.CustomerId.Value > 0)
            {
                targetCustomerId = dto.CustomerId.Value;
            }
            else if (callerId.HasValue)
            {
                if (dto.CustomerId.HasValue && dto.CustomerId.Value != callerId.Value)
                {
                    return Forbid();
                }

                targetCustomerId = callerId.Value;
            }
            else
            {
                return Unauthorized(new { message = "Authenticated customer identity is required." });
            }

            var result = await _bookingService.CreateBookingAsync(targetCustomerId, dto, cancellationToken);
            if (!result.Succeeded)
            {
                return result.StatusCode switch
                {
                    StatusCodes.Status403Forbidden => Forbid(),
                    StatusCodes.Status404NotFound => NotFound(new { message = result.ErrorMessage }),
                    StatusCodes.Status409Conflict => Conflict(new { message = result.ErrorMessage }),
                    _ => BadRequest(new { message = result.ErrorMessage })
                };
            }

            return CreatedAtAction(nameof(GetBookingByReference), new { bookingReference = result.Booking!.BookingReference }, result.Booking);
        }

        // GET: /api/Customer/1/bookings
        [Authorize]
        [HttpGet("{customerId:int}/bookings")]
        [ProducesResponseType(typeof(IReadOnlyList<BookingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetCustomerBookings(
            int customerId,
            CancellationToken cancellationToken)
        {
            if (customerId <= 0)
            {
                return BadRequest(new { message = "Customer ID must be a positive integer." });
            }

            if (!CanAccessCustomer(customerId))
            {
                return Forbid();
            }

            var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
            if (customer == null)
            {
                return NotFound(new { message = $"Customer with ID {customerId} was not found." });
            }

            var bookings = await _bookingService.GetCustomerBookingsAsync(customerId, cancellationToken: cancellationToken);
            return Ok(bookings);
        }

        // GET: /api/Customer/bookings/TRV-20261217-ABC123
        [Authorize]
        [HttpGet("bookings/{bookingReference}")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> GetBookingByReference(
            string bookingReference,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(bookingReference))
            {
                return BadRequest(new { message = "Booking reference is required." });
            }

            var booking = await _bookingRepository.GetByReferenceAsync(bookingReference, cancellationToken);
            if (booking == null)
            {
                return NotFound(new { message = $"Booking '{bookingReference}' was not found." });
            }

            if (!CanAccessCustomer(booking.CustomerId))
            {
                return Forbid();
            }

            return Ok(_bookingService.MapBooking(booking));
        }

        // PATCH: /api/Customer/bookings/5/cancel
        [Authorize]
        [HttpPatch("bookings/{bookingId:int}/cancel")]
        [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookingDto>> CancelBooking(
            int bookingId,
            CancellationToken cancellationToken)
        {
            var result = await _bookingService.CancelBookingAsync(
                bookingId,
                GetAuthenticatedCustomerId(),
                User.IsInRole("Admin"),
                cancellationToken);

            if (!result.Succeeded)
            {
                return result.StatusCode switch
                {
                    StatusCodes.Status403Forbidden => Forbid(),
                    StatusCodes.Status404NotFound => NotFound(new { message = result.ErrorMessage }),
                    _ => BadRequest(new { message = result.ErrorMessage })
                };
            }

            return Ok(result.Booking);
        }

        // POST: /api/Customer/contact
        [AllowAnonymous]
        [HttpPost("contact")]
        [ProducesResponseType(typeof(ContactDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ContactDto>> SubmitContact(
            [FromBody] CreateContactDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var contact = new Contact
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                PhoneNumber = dto.PhoneNumber?.Trim(),
                Subject = dto.Subject.Trim(),
                Message = dto.Message.Trim(),
                Status = "New",
                SubmittedAt = DateTime.UtcNow
            };

            await _contactRepository.AddAsync(contact, cancellationToken);
            await _contactRepository.SaveChangesAsync(cancellationToken);

            return StatusCode(StatusCodes.Status201Created, MapContact(contact));
        }

        // ====================================================================
        // HELPERS & SAFE MAPPERS
        // ====================================================================

        private int? GetAuthenticatedCustomerId()
        {
            var subjectClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(subjectClaim, out var authenticatedId) && authenticatedId > 0
                ? authenticatedId
                : null;
        }

        private bool CanAccessCustomer(int targetCustomerId)
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

            var authenticatedId = GetAuthenticatedCustomerId();
            return authenticatedId.HasValue && authenticatedId.Value == targetCustomerId;
        }

        private AuthResponseDto CreateAuthResponse(Customer customer)
        {
            var role = string.IsNullOrWhiteSpace(customer.Role) ? "Customer" : customer.Role;
            var tokenResult = _jwtTokenService.GenerateToken(
                customer.CustomerId.ToString(),
                customer.EmailId,
                customer.FullName,
                role);

            return new AuthResponseDto
            {
                Authenticated = true,
                CustomerId = customer.CustomerId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                FullName = customer.FullName,
                Email = customer.EmailId,
                Role = role,
                TokenType = "Bearer",
                Token = tokenResult.Token,
                ExpiresAt = tokenResult.ExpiresAtUtc,
                Profile = MapCustomerProfile(customer)
            };
        }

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

        public sealed class CustomerRegistrationRequest
        {
            [Required, MaxLength(100)]
            public string FirstName { get; set; } = string.Empty;

            [Required, MaxLength(100)]
            public string LastName { get; set; } = string.Empty;

            [Required, EmailAddress, MaxLength(150)]
            public string EmailId { get; set; } = string.Empty;

            [Required, MinLength(6), MaxLength(100)]
            public string Password { get; set; } = string.Empty;

            [MaxLength(50)]
            public string? Dob { get; set; }

            [MaxLength(20)]
            public string? Gender { get; set; }

            public long Contactno { get; set; }

            [MaxLength(500)]
            public string? Cusaddress { get; set; }
        }

        public sealed class CustomerUpdateRequest
        {
            [Range(1, int.MaxValue)]
            public int CustomerId { get; set; }

            [Required, MaxLength(100)]
            public string FirstName { get; set; } = string.Empty;

            [Required, MaxLength(100)]
            public string LastName { get; set; } = string.Empty;

            [Required, EmailAddress, MaxLength(150)]
            public string EmailId { get; set; } = string.Empty;

            [MinLength(6), MaxLength(100)]
            public string? Password { get; set; }

            [MaxLength(50)]
            public string? Dob { get; set; }

            [MaxLength(20)]
            public string? Gender { get; set; }

            public long Contactno { get; set; }

            [MaxLength(500)]
            public string? Cusaddress { get; set; }
        }
    }
}