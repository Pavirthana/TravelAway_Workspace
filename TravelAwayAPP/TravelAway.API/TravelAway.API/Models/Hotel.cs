using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.Models
{
    public class Hotel
    {
        [Key]
        public int HotelId { get; set; }
        public string? HotelName { get; set; }
        public int Rating { get; set; }
        public decimal Price { get; set; }
        public string? City { get; set; }
    }
}