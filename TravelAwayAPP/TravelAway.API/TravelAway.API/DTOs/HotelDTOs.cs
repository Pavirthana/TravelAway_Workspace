namespace TravelAway.API.DTOs
{
    public class HotelDto
    {
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int Rating { get; set; }
        public decimal PricePerNight { get; set; }
        public string? Amenities { get; set; }
        public string? ContactNumber { get; set; }
        public string? ImageUrl { get; set; }
    }
}