using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Encapsulates customer profile management, ownership checks, customer booking lookups,
    /// and support contact submissions so CustomerController remains a thin HTTP boundary.
    /// </summary>
    public sealed class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IContactRepository _contactRepository;
        private readonly IPasswordService _passwordService;
        private readonly IBookingService _bookingService;

        public CustomerService(
            ICustomerRepository customerRepository,
            IBookingRepository bookingRepository,
            IContactRepository contactRepository,
            IPasswordService passwordService,
            IBookingService bookingService)
        {
            _customerRepository = customerRepository;
            _bookingRepository = bookingRepository;
            _contactRepository = contactRepository;
            _passwordService = passwordService;
            _bookingService = bookingService;
        }

        public async Task<ServiceResult<CustomerProfileDto>> GetProfileAsync(
            int targetCustomerId,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default)
        {
            if (targetCustomerId <= 0)
            {
                return ServiceResult<CustomerProfileDto>.BadRequest("Customer ID must be a positive integer.");
            }

            if (!CanAccessCustomer(targetCustomerId, callerCustomerId, isAdmin))
            {
                return ServiceResult<CustomerProfileDto>.Forbidden();
            }

            var customer = await _customerRepository.GetByIdAsync(targetCustomerId, cancellationToken);
            if (customer == null)
            {
                return ServiceResult<CustomerProfileDto>.NotFound($"Customer with ID {targetCustomerId} was not found.");
            }

            return ServiceResult<CustomerProfileDto>.Ok(DtoMapper.ToProfileDto(customer));
        }

        public async Task<ServiceResult<CustomerProfileDto>> UpdateProfileAsync(
            int targetCustomerId,
            CustomerUpdateDto dto,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default)
        {
            if (targetCustomerId <= 0)
            {
                return ServiceResult<CustomerProfileDto>.BadRequest("Customer ID must be a positive integer.");
            }

            if (!CanAccessCustomer(targetCustomerId, callerCustomerId, isAdmin))
            {
                return ServiceResult<CustomerProfileDto>.Forbidden();
            }

            var existing = await _customerRepository.GetByIdAsync(targetCustomerId, cancellationToken);
            if (existing == null)
            {
                return ServiceResult<CustomerProfileDto>.NotFound($"Customer with ID {targetCustomerId} was not found.");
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

            return ServiceResult<CustomerProfileDto>.Ok(DtoMapper.ToProfileDto(existing));
        }

        public async Task<ServiceResult<CustomerProfileDto>> UpdateCustomerLegacyAsync(
            CustomerUpdateRequest request,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default)
        {
            if (!CanAccessCustomer(request.CustomerId, callerCustomerId, isAdmin))
            {
                return ServiceResult<CustomerProfileDto>.Forbidden();
            }

            var existing = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
            if (existing == null)
            {
                return ServiceResult<CustomerProfileDto>.NotFound($"Customer with ID {request.CustomerId} was not found.");
            }

            var normalizedEmail = request.EmailId.Trim();
            if (!string.Equals(existing.EmailId, normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
                await _customerRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
            {
                return ServiceResult<CustomerProfileDto>.Conflict("Another customer is already using this email address.");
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

            return ServiceResult<CustomerProfileDto>.Ok(DtoMapper.ToProfileDto(existing));
        }

        public async Task<ServiceResult<IReadOnlyList<BookingDto>>> GetCustomerBookingsAsync(
            int targetCustomerId,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default)
        {
            if (targetCustomerId <= 0)
            {
                return ServiceResult<IReadOnlyList<BookingDto>>.BadRequest("Customer ID must be a positive integer.");
            }

            if (!CanAccessCustomer(targetCustomerId, callerCustomerId, isAdmin))
            {
                return ServiceResult<IReadOnlyList<BookingDto>>.Forbidden();
            }

            var customer = await _customerRepository.GetByIdAsync(targetCustomerId, cancellationToken);
            if (customer == null)
            {
                return ServiceResult<IReadOnlyList<BookingDto>>.NotFound($"Customer with ID {targetCustomerId} was not found.");
            }

            var bookings = await _bookingService.GetCustomerBookingsAsync(targetCustomerId, cancellationToken: cancellationToken);
            return ServiceResult<IReadOnlyList<BookingDto>>.Ok(bookings);
        }

        public async Task<ServiceResult<BookingDto>> GetBookingByReferenceAsync(
            string bookingReference,
            int? callerCustomerId,
            bool isAdmin,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(bookingReference))
            {
                return ServiceResult<BookingDto>.BadRequest("Booking reference is required.");
            }

            var booking = await _bookingRepository.GetByReferenceAsync(bookingReference, cancellationToken);
            if (booking == null)
            {
                return ServiceResult<BookingDto>.NotFound($"Booking '{bookingReference}' was not found.");
            }

            if (!CanAccessCustomer(booking.CustomerId, callerCustomerId, isAdmin))
            {
                return ServiceResult<BookingDto>.Forbidden();
            }

            return ServiceResult<BookingDto>.Ok(_bookingService.MapBooking(booking));
        }

        public async Task<ServiceResult<ContactDto>> SubmitContactAsync(
            CreateContactDto dto,
            CancellationToken cancellationToken = default)
        {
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

            return ServiceResult<ContactDto>.Created(DtoMapper.ToDto(contact));
        }

        private static bool CanAccessCustomer(int targetCustomerId, int? callerCustomerId, bool isAdmin)
        {
            if (isAdmin)
            {
                return true;
            }

            return callerCustomerId.HasValue && callerCustomerId.Value == targetCustomerId;
        }
    }
}
