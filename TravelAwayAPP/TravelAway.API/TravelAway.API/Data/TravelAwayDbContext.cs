using Microsoft.EntityFrameworkCore;
using TravelAway.API.Models;

namespace TravelAway.API.Data
{
    public class TravelAwayDbContext : DbContext
    {
        public TravelAwayDbContext(DbContextOptions<TravelAwayDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Customer>().HasIndex(c => c.EmailId).IsUnique();
        }
    }
}