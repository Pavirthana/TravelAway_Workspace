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
    public class HotelRepository : Repository<Hotel>, IHotelRepository
    {
        public HotelRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Hotel>> GetByCityAsync(string city, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return await GetAllAsync(cancellationToken);
            }

            var normalized = city.Trim().ToLower();
            return await _context.Hotels
                .AsNoTracking()
                .Where(h => h.City.ToLower().Contains(normalized))
                .OrderByDescending(h => h.Rating)
                .ThenBy(h => h.Price)
                .ToListAsync(cancellationToken);
        }

        public async Task<PagedResultDto<Hotel>> SearchAsync(HotelFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.Hotels.AsNoTracking();

            if (filter.OnlyAvailable == true)
            {
                query = query.Where(h => h.IsAvailable && h.AvailableRooms > 0);
            }

            var rawSearch = !string.IsNullOrWhiteSpace(filter.Search) ? filter.Search : filter.SearchTerm;
            if (!string.IsNullOrWhiteSpace(rawSearch))
            {
                var term = rawSearch.Trim().ToLower();
                query = query.Where(h =>
                    h.HotelName.ToLower().Contains(term) ||
                    h.PropertyType.ToLower().Contains(term) ||
                    h.City.ToLower().Contains(term) ||
                    (h.Country != null && h.Country.ToLower().Contains(term)) ||
                    (h.Description != null && h.Description.ToLower().Contains(term)) ||
                    (h.Amenities != null && h.Amenities.ToLower().Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(filter.City))
            {
                var city = filter.City.Trim().ToLower();
                query = query.Where(h => h.City.ToLower().Contains(city));
            }

            if (!string.IsNullOrWhiteSpace(filter.Country))
            {
                var country = filter.Country.Trim().ToLower();
                query = query.Where(h => h.Country != null && h.Country.ToLower().Contains(country));
            }

            if (!string.IsNullOrWhiteSpace(filter.PropertyType))
            {
                var propertyType = filter.PropertyType.Trim().ToLower();
                query = query.Where(h => h.PropertyType.ToLower().Contains(propertyType));
            }

            if (filter.MinRating.HasValue)
            {
                query = query.Where(h => h.Rating >= filter.MinRating.Value);
            }

            if (filter.MinReviewScore.HasValue)
            {
                query = query.Where(h => h.GuestReviewScore >= filter.MinReviewScore.Value);
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(h => h.Price >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(h => h.Price <= filter.MaxPrice.Value);
            }

            if (filter.Rooms.HasValue)
            {
                query = query.Where(h => h.AvailableRooms >= filter.Rooms.Value);
            }

            if (filter.Guests.HasValue)
            {
                var requiredRooms = filter.Rooms ?? 1;
                query = query.Where(h => h.MaxGuestsPerRoom * requiredRooms >= filter.Guests.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Amenity))
            {
                var amenity = filter.Amenity.Trim().ToLower();
                query = query.Where(h => h.Amenities != null && h.Amenities.ToLower().Contains(amenity));
            }

            if (filter.FreeCancellation == true) query = query.Where(h => h.FreeCancellation);
            if (filter.PayAtProperty == true) query = query.Where(h => h.PayAtProperty);
            if (filter.BreakfastIncluded == true) query = query.Where(h => h.BreakfastIncluded);
            if (filter.HasWifi == true) query = query.Where(h => h.HasWifi);
            if (filter.HasPool == true) query = query.Where(h => h.HasPool);
            if (filter.BeachAccess == true) query = query.Where(h => h.BeachAccess);
            if (filter.FamilyRooms == true) query = query.Where(h => h.FamilyRooms);
            if (filter.PetFriendly == true) query = query.Where(h => h.PetFriendly);

            if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue && filter.CheckOutDate.Value > filter.CheckInDate.Value)
            {
                var checkIn = filter.CheckInDate.Value;
                var checkOut = filter.CheckOutDate.Value;
                var roomsRequested = filter.Rooms ?? 1;

                query = query.Where(h =>
                    h.AvailableRooms - h.Bookings
                        .Where(b => b.Status != "Cancelled" && b.StartDate < checkOut && b.EndDate > checkIn)
                        .Sum(b => b.RoomsCount ?? 1) >= roomsRequested);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            query = (filter.SortBy?.Trim().ToLowerInvariant()) switch
            {
                "price_asc" => query.OrderBy(h => h.Price).ThenBy(h => h.HotelId),
                "price_desc" => query.OrderByDescending(h => h.Price).ThenBy(h => h.HotelId),
                "price" => (filter.SortDescending ? query.OrderByDescending(h => h.Price) : query.OrderBy(h => h.Price)).ThenBy(h => h.HotelId),
                "rating_desc" => query.OrderByDescending(h => h.Rating).ThenBy(h => h.HotelId),
                "rating_asc" => query.OrderBy(h => h.Rating).ThenBy(h => h.HotelId),
                "rating" => (filter.SortDescending ? query.OrderByDescending(h => h.Rating) : query.OrderBy(h => h.Rating)).ThenBy(h => h.HotelId),
                "city" => (filter.SortDescending ? query.OrderByDescending(h => h.City) : query.OrderBy(h => h.City)).ThenBy(h => h.HotelId),
                _ => (filter.SortDescending ? query.OrderByDescending(h => h.HotelName) : query.OrderBy(h => h.HotelName)).ThenBy(h => h.HotelId)
            };

            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResultDto<Hotel>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
