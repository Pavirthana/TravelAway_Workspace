using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TravelAway.API.Models;

namespace TravelAway.API.Data
{
    /// <summary>
    /// Idempotent Development-only database seeder for sample travel catalog data
    /// (hotels, packages, and vehicles across diverse cities, price points, ratings, and capacities).
    /// Never seeds real credentials, passwords, or secrets.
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

            var existingHotelNames = new HashSet<string>(
                await context.Hotels.AsNoTracking().Select(h => h.HotelName).ToListAsync(cancellationToken),
                StringComparer.OrdinalIgnoreCase);

            var hotelsToAdd = BuildSeedHotels()
                .Where(h => !existingHotelNames.Contains(h.HotelName))
                .ToList();

            if (hotelsToAdd.Count > 0)
            {
                await context.Hotels.AddRangeAsync(hotelsToAdd, cancellationToken);
                seededHotels = hotelsToAdd.Count;
            }

            var existingPackageNames = new HashSet<string>(
                await context.Packages.AsNoTracking().Select(p => p.PackageName).ToListAsync(cancellationToken),
                StringComparer.OrdinalIgnoreCase);

            var packagesToAdd = BuildSeedPackages()
                .Where(p => !existingPackageNames.Contains(p.PackageName))
                .ToList();

            if (packagesToAdd.Count > 0)
            {
                await context.Packages.AddRangeAsync(packagesToAdd, cancellationToken);
                seededPackages = packagesToAdd.Count;
            }

            var existingVehicleNames = new HashSet<string>(
                await context.Vehicles.AsNoTracking().Select(v => v.VehicleName).ToListAsync(cancellationToken),
                StringComparer.OrdinalIgnoreCase);

            var vehiclesToAdd = BuildSeedVehicles()
                .Where(v => !existingVehicleNames.Contains(v.VehicleName))
                .ToList();

            if (vehiclesToAdd.Count > 0)
            {
                await context.Vehicles.AddRangeAsync(vehiclesToAdd, cancellationToken);
                seededVehicles = vehiclesToAdd.Count;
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

        private static Hotel[] BuildSeedHotels() =>
        [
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
            },
            new Hotel
            {
                HotelName = "Snowcrest Cedar Lodge",
                City = "Manali",
                Country = "India",
                Address = "Old Manali Timber Trail, Himachal Pradesh",
                Description = "Cozy timber mountain lodge with fireplace suites and views of snow-capped peaks.",
                Rating = 4,
                Price = 4400m,
                Currency = "INR",
                Amenities = "Mountain View, Fireplace, WiFi, Breakfast, Trekking Desk",
                ContactNumber = "+91-1902-253410",
                ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=800",
                MaxGuestsPerRoom = 4,
                AvailableRooms = 8,
                CheckInTime = "13:00",
                CheckOutTime = "11:00",
                IsAvailable = true
            },
            new Hotel
            {
                HotelName = "Lake Pichola Palace Retreat",
                City = "Udaipur",
                Country = "India",
                Address = "Haridasji Ki Magri, Udaipur",
                Description = "Boutique lakeside property featuring jharokha balconies and candlelit terrace dining.",
                Rating = 5,
                Price = 10400m,
                Currency = "INR",
                Amenities = "Lake View, Rooftop Pool, Spa, WiFi, Boat Transfer",
                ContactNumber = "+91-294-2433900",
                ImageUrl = "https://images.unsplash.com/photo-1564501049412-61c2a3083791?w=800",
                MaxGuestsPerRoom = 3,
                AvailableRooms = 6,
                CheckInTime = "14:00",
                CheckOutTime = "11:00",
                IsAvailable = true
            },
            new Hotel
            {
                HotelName = "Marine Drive Urban Executive",
                City = "Mumbai",
                Country = "India",
                Address = "Netaji Subhash Chandra Road, South Mumbai",
                Description = "Modern business and leisure hotel overlooking the Arabian Sea promenade.",
                Rating = 4,
                Price = 7600m,
                Currency = "INR",
                Amenities = "Sea View, Gym, Business Lounge, WiFi, Airport Shuttle",
                ContactNumber = "+91-22-66551200",
                ImageUrl = "https://images.unsplash.com/photo-1566665797739-1674de7a421a?w=800",
                MaxGuestsPerRoom = 2,
                AvailableRooms = 22,
                CheckInTime = "14:00",
                CheckOutTime = "12:00",
                IsAvailable = true
            },
            new Hotel
            {
                HotelName = "Le Marais Courtyard Hotel",
                City = "Paris",
                Country = "France",
                Address = "18 Rue des Francs-Bourgeois, Paris",
                Description = "Charming Haussmann boutique hotel in central Paris with artisanal bakery breakfast.",
                Rating = 4,
                Price = 16800m,
                Currency = "INR",
                Amenities = "WiFi, Breakfast, Concierge, Metro Access, Courtyard Cafe",
                ContactNumber = "+33-1-42-78-90-10",
                ImageUrl = "https://images.unsplash.com/photo-1502602898657-3e91760cbb34?w=800",
                MaxGuestsPerRoom = 2,
                AvailableRooms = 5,
                CheckInTime = "15:00",
                CheckOutTime = "11:00",
                IsAvailable = true
            },
            new Hotel
            {
                HotelName = "Ubud Canopy Eco Resort",
                City = "Denpasar",
                Country = "Indonesia",
                Address = "Jalan Raya Sayan, Ubud, Bali",
                Description = "Lush rainforest sanctuary offering private plunge pools, yoga pavilions, and organic cuisine.",
                Rating = 4,
                Price = 7900m,
                Currency = "INR",
                Amenities = "Infinity Pool, Yoga Deck, Spa, WiFi, Breakfast",
                ContactNumber = "+62-361-975420",
                ImageUrl = "https://images.unsplash.com/photo-1537996194471-e657df975ab4?w=800",
                MaxGuestsPerRoom = 3,
                AvailableRooms = 4,
                CheckInTime = "14:00",
                CheckOutTime = "12:00",
                IsAvailable = true
            }
        ];

