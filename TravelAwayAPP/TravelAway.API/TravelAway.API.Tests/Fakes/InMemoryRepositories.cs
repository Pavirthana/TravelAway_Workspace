using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Tests.Fakes
{
    internal abstract class InMemoryRepository<T> : IRepository<T> where T : class
    {
        protected readonly List<T> Items = new();

        public int SaveChangesCallCount { get; private set; }

        public IReadOnlyList<T> StoredItems => Items;

        protected abstract int GetId(T entity);
        protected abstract void SetId(T entity, int id);

        public void Seed(params T[] entities)
        {
            foreach (var entity in entities)
            {
                if (GetId(entity) <= 0)
                {
                    var nextId = Items.Count == 0 ? 1 : Items.Max(GetId) + 1;
                    SetId(entity, nextId);
                }

                Items.Add(entity);
            }
        }

        public IQueryable<T> Query(bool asNoTracking = true) => Items.AsQueryable();

        public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<T>>(Items.ToList());

        public Task<IReadOnlyList<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            var compiled = predicate.Compile();
            return Task.FromResult<IReadOnlyList<T>>(Items.Where(compiled).ToList());
        }

        public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.FirstOrDefault(e => GetId(e) == id));

        public Task<bool> ExistsAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            var compiled = predicate.Compile();
            return Task.FromResult(Items.Any(compiled));
        }

        public Task<int> CountAsync(
            Expression<Func<T, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            if (predicate == null)
            {
                return Task.FromResult(Items.Count);
            }

            var compiled = predicate.Compile();
            return Task.FromResult(Items.Count(compiled));
        }

        public Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            if (GetId(entity) <= 0)
            {
                var nextId = Items.Count == 0 ? 1 : Items.Max(GetId) + 1;
                SetId(entity, nextId);
            }

            Items.Add(entity);
            return Task.CompletedTask;
        }

        public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            foreach (var entity in entities)
            {
                await AddAsync(entity, cancellationToken);
            }
        }

        public void Update(T entity)
        {
            var idx = Items.FindIndex(e => GetId(e) == GetId(entity));
            if (idx >= 0)
            {
                Items[idx] = entity;
            }
        }

        public void Delete(T entity)
        {
            Items.RemoveAll(e => GetId(e) == GetId(entity));
        }

        public Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCallCount++;
            return Task.FromResult(true);
        }
    }

    internal sealed class FakeCustomerRepository : InMemoryRepository<Customer>, ICustomerRepository
    {
        protected override int GetId(Customer entity) => entity.CustomerId;
        protected override void SetId(Customer entity, int id) => entity.CustomerId = id;

        public Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var normalized = email.Trim();
            return Task.FromResult(Items.FirstOrDefault(c =>
                string.Equals(c.EmailId, normalized, StringComparison.OrdinalIgnoreCase)));
        }

        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            var normalized = email.Trim();
            return Task.FromResult(Items.Any(c =>
                string.Equals(c.EmailId, normalized, StringComparison.OrdinalIgnoreCase)));
        }

        public Task<Customer?> GetWithBookingsAsync(int customerId, CancellationToken cancellationToken = default) =>
            GetByIdAsync(customerId, cancellationToken);

        public Task<IReadOnlyList<Customer>> SearchAsync(string? searchTerm, CancellationToken cancellationToken = default)
        {
            IEnumerable<Customer> query = Items;
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(c =>
                    c.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.EmailId.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            return Task.FromResult<IReadOnlyList<Customer>>(query.ToList());
        }
    }

    internal sealed class FakePackageRepository : InMemoryRepository<Package>, IPackageRepository
    {
        protected override int GetId(Package entity) => entity.PackageId;
        protected override void SetId(Package entity, int id) => entity.PackageId = id;

        public Task<IReadOnlyList<Package>> GetByTypeAsync(string? packageType, CancellationToken cancellationToken = default)
        {
            IEnumerable<Package> query = Items;
            if (!string.IsNullOrWhiteSpace(packageType))
            {
                query = query.Where(p => string.Equals(p.PackageType, packageType.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return Task.FromResult<IReadOnlyList<Package>>(query.ToList());
        }

        public Task<IReadOnlyList<Package>> GetFeaturedAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Package>>(Items.Where(p => p.IsFeatured && p.IsActive).ToList());

        public Task<PagedResultDto<Package>> SearchAsync(PackageFilterDto filter, CancellationToken cancellationToken = default)
        {
            var items = Items.ToList();
            return Task.FromResult(new PagedResultDto<Package>
            {
                Items = items,
                TotalCount = items.Count,
                Page = filter.Page,
                PageSize = filter.PageSize
            });
        }
    }

    internal sealed class FakeHotelRepository : InMemoryRepository<Hotel>, IHotelRepository
    {
        protected override int GetId(Hotel entity) => entity.HotelId;
        protected override void SetId(Hotel entity, int id) => entity.HotelId = id;

        public Task<IReadOnlyList<Hotel>> GetByCityAsync(string city, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Hotel>>(Items
                .Where(h => string.Equals(h.City, city.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList());

        public Task<PagedResultDto<Hotel>> SearchAsync(HotelFilterDto filter, CancellationToken cancellationToken = default)
        {
            var items = Items.ToList();
            return Task.FromResult(new PagedResultDto<Hotel>
            {
                Items = items,
                TotalCount = items.Count,
                Page = filter.Page,
                PageSize = filter.PageSize
            });
        }
    }

    internal sealed class FakeVehicleRepository : InMemoryRepository<Vehicle>, IVehicleRepository
    {
        protected override int GetId(Vehicle entity) => entity.VehicleId;
        protected override void SetId(Vehicle entity, int id) => entity.VehicleId = id;

        public Task<IReadOnlyList<Vehicle>> GetAvailableAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Vehicle>>(Items.Where(v => v.IsAvailable).ToList());

        public Task<PagedResultDto<Vehicle>> SearchAsync(VehicleFilterDto filter, CancellationToken cancellationToken = default)
        {
            var items = Items.ToList();
            return Task.FromResult(new PagedResultDto<Vehicle>
            {
                Items = items,
                TotalCount = items.Count,
                Page = filter.Page,
                PageSize = filter.PageSize
            });
        }
    }

    internal sealed class FakeBookingRepository : InMemoryRepository<Booking>, IBookingRepository
    {
        protected override int GetId(Booking entity) => entity.BookingId;
        protected override void SetId(Booking entity, int id) => entity.BookingId = id;

        public Task<Booking?> GetByIdWithDetailsAsync(int bookingId, CancellationToken cancellationToken = default) =>
            GetByIdAsync(bookingId, cancellationToken);

        public Task<Booking?> GetByReferenceAsync(string bookingReference, CancellationToken cancellationToken = default)
        {
            var normalized = bookingReference.Trim();
            return Task.FromResult(Items.FirstOrDefault(b =>
                string.Equals(b.BookingReference, normalized, StringComparison.OrdinalIgnoreCase)));
        }

        public Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Booking>>(Items
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.CreatedAt)
                .ToList());

        public Task<PagedResultDto<Booking>> SearchAsync(BookingFilterDto filter, CancellationToken cancellationToken = default)
        {
            var items = Items.ToList();
            return Task.FromResult(new PagedResultDto<Booking>
            {
                Items = items,
                TotalCount = items.Count,
                Page = filter.Page,
                PageSize = filter.PageSize
            });
        }

        public Task<int> GetBookedHotelRoomsCountAsync(
            int hotelId,
            DateTime startDate,
            DateTime endDate,
            int? excludeBookingId = null,
            CancellationToken cancellationToken = default)
        {
            var booked = Items
                .Where(b => b.HotelId == hotelId &&
                            !string.Equals(b.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                            (!excludeBookingId.HasValue || b.BookingId != excludeBookingId.Value) &&
                            b.StartDate < endDate &&
                            b.EndDate > startDate)
                .Sum(b => b.RoomsCount ?? 1);

            return Task.FromResult(booked);
        }

        public Task<bool> HasOverlappingVehicleBookingAsync(
            int vehicleId,
            DateTime startDate,
            DateTime endDate,
            int? excludeBookingId = null,
            CancellationToken cancellationToken = default)
        {
            var overlap = Items.Any(b =>
                b.VehicleId == vehicleId &&
                !string.Equals(b.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                (!excludeBookingId.HasValue || b.BookingId != excludeBookingId.Value) &&
                b.StartDate < endDate &&
                b.EndDate > startDate);

            return Task.FromResult(overlap);
        }

        public Task<bool> HasOverlappingCustomerPackageBookingAsync(
            int customerId,
            int packageId,
            DateTime startDate,
            DateTime endDate,
            int? excludeBookingId = null,
            CancellationToken cancellationToken = default)
        {
            var overlap = Items.Any(b =>
                b.CustomerId == customerId &&
                b.PackageId == packageId &&
                !string.Equals(b.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                (!excludeBookingId.HasValue || b.BookingId != excludeBookingId.Value) &&
                b.StartDate < endDate &&
                b.EndDate > startDate);

            return Task.FromResult(overlap);
        }
    }

    internal sealed class FakeContactRepository : InMemoryRepository<Contact>, IContactRepository
    {
        protected override int GetId(Contact entity) => entity.ContactId;
        protected override void SetId(Contact entity, int id) => entity.ContactId = id;

        public Task<IReadOnlyList<Contact>> GetByStatusAsync(string status, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Contact>>(Items
                .Where(c => string.Equals(c.Status, status.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList());
    }

    internal sealed class FakeReviewRepository : InMemoryRepository<Review>, IReviewRepository
    {
        protected override int GetId(Review entity) => entity.Id;
        protected override void SetId(Review entity, int id) => entity.Id = id;

        public Task<IReadOnlyList<Review>> GetByItemAsync(
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default)
        {
            var matches = Items
                .Where(r => string.Equals(r.ItemType, itemType.Trim(), StringComparison.OrdinalIgnoreCase) &&
                            r.ItemId == itemId)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .ToList();

            return Task.FromResult<IReadOnlyList<Review>>(matches);
        }
    }

    internal sealed class FakeWishlistRepository : InMemoryRepository<WishlistItem>, IWishlistRepository
    {
        protected override int GetId(WishlistItem entity) => entity.Id;
        protected override void SetId(WishlistItem entity, int id) => entity.Id = id;

        public Task<IReadOnlyList<WishlistItem>> GetByCustomerAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            var matches = Items
                .Where(w => w.CustomerId == customerId)
                .OrderByDescending(w => w.CreatedAt)
                .ThenByDescending(w => w.Id)
                .ToList();

            return Task.FromResult<IReadOnlyList<WishlistItem>>(matches);
        }

        public Task<WishlistItem?> FindByCustomerAndItemAsync(
            int customerId,
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default)
        {
            var match = Items.FirstOrDefault(w =>
                w.CustomerId == customerId &&
                string.Equals(w.ItemType, itemType.Trim(), StringComparison.OrdinalIgnoreCase) &&
                w.ItemId == itemId);

            return Task.FromResult(match);
        }
    }
}
