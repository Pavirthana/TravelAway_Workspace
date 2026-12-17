using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TravelAway.API.Data
{
    /// <summary>
    /// Design-time factory for EF Core tooling (dotnet ef migrations add / database update)
    /// so schema migrations run cleanly without requiring runtime JWT secrets.
    /// </summary>
    public sealed class TravelAwayDbContextFactory : IDesignTimeDbContextFactory<TravelAwayDbContext>
    {
        public TravelAwayDbContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Server=(localdb)\\mssqllocaldb;Database=TravelAwayDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

            var optionsBuilder = new DbContextOptionsBuilder<TravelAwayDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new TravelAwayDbContext(optionsBuilder.Options);
        }
    }
}