        private static Package[] BuildSeedPackages() =>
        [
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
            },
            new Package
            {
                PackageName = "Himalayan Manali & Solang Adventure",
                ImageSrc = "https://images.unsplash.com/photo-1626621341517-bbf3d9990a23?w=800",
                CategoryId = 1,
                Descriptions = "Pine valley hikes, Atal Tunnel scenic drive, paragliding in Solang, and riverside bonfires.",
                PlacesToVisit = "Solang Valley, Hadimba Temple, Rohtang Pass, Old Manali",
                Destination = "Manali",
                City = "Manali",
                Country = "India",
                NumberOfDays = 4,
                NumberOfNights = 3,
                Price = 11900m,
                Currency = "INR",
                PackageType = "Domestic",
                Accommodation = "Mountain Timber Lodge Included",
                AvailableFrom = new DateTime(2026, 1, 1),
                AvailableTo = new DateTime(2028, 12, 31),
                MinGuests = 1,
                MaxGuests = 12,
                AvailableSeats = 28,
                Rating = 4.5m,
                IsFeatured = false,
                IsAvailable = true,
                IsActive = true
            },
            new Package
            {
                PackageName = "Leh Ladakh High-Pass Expedition",
                ImageSrc = "https://images.unsplash.com/photo-1581793745862-99fde7fa73d2?w=800",
                CategoryId = 1,
                Descriptions = "High-altitude monasteries, Pangong Tso turquoise lake camp, and Nubra Valley sand dunes.",
                PlacesToVisit = "Leh Palace, Khardung La, Nubra Valley, Pangong Lake",
                Destination = "Ladakh",
                City = "Leh",
                Country = "India",
                NumberOfDays = 6,
                NumberOfNights = 5,
                Price = 27500m,
                Currency = "INR",
                PackageType = "Domestic",
                Accommodation = "Boutique Stays & Lakeside Camp",
                AvailableFrom = new DateTime(2026, 4, 1),
                AvailableTo = new DateTime(2028, 11, 30),
                MinGuests = 2,
                MaxGuests = 8,
                AvailableSeats = 10,
                Rating = 4.8m,
                IsFeatured = true,
                IsAvailable = true,
                IsActive = true
            },
            new Package
            {
                PackageName = "Paris & Loire Valley Romance",
                ImageSrc = "https://images.unsplash.com/photo-1502602898657-3e91760cbb34?w=800",
                CategoryId = 2,
                Descriptions = "Seine evening cruise, Louvre curator tour, Montmartre culinary walk, and fairytale chateaux.",
                PlacesToVisit = "Eiffel Tower, Louvre Museum, Montmartre, Chateau de Chambord",
                Destination = "Paris",
                City = "Paris",
                Country = "France",
                NumberOfDays = 6,
                NumberOfNights = 5,
                Price = 84500m,
                Currency = "INR",
                PackageType = "International",
                Accommodation = "Central Boutique Hotel Included",
                AvailableFrom = new DateTime(2026, 1, 1),
                AvailableTo = new DateTime(2028, 12, 31),
                MinGuests = 1,
                MaxGuests = 6,
                AvailableSeats = 12,
                Rating = 4.7m,
                IsFeatured = false,
                IsAvailable = true,
                IsActive = true
            },
            new Package
            {
                PackageName = "Tokyo & Kyoto Heritage Express",
                ImageSrc = "https://images.unsplash.com/photo-1493976040374-85c8e12f0c0e?w=800",
                CategoryId = 2,
                Descriptions = "Shinkansen bullet train journey blending neon Tokyo districts with serene Kyoto temples.",
                PlacesToVisit = "Shibuya, Senso-ji, Mount Fuji, Fushimi Inari, Arashiyama",
                Destination = "Tokyo & Kyoto",
                City = "Tokyo",
                Country = "Japan",
                NumberOfDays = 8,
                NumberOfNights = 7,
                Price = 112000m,
                Currency = "INR",
                PackageType = "International",
                Accommodation = "City Hotel + Traditional Ryokan",
                AvailableFrom = new DateTime(2026, 1, 1),
                AvailableTo = new DateTime(2028, 12, 31),
                MinGuests = 1,
                MaxGuests = 6,
                AvailableSeats = 8,
                Rating = 4.9m,
                IsFeatured = true,
                IsAvailable = true,
                IsActive = true
            },
            new Package
            {
                PackageName = "Dubai Skyline & Desert Safari",
                ImageSrc = "https://images.unsplash.com/photo-1512453979798-5ea266f8880c?w=800",
                CategoryId = 2,
                Descriptions = "Burj Khalifa observation deck, Marina yacht cruise, and sunset dune bashing with BBQ dinner.",
                PlacesToVisit = "Burj Khalifa, Dubai Marina, Palm Jumeirah, Red Dunes Desert",
                Destination = "Dubai",
                City = "Dubai",
                Country = "UAE",
                NumberOfDays = 5,
                NumberOfNights = 4,
                Price = 48500m,
                Currency = "INR",
                PackageType = "International",
                Accommodation = "4-Star Downtown Hotel Included",
                AvailableFrom = new DateTime(2026, 1, 1),
                AvailableTo = new DateTime(2028, 12, 31),
                MinGuests = 1,
                MaxGuests = 10,
                AvailableSeats = 22,
                Rating = 4.4m,
                IsFeatured = false,
                IsAvailable = true,
                IsActive = true
            }
        ];

        private static Vehicle[] BuildSeedVehicles() =>
        [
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
            },
            new Vehicle
            {
                VehicleName = "Mahindra Thar 4x4 Adventure",
                VehicleType = "SUV",
                RatePerHour = 480m,
                RatePerKm = 20m,
                PricePerDay = 3800m,
                Currency = "INR",
                SeatingCapacity = 4,
                Rating = 4.9m,
                City = "Manali",
                FuelType = "Diesel",
                Transmission = "Automatic",
                DriverIncluded = false,
                ImageUrl = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800",
                IsAvailable = true
            },
            new Vehicle
            {
                VehicleName = "Tata Nexon EV City Cruiser",
                VehicleType = "Four-Wheeler",
                RatePerHour = 280m,
                RatePerKm = 10m,
                PricePerDay = 2100m,
                Currency = "INR",
                SeatingCapacity = 5,
                Rating = 4.6m,
                City = "Mumbai",
                FuelType = "Electric",
                Transmission = "Automatic",
                DriverIncluded = false,
                ImageUrl = "https://images.unsplash.com/photo-1593941707882-a5bba14938c7?w=800",
                IsAvailable = true
            },
            new Vehicle
            {
                VehicleName = "Royal Enfield Himalayan 450",
                VehicleType = "Two-Wheeler",
                RatePerHour = 190m,
                RatePerKm = 9m,
                PricePerDay = 1450m,
                Currency = "INR",
                SeatingCapacity = 2,
                Rating = 4.9m,
                City = "Leh",
                FuelType = "Petrol",
                Transmission = "Manual",
                DriverIncluded = false,
                ImageUrl = "https://images.unsplash.com/photo-1558981403-c5f9899a28bc?w=800",
                IsAvailable = true
            },
            new Vehicle
            {
                VehicleName = "Mercedes-Benz V-Class Executive",
                VehicleType = "Mini-Bus",
                RatePerHour = 1250m,
                RatePerKm = 42m,
                PricePerDay = 9800m,
                Currency = "INR",
                SeatingCapacity = 8,
                Rating = 4.9m,
                City = "Zurich",
                FuelType = "Hybrid",
                Transmission = "Automatic",
                DriverIncluded = true,
                ImageUrl = "https://images.unsplash.com/photo-1549924231-f129b911e442?w=800",
                IsAvailable = true
            },
            new Vehicle
            {
                VehicleName = "Hyundai Creta Touring SUV",
                VehicleType = "SUV",
                RatePerHour = 360m,
                RatePerKm = 15m,
                PricePerDay = 2750m,
                Currency = "INR",
                SeatingCapacity = 5,
                Rating = 4.5m,
                City = "Udaipur",
                FuelType = "Petrol",
                Transmission = "Automatic",
                DriverIncluded = true,
                ImageUrl = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800",
                IsAvailable = true
            }
        ];
    }
}
