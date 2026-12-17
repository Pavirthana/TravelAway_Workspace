using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Controllers
{
    /// <summary>
    /// Public Wego-style travel discovery endpoints for packages, hotels, and vehicles
    /// with parameterized EF Core filtering (search, city, minPrice, maxPrice, sortBy) and pagination.
    /// </summary>
    [Route("api")]
    [ApiController]
    [AllowAnonymous]
    public class CatalogController : ControllerBase
    {
        private readonly IPackageRepository _packageRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public CatalogController(
            IPackageRepository packageRepository,
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository)
        {
            _packageRepository = packageRepository;
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
        }

        // GET: /api/packages?search=...&city=...&minPrice=...&maxPrice=...&sortBy=...&page=1&pageSize=20
        [HttpGet("packages")]
        [ProducesResponseType(typeof(PagedResultDto<PackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<PackageDto>>> GetPackages(
            [FromQuery] PackageFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return BadRequest(new { message = "minPrice cannot be greater than maxPrice." });
            }

            if (filter.MinDays.HasValue && filter.MaxDays.HasValue && filter.MinDays > filter.MaxDays)
            {
                return BadRequest(new { message = "minDays cannot be greater than maxDays." });
            }

            if (filter.TravelStartDate.HasValue && filter.TravelEndDate.HasValue && filter.TravelEndDate <= filter.TravelStartDate)
            {
                return BadRequest(new { message = "travelEndDate must be after travelStartDate." });
            }

            var paged = await _packageRepository.SearchAsync(filter, cancellationToken);
            return Ok(new PagedResultDto<PackageDto>
            {
                Items = paged.Items.Select(MapPackage).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        // GET: /api/packages/1
        [HttpGet("packages/{id:int}")]
        [ProducesResponseType(typeof(PackageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PackageDto>> GetPackageById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Package ID must be a positive integer." });
            }

            var package = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (package == null)
            {
                return NotFound(new { message = $"Package with ID {id} was not found." });
            }

            return Ok(MapPackage(package));
        }

        // GET: /api/hotels?search=...&city=...&minPrice=...&maxPrice=...&sortBy=...&page=1&pageSize=20
        [HttpGet("hotels")]
        [ProducesResponseType(typeof(PagedResultDto<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<HotelDto>>> GetHotels(
            [FromQuery] HotelFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return BadRequest(new { message = "minPrice cannot be greater than maxPrice." });
            }

            if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue && filter.CheckOutDate <= filter.CheckInDate)
            {
                return BadRequest(new { message = "checkOutDate must be after checkInDate." });
            }

            var paged = await _hotelRepository.SearchAsync(filter, cancellationToken);
            return Ok(new PagedResultDto<HotelDto>
            {
                Items = paged.Items.Select(MapHotel).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        // GET: /api/hotels/1
        [HttpGet("hotels/{id:int}")]
        [ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HotelDto>> GetHotelById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Hotel ID must be a positive integer." });
            }

            var hotel = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (hotel == null)
            {
                return NotFound(new { message = $"Hotel with ID {id} was not found." });
            }

            return Ok(MapHotel(hotel));
        }

        // GET: /api/vehicles?search=...&city=...&minPrice=...&maxPrice=...&sortBy=...&page=1&pageSize=20
        [HttpGet("vehicles")]
        [ProducesResponseType(typeof(PagedResultDto<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<VehicleDto>>> GetVehicles(
            [FromQuery] VehicleFilterDto filter,
            CancellationToken cancellationToken)
        {
            var effectiveMaxPrice = filter.MaxPrice ?? filter.MaxPricePerDay;
            if (filter.MinPrice.HasValue && effectiveMaxPrice.HasValue && filter.MinPrice > effectiveMaxPrice)
            {
                return BadRequest(new { message = "minPrice cannot be greater than maxPrice." });
            }

            if (filter.PickupDate.HasValue && filter.ReturnDate.HasValue && filter.ReturnDate <= filter.PickupDate)
            {
                return BadRequest(new { message = "returnDate must be after pickupDate." });
            }

            var paged = await _vehicleRepository.SearchAsync(filter, cancellationToken);
            return Ok(new PagedResultDto<VehicleDto>
            {
                Items = paged.Items.Select(MapVehicle).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        // GET: /api/vehicles/1
        [HttpGet("vehicles/{id:int}")]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleDto>> GetVehicleById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Vehicle ID must be a positive integer." });
            }

            var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (vehicle == null)
            {
                return NotFound(new { message = $"Vehicle with ID {id} was not found." });
            }

            return Ok(MapVehicle(vehicle));
        }

        private static PackageDto MapPackage(Package package) => new()
        {
            PackageId = package.PackageId,
            PackageName = package.PackageName,
            ImageSrc = package.ImageSrc,
            CategoryId = package.CategoryId,
            Descriptions = package.Descriptions,
            PlacesToVisit = package.PlacesToVisit,
            Destination = package.Destination,
            City = package.City,
            Country = package.Country,
            NumberOfDays = package.NumberOfDays,
            NumberOfNights = package.NumberOfNights,
            Price = package.Price,
            Currency = package.Currency,
            PackageType = package.PackageType,
            Accommodation = package.Accommodation,
            AvailableFrom = package.AvailableFrom,
            AvailableTo = package.AvailableTo,
            MinGuests = package.MinGuests,
            MaxGuests = package.MaxGuests,
            AvailableSeats = package.AvailableSeats,
            Rating = package.Rating,
            IsFeatured = package.IsFeatured,
            IsAvailable = package.IsAvailable,
            IsActive = package.IsActive
        };

        private static HotelDto MapHotel(Hotel hotel) => new()
        {
            HotelId = hotel.HotelId,
            HotelName = hotel.HotelName,
            City = hotel.City,
            Country = hotel.Country,
            Address = hotel.Address,
            Description = hotel.Description,
            Rating = hotel.Rating,
            Price = hotel.Price,
            Currency = hotel.Currency,
            Amenities = hotel.Amenities,
            ContactNumber = hotel.ContactNumber,
            ImageUrl = hotel.ImageUrl,
            MaxGuestsPerRoom = hotel.MaxGuestsPerRoom,
            AvailableRooms = hotel.AvailableRooms,
            CheckInTime = hotel.CheckInTime,
            CheckOutTime = hotel.CheckOutTime,
            IsAvailable = hotel.IsAvailable
        };

        private static VehicleDto MapVehicle(Vehicle vehicle) => new()
        {
            VehicleId = vehicle.VehicleId,
            VehicleName = vehicle.VehicleName,
            VehicleType = vehicle.VehicleType,
            RatePerHour = vehicle.RatePerHour,
            RatePerKm = vehicle.RatePerKm,
            PricePerDay = vehicle.PricePerDay,
            Currency = vehicle.Currency,
            SeatingCapacity = vehicle.SeatingCapacity,
            Rating = vehicle.Rating,
            City = vehicle.City,
            FuelType = vehicle.FuelType,
            Transmission = vehicle.Transmission,
            DriverIncluded = vehicle.DriverIncluded,
            ImageUrl = vehicle.ImageUrl,
            IsAvailable = vehicle.IsAvailable
        };
    }
}
