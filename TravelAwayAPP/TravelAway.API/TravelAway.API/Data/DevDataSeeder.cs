using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TravelAway.API.Models;

namespace TravelAway.API.Data
{
    /// <summary>
    /// Idempotent Development-only database seeder for sample travel catalog data
    /// (hotels, packages, and vehicles). Never seeds real credentials, passwords, or secrets.
    /// </summary>
    public static class DevDataSeeder
    {
        public static async Task SeedCatalogAsync(
            TravelAwayDbContext context,
            ILogger? logger = null,
            CancellationToken cancellationToken = default)
        {
            var seededHotels = 0;
            var seededPackages = 0;
            var seededVehicles = 0;

            if (!await context.Hotels.AnyAsync(cancellationToken))
            {
                var hotels = new[]
                {
                    new Hotel
                    {
                        HotelName = "Taj Exotica Beach Resort",
                        City = "Goa",
                        Country = "India",
                        Address = "Calwaddo, Benaulim, South Goa",
                        Description = "Mediterranean-style beachfront resort surrounded by lush tropical gardens.",
                        Rating = 5,
                        Price = 11500m,
                        Currency = "INR",
                        Amenities = "Private Beach, Infinity Pool, Spa, WiFi, Airport Shuttle",
                        ContactNumber = "+91-832-6683333",
                        ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800",
                        MaxGuestsPerRoom = 3,
                        AvailableRooms = 18,
                        CheckInTime = "14:00",
                        CheckOutTime = "11:00",
                        IsAvailable = true
                    },
                    new Hotel
                    {
                        HotelName = "Rambagh Heritage Haveli",
                        City = "Jaipur",
                        Country = "India",
                        Address = "Bhawani Singh Road, Jaipur",
                        Description = "Restored royal Rajasthani haveli featuring courtyards and rooftop dining.",
                        Rating = 5,
                        Price = 8900m,
                        Currency = "INR",
                        Amenities = "Courtyard Pool, Heritage Spa, Rooftop Dining, WiFi, Breakfast",
                        ContactNumber = "+91-141-2385700",
                        ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800",
                        MaxGuestsPerRoom = 2,
                        AvailableRooms = 12,
                        CheckInTime = "14:00",
                        CheckOutTime = "11:00",
                        IsAvailable = true
                    },
                    new Hotel
                    {
                        HotelName = "Backwater Lagoon Villas",
                        City = "Kochi",
                        Country = "India",
                        Address = "Kumarakom Lakefront, Kerala",
                        Description = "Serene waterfront villas with Ayurvedic wellness and private sunset cruises.",
                        Rating = 4,
                        Price = 6200m,
                        Currency = "INR",
                        Amenities = "Lake View, Ayurveda Spa, Pool, WiFi, Breakfast",
                        ContactNumber = "+91-484-2668100",
                        ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800",
                        MaxGuestsPerRoom = 3,
                        AvailableRooms = 15,
                        CheckInTime = "13:00",
                        CheckOutTime = "11:00",
                        IsAvailable = true
                    },
                    new Hotel
                    {
                        HotelName = "Baga Sands Boutique Inn",
                        City = "Goa",
                        Country = "India",
                        Address = "Tito's Lane, North Goa",
                        Description = "Contemporary coastal stay steps from Baga Beach and lively cafes.",
                        Rating = 3,
                        Price = 3200m,
                        Currency = "INR",
                        Amenities = "WiFi, Breakfast, Pool, Free Parking",
                        ContactNumber = "+91-832-2279400",
                        ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=800",
                        MaxGuestsPerRoom = 2,
                        AvailableRooms = 24,
                        CheckInTime = "14:00",
                        CheckOutTime = "11:00",
                        IsAvailable = true
                    },
                    new Hotel
                    {
                        HotelName = "Zurich Alpine Lake Suites",
                        City = "Zurich",
                        Country = "Switzerland",
                        Address = "Seefeldstrasse 45, Zurich",
                        Description = "Panoramic lakefront suites with direct rail access to Swiss Alpine excursions.",
                        Rating = 5,
                        Price = 19500m,
                        Currency = "INR",
                        Amenities = "Lake View, Gym, Sauna, WiFi, Concierge",
                        ContactNumber = "+41-44-500-2000",
                        ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=800",
                        MaxGuestsPerRoom = 2,
                        AvailableRooms = 10,
                        CheckInTime = "15:00",
                        CheckOutTime = "11:00",
                        IsAvailable = true
                    }
                };

                await context.Hotels.AddRangeAsync(hotels, cancellationToken);
                seededHotels = hotels.Length;
            }

            if (!await context.Packages.AnyAsync(cancellationToken))
            {
                var packages = new[]
                {
                    new Package
                    {
                        PackageName = "Goa Coastal Escape",
                        ImageSrc = "https://images.unsplash.com/photo-1512343879784-a960bf40e7f2?w=800",
                        CategoryId = 1,
                        Descriptions = "Four days of golden beaches, Portuguese heritage walks, spice plantations, and sunset cruises.",
                        PlacesToVisit = "Baga Beach, Old Goa Churches, Dudhsagar Falls, Chapora Fort",
                        Destination = "Goa",
                        City = "Panaji",
                        Country = "India",
                        NumberOfDays = 4,
                        NumberOfNights = 3,
                        Price = 14500m,
                        Currency = "INR",
                        PackageType = "Domestic",
                        Accommodation = "4-Star Beach Resort Included",
                        AvailableFrom = new DateTime(2026, 1, 1),
                        AvailableTo = new DateTime(2028, 12, 31),
                        MinGuests = 1,
                        MaxGuests = 8,
                        AvailableSeats = 24,
                        Rating = 4.7m,
                        IsFeatured = true,
                        IsAvailable = true,
                        IsActive = true
                    },
                    new Package
                    {
                        PackageName = "Royal Rajasthan Golden Triangle",
                        ImageSrc = "https://images.unsplash.com/photo-1477587458883-47145ed94245?w=800",
                        CategoryId = 1,
                        Descriptions = "Explore Jaipur's hill forts, Udaipur's lakeside palaces, and curated cultural evenings.",
                        PlacesToVisit = "Amber Fort, Hawa Mahal, City Palace, Lake Pichola",
                        Destination = "Jaipur & Udaipur",
                        City = "Jaipur",
                        Country = "India",
                        NumberOfDays = 5,
                        NumberOfNights = 4,
                        Price = 22000m,
                        Currency = "INR",
                        PackageType = "Domestic",
                        Accommodation = "Heritage Haveli Stay Included",
                        AvailableFrom = new DateTime(2026, 1, 1),
                        AvailableTo = new DateTime(2028, 12, 31),
                        MinGuests = 1,
                        MaxGuests = 10,
                        AvailableSeats = 20,
                        Rating = 4.8m,
                        IsFeatured = true,
                        IsAvailable = true,
                        IsActive = true
                    },
                    new Package
                    {
                        PackageName = "Kerala Backwaters & Munnar Hills",
                        ImageSrc = "https://images.unsplash.com/photo-1602216056096-3b40cc0c9944?w=800",
                        CategoryId = 1,
                        Descriptions = "Private Alleppey houseboat cruise paired with misty tea gardens in Munnar.",
                        PlacesToVisit = "Fort Kochi, Munnar Tea Estates, Alleppey Backwaters",
                        Destination = "Kerala",
                        City = "Kochi",
                        Country = "India",
                        NumberOfDays = 5,
                        NumberOfNights = 4,
                        Price = 18500m,
                        Currency = "INR",
                        PackageType = "Domestic",
                        Accommodation = "Houseboat + Hill Resort Included",
                        AvailableFrom = new DateTime(2026, 1, 1),
                        AvailableTo = new DateTime(2028, 12, 31),
                        MinGuests = 1,
                        MaxGuests = 8,
                        AvailableSeats = 16,
                        Rating = 4.9m,
                        IsFeatured = true,
                        IsAvailable = true,
                        IsActive = true
                    },
                    new Package
                    {
                        PackageName = "Swiss Alpine Rail Odyssey",
                        ImageSrc = "https://images.unsplash.com/photo-1530122037265-a5f1f91d3b99?w=800",
                        CategoryId = 2,
                        Descriptions = "Scenic panoramic rail passes across Zurich, Lucerne, Interlaken, and Jungfraujoch.",
                        PlacesToVisit = "Zurich Old Town, Mount Pilatus, Interlaken, Jungfraujoch",
                        Destination = "Swiss Alps",
                        City = "Zurich",
                        Country = "Switzerland",
                        NumberOfDays = 7,
                        NumberOfNights = 6,
                        Price = 92000m,
                        Currency = "INR",
                        PackageType = "International",
                        Accommodation = "4-Star City & Alpine Hotels Included",
                        AvailableFrom = new DateTime(2026, 1, 1),
                        AvailableTo = new DateTime(2028, 12, 31),
                        MinGuests = 2,
                        MaxGuests = 8,
                        AvailableSeats = 14,
                        Rating = 4.9m,
                        IsFeatured = true,
                        IsAvailable = true,
                        IsActive = true
                    },
                    new Package
                    {
                        PackageName = "Bali Tropical Island Retreat",
                        ImageSrc = "https://images.unsplash.com/photo-1537996194471-e657df975ab4?w=800",
                        CategoryId = 2,
                        Descriptions = "Ubud rice terraces, Uluwatu cliff temples, snorkeling in Nusa Penida, and beachfront leisure.",
                        PlacesToVisit = "Ubud, Tegallalang, Uluwatu Temple, Nusa Penida",
                        Destination = "Bali",
                        City = "Denpasar",
                        Country = "Indonesia",
                        NumberOfDays = 6,
                        NumberOfNights = 5,
                        Price = 54000m,
                        Currency = "INR",
                        PackageType = "International",
                        Accommodation = "Boutique Pool Villa Included",
                        AvailableFrom = new DateTime(2026, 1, 1),
                        AvailableTo = new DateTime(2028, 12, 31),
                        MinGuests = 1,
                        MaxGuests = 6,
                        AvailableSeats = 18,
                        Rating = 4.6m,
                        IsFeatured = false,
                        IsAvailable = true,
                        IsActive = true
                    }
                };

                await context.Packages.AddRangeAsync(packages, cancellationToken);
                seededPackages = packages.Length;
            }

            if (!await context.Vehicles.AnyAsync(cancellationToken))
            {
                var vehicles = new[]
                {
                    new Vehicle
                    {
                        VehicleName = "Toyota Innova Crysta",
                        VehicleType = "SUV",
                        RatePerHour = 450m,
                        RatePerKm = 18m,
                        PricePerDay = 3400m,
                        Currency = "INR",
                        SeatingCapacity = 7,
                        Rating = 4.8m,
                        City = "Goa",
                        FuelType = "Diesel",
                        Transmission = "Automatic",
                        DriverIncluded = true,
                        ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800",
                        IsAvailable = true
                    },
                    new Vehicle
                    {
                        VehicleName = "Honda City Touring Sedan",
                        VehicleType = "Four-Wheeler",
                        RatePerHour = 300m,
                        RatePerKm = 14m,
                        PricePerDay = 2200m,
                        Currency = "INR",
                        SeatingCapacity = 5,
                        Rating = 4.6m,
                        City = "Jaipur",
                        FuelType = "Petrol",
                        Transmission = "Automatic",
                        DriverIncluded = true,
                        ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800",
                        IsAvailable = true
                    },
                    new Vehicle
                    {
                        VehicleName = "Royal Enfield Classic 350",
                        VehicleType = "Two-Wheeler",
                        RatePerHour = 140m,
                        RatePerKm = 7m,
                        PricePerDay = 950m,
                        Currency = "INR",
                        SeatingCapacity = 2,
                        Rating = 4.7m,
                        City = "Goa",
                        FuelType = "Petrol",
                        Transmission = "Manual",
                        DriverIncluded = false,
                        ImageUrl = "https://images.unsplash.com/photo-1558981806-ec527fa84c39?w=800",
                        IsAvailable = true
                    },
                    new Vehicle
                    {
                        VehicleName = "Force Traveller Luxury Mini-Bus",
                        VehicleType = "Mini-Bus",
                        RatePerHour = 850m,
                        RatePerKm = 28m,
                        PricePerDay = 6500m,
                        Currency = "INR",
                        SeatingCapacity = 14,
                        Rating = 4.7m,
                        City = "Kochi",
                        FuelType = "Diesel",
                        Transmission = "Manual",
                        DriverIncluded = true,
                        ImageUrl = "https://images.unsplash.com/photo-1544620347-c4fd4a3d5957?w=800",
                        IsAvailable = true
                    },
                    new Vehicle
                    {
                        VehicleName = "Maruti Swift Compact",
                        VehicleType = "Four-Wheeler",
                        RatePerHour = 220m,
                        RatePerKm = 11m,
                        PricePerDay = 1600m,
                        Currency = "INR",
                        SeatingCapacity = 5,
                        Rating = 4.4m,
                        City = "Goa",
                        FuelType = "Petrol",
                        Transmission = "Manual",
                        DriverIncluded = false,
                        ImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800",
                        IsAvailable = true
                    }
                };

                await context.Vehicles.AddRangeAsync(vehicles, cancellationToken);
                seededVehicles = vehicles.Length;
            }

            if (seededHotels > 0 || seededPackages > 0 || seededVehicles > 0)
            {
                await context.SaveChangesAsync(cancellationToken);
                logger?.LogInformation(
                    "Development catalog seeded: {Hotels} hotels, {Packages} packages, {Vehicles} vehicles.",
                    seededHotels,
                    seededPackages,
                    seededVehicles);
            }
        }
    }
}
