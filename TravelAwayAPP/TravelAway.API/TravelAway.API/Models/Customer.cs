using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TravelAway.API.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string EmailId { get; set; } = string.Empty;

        // Alias for Email to preserve compatibility with existing code
        [NotMapped]
        public string Email
        {
            get => EmailId;
            set => EmailId = value ?? string.Empty;
        }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}".Trim();

        [Required]
        [MaxLength(255)]
        [JsonIgnore]
        public string Password { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Dob { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        public long Contactno { get; set; }

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }

        [MaxLength(500)]
        public string? Cusaddress { get; set; }

        [Required]
        [MaxLength(30)]
        public string Role { get; set; } = "Customer";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}