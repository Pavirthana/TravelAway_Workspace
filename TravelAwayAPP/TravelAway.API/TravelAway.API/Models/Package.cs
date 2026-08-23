using System.ComponentModel.DataAnnotations;

namespace TravelAway.API.Models
{
    public class Package
    {
        [Key]
        public int PackageId { get; set; }
        public string? PackageName { get; set; }
        public string? ImageSrc { get; set; }
        public int CategoryId { get; set; }
        public string? Descriptions { get; set; }
        public string? PlacesToVisit { get; set; }
        public int NumberOfDays { get; set; }
        public int NumberOfNights { get; set; }
        public decimal Price { get; set; }
        public string? PackageType { get; set; }
        public string? Accommodation { get; set; }
    }
}