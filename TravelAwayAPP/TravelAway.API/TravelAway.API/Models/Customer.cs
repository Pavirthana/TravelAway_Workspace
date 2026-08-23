using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAway.API.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailId { get; set; }

        // Alias for Email to prevent any compilation errors
        [NotMapped]
        public string? Email
        {
            get => EmailId;
            set => EmailId = value;
        }

        public string? Password { get; set; }
        public string? Dob { get; set; }
        public string? Gender { get; set; }
        public long Contactno { get; set; }
        public string? Cusaddress { get; set; }
    }
}