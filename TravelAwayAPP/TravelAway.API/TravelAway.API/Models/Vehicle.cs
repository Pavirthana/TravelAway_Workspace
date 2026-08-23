using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }
        public string? VehicleName { get; set; }
        public string? VehicleType { get; set; }
        public decimal RatePerHour { get; set; }
        public decimal RatePerKm { get; set; }
    }
}