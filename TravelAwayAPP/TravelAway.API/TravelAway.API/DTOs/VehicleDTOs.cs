namespace TravelAway.API.DTOs
{
    public class VehicleDto
    {
        public int VehicleId { get; set; }
        public string VehicleType { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerDay { get; set; }
        public bool DriverIncluded { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
    }
}