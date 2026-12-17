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
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(TravelAwayDbContext context) : base(context) { }

        public async Task<Booking?> GetByIdWithDetailsAsync(int bookingId, CancellationToken cancellationToken = default)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .Include(b => b.Vehicle)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId, cancellationToken);
        }

        public async Task<Booking?> GetByReferenceAsync(string bookingReference, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(bookingReference))
            {
                return null;
            }

            var normalized = bookingReference.Trim().ToLower();
            return await _context.Bookings
                .AsNoTracking()
                .Include(b => b.Customer)
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .Include(b => b.Vehicle)
                .FirstOrDefaultAsync(b => b.BookingReference.ToLower() == normalized, cancellationToken);
        }

        public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Bookings
                .AsNoTracking()
                .Include(b => b.Customer)
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .Include(b => b.Vehicle)
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<PagedResultDto<Booking>> SearchAsync(BookingFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.Bookings
                .AsNoTracking()
                .Include(b => b.Customer)
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .Include(b => b.Vehicle)
                .AsQueryable();

            if (filter.CustomerId.HasValue)
            {
                query = query.Where(b => b.CustomerId == filter.CustomerId.Value);
            }

            var rawType = !string.IsNullOrWhiteSpace(filter.ItemType) ? filter.ItemType : filter.BookingType;
            if (!string.IsNullOrWhiteSpace(rawType))
            {
                var type = rawType.Trim().ToLower();
                query = query.Where(b => b.ItemType.ToLower() == type);
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                var status = filter.Status.Trim().ToLower();
                query = query.Where(b => b.Status.ToLower() == status);
            }

            if (!string.IsNullOrWhiteSpace(filter.BookingReference))
            {
                var reference = filter.BookingReference.Trim().ToLower();
                query = query.Where(b => b.BookingReference.ToLower().Contains(reference));
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(b => b.StartDate >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(b => b.EndDate <= filter.ToDate.Value);
            }

            if (filter.MinTotalPrice.HasValue)
            {
                query = query.Where(b => b.TotalPrice >= filter.MinTotalPrice.Value);
            }

            if (filter.MaxTotalPrice.HasValue)
            {
                query = query.Where(b => b.TotalPrice <= filter.MaxTotalPrice.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            query = (filter.SortBy?.Trim().ToLowerInvariant()) switch
            {
                "startdate" => filter.SortDescending ? query.OrderByDescending(b => b.StartDate) : query.OrderBy(b => b.StartDate),
                "totalprice" or "price" => filter.SortDescending ? query.OrderByDescending(b => b.TotalPrice) : query.OrderBy(b => b.TotalPrice),
                "status" => filter.SortDescending ? query.OrderByDescending(b => b.Status) : query.OrderBy(b => b.Status),
                _ => filter.SortDescending ? query.OrderBy(b => b.CreatedAt) : query.OrderByDescending(b => b.CreatedAt)
            };

            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResultDto<Booking>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<int> GetBookedHotelRoomsCountAsync(
            int hotelId,
            DateTime startDate,
            DateTime endDate,
            int? excludeBookingId = null,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Bookings
                .AsNoTracking()
                .Where(b =>
                    b.HotelId == hotelId &&
                    b.Status != "Cancelled" &&
                    b.StartDate < endDate &&
                    b.EndDate > startDate);

            if (excludeBookingId.HasValue)
            {
                query = query.Where(b => b.BookingId != excludeBookingId.Value);
            }

            return await query.SumAsync(b => b.RoomsCount ?? 1, cancellationToken);
        }

        public async Task<bool> HasOverlappingVehicleBookingAsync(
            int vehicleId,
            DateTime startDate,
            DateTime endDate,
            int? excludeBookingId = null,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Bookings
                .AsNoTracking()
                .Where(b =>
                    b.VehicleId == vehicleId &&
                    b.Status != "Cancelled" &&
                    b.StartDate < endDate &&
                    b.EndDate > startDate);

            if (excludeBookingId.HasValue)
            {
                query = query.Where(b => b.BookingId != excludeBookingId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<bool> HasOverlappingCustomerPackageBookingAsync(
            int customerId,
            int packageId,
            DateTime startDate,
            DateTime endDate,
            int? excludeBookingId = null,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Bookings
                .AsNoTracking()
                .Where(b =>
                    b.CustomerId == customerId &&
                    b.PackageId == packageId &&
                    b.Status != "Cancelled" &&
                    b.StartDate < endDate &&
                    b.EndDate > startDate);

            if (excludeBookingId.HasValue)
            {
                query = query.Where(b => b.BookingId != excludeBookingId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }
    }
}
