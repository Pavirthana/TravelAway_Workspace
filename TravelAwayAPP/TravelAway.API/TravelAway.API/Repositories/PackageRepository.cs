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
    public class PackageRepository : Repository<Package>, IPackageRepository
    {
        public PackageRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Package>> GetByTypeAsync(string? packageType, CancellationToken cancellationToken = default)
        {
            var query = _context.Packages.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(packageType) && !string.Equals(packageType.Trim(), "null", StringComparison.OrdinalIgnoreCase))
            {
                var normalized = packageType.Trim().ToLower();
                query = query.Where(p => p.PackageType.ToLower() == normalized);
            }

            return await query.OrderBy(p => p.PackageName).ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Package>> GetFeaturedAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Packages
                .AsNoTracking()
                .Where(p => p.IsActive && p.IsAvailable && p.IsFeatured)
                .OrderByDescending(p => p.Rating)
                .ThenBy(p => p.Price)
                .ToListAsync(cancellationToken);
        }

        public async Task<PagedResultDto<Package>> SearchAsync(PackageFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.Packages.AsNoTracking();

            if (filter.ActiveOnly == true)
            {
                query = query.Where(p => p.IsActive && p.IsAvailable);
            }

            if (filter.FeaturedOnly == true)
            {
                query = query.Where(p => p.IsFeatured);
            }

            var rawSearch = !string.IsNullOrWhiteSpace(filter.Search) ? filter.Search : filter.SearchTerm;
            if (!string.IsNullOrWhiteSpace(rawSearch))
            {
                var term = rawSearch.Trim().ToLower();
                query = query.Where(p =>
                    p.PackageName.ToLower().Contains(term) ||
                    p.Destination.ToLower().Contains(term) ||
                    (p.City != null && p.City.ToLower().Contains(term)) ||
                    p.PlacesToVisit.ToLower().Contains(term) ||
                    p.Descriptions.ToLower().Contains(term) ||
                    (p.Tags != null && p.Tags.ToLower().Contains(term)) ||
                    (p.Country != null && p.Country.ToLower().Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(filter.PackageType))
            {
                var type = filter.PackageType.Trim().ToLower();
                query = query.Where(p => p.PackageType.ToLower() == type);
            }

            var cityOrDest = !string.IsNullOrWhiteSpace(filter.City) ? filter.City : filter.Destination;
            if (!string.IsNullOrWhiteSpace(cityOrDest))
            {
                var dest = cityOrDest.Trim().ToLower();
                query = query.Where(p =>
                    (p.City != null && p.City.ToLower().Contains(dest)) ||
                    p.Destination.ToLower().Contains(dest) ||
                    p.PlacesToVisit.ToLower().Contains(dest));
            }

            if (!string.IsNullOrWhiteSpace(filter.Country))
            {
                var country = filter.Country.Trim().ToLower();
                query = query.Where(p => p.Country != null && p.Country.ToLower().Contains(country));
            }

            if (!string.IsNullOrWhiteSpace(filter.Tag))
            {
                var tag = filter.Tag.Trim().ToLower();
                query = query.Where(p => p.Tags != null && p.Tags.ToLower().Contains(tag));
            }

            if (!string.IsNullOrWhiteSpace(filter.Tier))
            {
                var tier = filter.Tier.Trim().ToLower();
                query = query.Where(p => p.Tier.ToLower() == tier);
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            }

            if (filter.MinDays.HasValue)
            {
                query = query.Where(p => p.NumberOfDays >= filter.MinDays.Value);
            }

            if (filter.MaxDays.HasValue)
            {
                query = query.Where(p => p.NumberOfDays <= filter.MaxDays.Value);
            }

            if (filter.Guests.HasValue)
            {
                var guests = filter.Guests.Value;
                query = query.Where(p =>
                    p.MinGuests <= guests &&
                    p.MaxGuests >= guests &&
                    p.AvailableSeats >= guests);
            }

            if (filter.TravelStartDate.HasValue)
            {
                var start = filter.TravelStartDate.Value;
                query = query.Where(p => !p.AvailableFrom.HasValue || p.AvailableFrom.Value <= start);
            }

            if (filter.TravelEndDate.HasValue)
            {
                var end = filter.TravelEndDate.Value;
                query = query.Where(p => !p.AvailableTo.HasValue || p.AvailableTo.Value >= end);
            }

            if (filter.MinRating.HasValue)
            {
                query = query.Where(p => p.Rating >= filter.MinRating.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            query = (filter.SortBy?.Trim().ToLowerInvariant()) switch
            {
                "price_asc" => query.OrderBy(p => p.Price).ThenBy(p => p.PackageId),
                "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.PackageId),
                "price" => (filter.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price)).ThenBy(p => p.PackageId),
                "rating_desc" => query.OrderByDescending(p => p.Rating).ThenBy(p => p.PackageId),
                "rating_asc" => query.OrderBy(p => p.Rating).ThenBy(p => p.PackageId),
                "rating" => (filter.SortDescending ? query.OrderByDescending(p => p.Rating) : query.OrderBy(p => p.Rating)).ThenBy(p => p.PackageId),
                "duration_desc" => query.OrderByDescending(p => p.NumberOfDays).ThenBy(p => p.PackageId),
                "duration_asc" => query.OrderBy(p => p.NumberOfDays).ThenBy(p => p.PackageId),
                "duration" => (filter.SortDescending ? query.OrderByDescending(p => p.NumberOfDays) : query.OrderBy(p => p.NumberOfDays)).ThenBy(p => p.PackageId),
                _ => (filter.SortDescending ? query.OrderByDescending(p => p.PackageName) : query.OrderBy(p => p.PackageName)).ThenBy(p => p.PackageId)
            };

            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResultDto<Package>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
