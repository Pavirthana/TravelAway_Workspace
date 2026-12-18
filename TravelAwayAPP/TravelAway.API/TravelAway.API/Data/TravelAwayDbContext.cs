using Microsoft.EntityFrameworkCore;
using TravelAway.API.Models;

namespace TravelAway.API.Data
{
    public class TravelAwayDbContext : DbContext
    {
        public TravelAwayDbContext(DbContextOptions<TravelAwayDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<Hotel> Hotels => Set<Hotel>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
        public DbSet<DestinationGuide> DestinationGuides => Set<DestinationGuide>();
        public DbSet<HubProcedure> HubProcedures => Set<HubProcedure>();
        public DbSet<TransitLeg> TransitLegs => Set<TransitLeg>();
        public DbSet<Restaurant> Restaurants => Set<Restaurant>();
        public DbSet<PhotoSpot> PhotoSpots => Set<PhotoSpot>();
        public DbSet<ScamAlert> ScamAlerts => Set<ScamAlert>();
        public DbSet<PackingItem> PackingItems => Set<PackingItem>();
        public DbSet<ShoppingItem> ShoppingItems => Set<ShoppingItem>();
        public DbSet<LocalFood> LocalFoods => Set<LocalFood>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(c => c.EmailId).IsUnique();
                entity.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.LastName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.EmailId).IsRequired().HasMaxLength(150);
                entity.Property(c => c.Role).HasDefaultValue("Customer");
            });

            modelBuilder.Entity<Package>(entity =>
            {
                entity.Property(p => p.Price).HasPrecision(18, 2);
                entity.Property(p => p.Rating).HasPrecision(3, 2);
                entity.Property(p => p.Tier).HasDefaultValue("Mid-Range");
                entity.HasIndex(p => p.PackageType);
                entity.HasIndex(p => p.Destination);
                entity.HasIndex(p => p.City);
                entity.HasIndex(p => p.Country);
                entity.HasIndex(p => p.Tier);
                entity.HasIndex(p => p.Price);
            });

            modelBuilder.Entity<Hotel>(entity =>
            {
                entity.Property(h => h.Price).HasPrecision(18, 2);
                entity.Property(h => h.GuestReviewScore).HasPrecision(3, 1);
                entity.Property(h => h.PropertyType).HasDefaultValue("Hotel");
                entity.HasIndex(h => h.City);
                entity.HasIndex(h => h.PropertyType);
                entity.HasIndex(h => h.Rating);
                entity.HasIndex(h => h.Price);
            });

            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.Property(v => v.RatePerHour).HasPrecision(18, 2);
                entity.Property(v => v.RatePerKm).HasPrecision(18, 2);
                entity.Property(v => v.PricePerDay).HasPrecision(18, 2);
                entity.Property(v => v.Rating).HasPrecision(3, 2);
                entity.Property(v => v.PricingUnit).HasDefaultValue("per day");
                entity.HasIndex(v => v.VehicleType);
                entity.HasIndex(v => v.City);
                entity.HasIndex(v => v.Origin);
                entity.HasIndex(v => v.Destination);
                entity.HasIndex(v => v.IsAvailable);
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasIndex(b => b.BookingReference).IsUnique();
                entity.HasIndex(b => b.CustomerId);
                entity.HasIndex(b => new { b.ItemType, b.ItemId });
                entity.HasIndex(b => new { b.StartDate, b.EndDate });
                entity.HasIndex(b => b.Status);

                entity.Property(b => b.ItemType).IsRequired().HasMaxLength(30);
                entity.Property(b => b.UnitPrice).HasPrecision(18, 2);
                entity.Property(b => b.ServiceFee).HasPrecision(18, 2);
                entity.Property(b => b.TaxAmount).HasPrecision(18, 2);
                entity.Property(b => b.DiscountAmount).HasPrecision(18, 2);
                entity.Property(b => b.TotalPrice).HasPrecision(18, 2);

                entity.HasOne(b => b.Customer)
                      .WithMany(c => c.Bookings)
                      .HasForeignKey(b => b.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Package)
                      .WithMany(p => p.Bookings)
                      .HasForeignKey(b => b.PackageId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(b => b.Hotel)
                      .WithMany(h => h.Bookings)
                      .HasForeignKey(b => b.HotelId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(b => b.Vehicle)
                      .WithMany(v => v.Bookings)
                      .HasForeignKey(b => b.VehicleId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasIndex(c => c.Status);
                entity.HasIndex(c => c.SubmittedAt);
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.Property(r => r.ItemType).IsRequired().HasMaxLength(30);
                entity.Property(r => r.Comment).IsRequired().HasMaxLength(2000);
                entity.HasIndex(r => new { r.ItemType, r.ItemId });
                entity.HasIndex(r => r.CustomerId);
                entity.HasIndex(r => r.CreatedAt);

                entity.HasOne(r => r.Customer)
                      .WithMany()
                      .HasForeignKey(r => r.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<WishlistItem>(entity =>
            {
                entity.Property(w => w.ItemType).IsRequired().HasMaxLength(30);
                entity.HasIndex(w => new { w.CustomerId, w.ItemType, w.ItemId }).IsUnique();
                entity.HasIndex(w => w.CustomerId);

                entity.HasOne(w => w.Customer)
                      .WithMany()
                      .HasForeignKey(w => w.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DestinationGuide>(entity =>
            {
                entity.HasIndex(g => g.Slug).IsUnique();
                entity.HasIndex(g => g.Country);
                entity.HasIndex(g => g.DestinationName);
            });

            modelBuilder.Entity<HubProcedure>(entity =>
            {
                entity.HasIndex(h => new { h.DestinationGuideId, h.TransportMode, h.FlowType });
                entity.HasOne(h => h.DestinationGuide)
                      .WithMany(g => g.HubProcedures)
                      .HasForeignKey(h => h.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TransitLeg>(entity =>
            {
                entity.Property(t => t.EstimatedCostInr).HasPrecision(18, 2);
                entity.HasIndex(t => new { t.DestinationGuideId, t.Mode, t.OperatorCategory });
                entity.HasOne(t => t.DestinationGuide)
                      .WithMany(g => g.TransitLegs)
                      .HasForeignKey(t => t.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.HasIndex(r => r.DestinationGuideId);
                entity.HasOne(r => r.DestinationGuide)
                      .WithMany(g => g.Restaurants)
                      .HasForeignKey(r => r.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PhotoSpot>(entity =>
            {
                entity.HasIndex(p => p.DestinationGuideId);
                entity.HasOne(p => p.DestinationGuide)
                      .WithMany(g => g.PhotoSpots)
                      .HasForeignKey(p => p.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ScamAlert>(entity =>
            {
                entity.HasIndex(s => s.DestinationGuideId);
                entity.HasOne(s => s.DestinationGuide)
                      .WithMany(g => g.ScamAlerts)
                      .HasForeignKey(s => s.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PackingItem>(entity =>
            {
                entity.HasIndex(p => new { p.DestinationGuideId, p.Scope });
                entity.HasOne(p => p.DestinationGuide)
                      .WithMany(g => g.PackingItems)
                      .HasForeignKey(p => p.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ShoppingItem>(entity =>
            {
                entity.Property(s => s.PriceBenchmarkInr).HasPrecision(18, 2);
                entity.HasIndex(s => s.DestinationGuideId);
                entity.HasOne(s => s.DestinationGuide)
                      .WithMany(g => g.ShoppingItems)
                      .HasForeignKey(s => s.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<LocalFood>(entity =>
            {
                entity.Property(f => f.TypicalPriceInr).HasPrecision(18, 2);
                entity.HasIndex(f => f.DestinationGuideId);
                entity.HasOne(f => f.DestinationGuide)
                      .WithMany(g => g.LocalFoods)
                      .HasForeignKey(f => f.DestinationGuideId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}