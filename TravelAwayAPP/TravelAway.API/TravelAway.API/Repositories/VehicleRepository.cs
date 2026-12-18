using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAway.API.Data;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
    {
        public VehicleRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Vehicle>> GetAvailableAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Vehicles
                .AsNoTracking()
                .Where(v => v.IsAvailable)
                .OrderBy(v => v.VehicleName)
                .ToListAsync(cancellationToken);
        }

        public async Task<PagedResultDto<Vehicle>> SearchAsync(VehicleFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.Vehicles.AsNoTracking();

            if (filter.OnlyAvailable == true)
            {
                query = query.Where(v => v.IsAvailable);
            }

            var rawSearch = !string.IsNullOrWhiteSpace(filter.Search) ? filter.Search : filter.SearchTerm;
            if (!string.IsNullOrWhiteSpace(rawSearch))
            {
                var term = rawSearch.Trim().ToLower();
                query = query.Where(v =>
                    v.VehicleName.ToLower().Contains(term) ||
                    v.VehicleType.ToLower().Contains(term) ||
                    (v.City != null && v.City.ToLower().Contains(term)) ||
                    (v.Origin != null && v.Origin.ToLower().Contains(term)) ||
                    (v.Destination != null && v.Destination.ToLower().Contains(term)) ||
                    (v.SeatClass != null && v.SeatClass.ToLower().Contains(term)) ||
                    (v.FuelType != null && v.FuelType.ToLower().Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(filter.VehicleType))
            {
                var type = filter.VehicleType.Trim().ToLower();
                query = query.Where(v => v.VehicleType.ToLower().Contains(type));
            }

            if (!string.IsNullOrWhiteSpace(filter.City))
            {
                var city = filter.City.Trim().ToLower();
                query = query.Where(v =>
                    (v.City != null && v.City.ToLower().Contains(city)) ||
                    (v.Origin != null && v.Origin.ToLower().Contains(city)) ||
                    (v.Destination != null && v.Destination.ToLower().Contains(city)));
            }

            if (!string.IsNullOrWhiteSpace(filter.Origin))
            {
                var origin = filter.Origin.Trim().ToLower();
                query = query.Where(v => v.Origin != null && v.Origin.ToLower().Contains(origin));
            }

            if (!string.IsNullOrWhiteSpace(filter.Destination))
            {
                var dest = filter.Destination.Trim().ToLower();
                query = query.Where(v => v.Destination != null && v.Destination.ToLower().Contains(dest));
            }

            if (!string.IsNullOrWhiteSpace(filter.PricingUnit))
            {
                var unit = filter.PricingUnit.Trim().ToLower();
                query = query.Where(v => v.PricingUnit.ToLower().Contains(unit));
            }

            if (filter.MaxStops.HasValue)
            {
                query = query.Where(v => v.Stops <= filter.MaxStops.Value);
            }

            if (filter.MinSeats.HasValue)
            {
                query = query.Where(v => v.SeatingCapacity >= filter.MinSeats.Value);
            }

            if (filter.MinPrice.HasValue)
            {
                var minPrice = filter.MinPrice.Value;
                query = query.Where(v => (v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m) >= minPrice);
            }

            var effectiveMaxPrice = filter.MaxPrice ?? filter.MaxPricePerDay;
            if (effectiveMaxPrice.HasValue)
            {
                var maxPrice = effectiveMaxPrice.Value;
                query = query.Where(v => (v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m) <= maxPrice);
            }

            if (filter.MaxRatePerHour.HasValue)
            {
                query = query.Where(v => v.RatePerHour <= filter.MaxRatePerHour.Value);
            }

            if (filter.MaxRatePerKm.HasValue)
            {
                query = query.Where(v => v.RatePerKm <= filter.MaxRatePerKm.Value);
            }

            if (filter.MinRating.HasValue)
            {
                query = query.Where(v => v.Rating >= filter.MinRating.Value);
            }

            if (filter.DriverIncluded.HasValue)
            {
                query = query.Where(v => v.DriverIncluded == filter.DriverIncluded.Value);
            }

            if (filter.GearIncluded.HasValue)
            {
                query = query.Where(v => v.GearIncluded == filter.GearIncluded.Value);
            }

            if (filter.InstantConfirmation.HasValue)
            {
                query = query.Where(v => v.InstantConfirmation == filter.InstantConfirmation.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.FuelType))
            {
                var fuel = filter.FuelType.Trim().ToLower();
                query = query.Where(v => v.FuelType != null && v.FuelType.ToLower() == fuel);
            }

            if (!string.IsNullOrWhiteSpace(filter.Transmission))
            {
                var transmission = filter.Transmission.Trim().ToLower();
                query = query.Where(v => v.Transmission != null && v.Transmission.ToLower() == transmission);
            }

            if (filter.PickupDate.HasValue && filter.ReturnDate.HasValue && filter.ReturnDate.Value > filter.PickupDate.Value)
            {
                var pickup = filter.PickupDate.Value;
                var returnDate = filter.ReturnDate.Value;

                query = query.Where(v => !v.Bookings.Any(b =>
                    b.Status != "Cancelled" &&
                    b.StartDate < returnDate &&
                    b.EndDate > pickup));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            query = (filter.SortBy?.Trim().ToLowerInvariant()) switch
            {
                "price_asc" => query.OrderBy(v => v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m).ThenBy(v => v.VehicleId),
                "price_desc" => query.OrderByDescending(v => v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m).ThenBy(v => v.VehicleId),
                "price" or "priceperday" => (filter.SortDescending
                    ? query.OrderByDescending(v => v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m)
                    : query.OrderBy(v => v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m)).ThenBy(v => v.VehicleId),
                "rateperhour" => (filter.SortDescending ? query.OrderByDescending(v => v.RatePerHour) : query.OrderBy(v => v.RatePerHour)).ThenBy(v => v.VehicleId),
                "rateperkm" => (filter.SortDescending ? query.OrderByDescending(v => v.RatePerKm) : query.OrderBy(v => v.RatePerKm)).ThenBy(v => v.VehicleId),
                "rating_desc" => query.OrderByDescending(v => v.Rating).ThenBy(v => v.VehicleId),
                "rating_asc" => query.OrderBy(v => v.Rating).ThenBy(v => v.VehicleId),
                "rating" => (filter.SortDescending ? query.OrderByDescending(v => v.Rating) : query.OrderBy(v => v.Rating)).ThenBy(v => v.VehicleId),
                "seats_desc" => query.OrderByDescending(v => v.SeatingCapacity).ThenBy(v => v.VehicleId),
                "seats_asc" => query.OrderBy(v => v.SeatingCapacity).ThenBy(v => v.VehicleId),
                "seats" => (filter.SortDescending ? query.OrderByDescending(v => v.SeatingCapacity) : query.OrderBy(v => v.SeatingCapacity)).ThenBy(v => v.VehicleId),
                _ => (filter.SortDescending ? query.OrderByDescending(v => v.VehicleName) : query.OrderBy(v => v.VehicleName)).ThenBy(v => v.VehicleId)
            };

            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResultDto<Vehicle>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
