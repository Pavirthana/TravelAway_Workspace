using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.DTOs
{
    /// <summary>
    /// Safe public customer profile representation. Intentionally excludes Password/PasswordHash.
    /// </summary>
    public class CustomerProfileDto
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public long Contactno { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? Dob { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Role { get; set; } = "Customer";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CustomerUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Gender { get; set; }

        public long? Contactno { get; set; }

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(50)]
        public string? Dob { get; set; }

        public DateTime? DateOfBirth { get; set; }
    }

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