using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Handles customer registration/login and admin credential verification using BCrypt and short-lived JWTs.
    /// </summary>
    public sealed class AuthService : IAuthService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IConfiguration _configuration;

        public AuthService(
            ICustomerRepository customerRepository,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService,
            IConfiguration configuration)
        {
            _customerRepository = customerRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
        }

        public async Task<ServiceResult<AuthResponseDto>> LoginCustomerAsync(
            LoginDto dto,
            CancellationToken cancellationToken = default)
        {
            var customer = await _customerRepository.GetByEmailAsync(dto.Email, cancellationToken);
            if (customer == null || !customer.IsActive || !_passwordService.VerifyPassword(dto.Password, customer.Password))
            {
                return ServiceResult<AuthResponseDto>.Unauthorized("Invalid email or password.");
            }

            return ServiceResult<AuthResponseDto>.Ok(CreateCustomerAuthResponse(customer));
        }

        public async Task<ServiceResult<AuthResponseDto>> RegisterCustomerAsync(
            RegisterDto dto,
            CancellationToken cancellationToken = default)
        {
            var normalizedEmail = dto.Email.Trim();
            if (await _customerRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
            {
                return ServiceResult<AuthResponseDto>.Conflict("A customer with this email already exists.");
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

            return ServiceResult<AuthResponseDto>.Created(CreateCustomerAuthResponse(customer));
        }

        public async Task<ServiceResult<AuthResponseDto>> RegisterCustomerLegacyAsync(
            CustomerRegistrationRequest request,
            CancellationToken cancellationToken = default)
        {
            var normalizedEmail = request.EmailId.Trim();
            if (await _customerRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
            {
                return ServiceResult<AuthResponseDto>.Conflict("A customer with this email already exists.");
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

            return ServiceResult<AuthResponseDto>.Created(CreateCustomerAuthResponse(customer));
        }

        public ServiceResult<AuthResponseDto> LoginAdmin(LoginDto dto)
        {
            var expectedEmail = _configuration["AdminAuth:Email"];
            var expectedPasswordHash = _configuration["AdminAuth:PasswordHash"];

            if (string.IsNullOrWhiteSpace(expectedEmail) || string.IsNullOrWhiteSpace(expectedPasswordHash))
            {
                return ServiceResult<AuthResponseDto>.ServiceUnavailable(
                    "Admin credentials are not configured. Set AdminAuth:Email and AdminAuth:PasswordHash via User Secrets or environment variables.");
            }

            var emailMatches = string.Equals(dto.Email.Trim(), expectedEmail.Trim(), StringComparison.OrdinalIgnoreCase);
            var passwordMatches = _passwordService.VerifyPassword(dto.Password, expectedPasswordHash);

            if (!emailMatches || !passwordMatches)
            {
                return ServiceResult<AuthResponseDto>.Unauthorized("Invalid admin credentials.");
            }

            var normalizedEmail = expectedEmail.Trim().ToLowerInvariant();
            var tokenResult = _jwtTokenService.GenerateToken(
                subjectId: "admin",
                email: normalizedEmail,
                fullName: "Administrator",
                role: "Admin");

            return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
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

        private AuthResponseDto CreateCustomerAuthResponse(Customer customer)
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
                Profile = DtoMapper.ToProfileDto(customer)
            };
        }
    }
}
