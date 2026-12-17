using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using TravelAway.API.Data;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Verifies database connectivity via EF Core DbContext for the /health readiness endpoint.
    /// </summary>
    public sealed class DatabaseHealthCheck : IHealthCheck
    {
        private readonly TravelAwayDbContext _dbContext;

        public DatabaseHealthCheck(TravelAwayDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
                if (canConnect)
                {
                    return HealthCheckResult.Healthy(
                        "Database connection succeeded.",
                        new Dictionary<string, object> { ["provider"] = _dbContext.Database.ProviderName ?? "Unknown" });
                }

                return HealthCheckResult.Unhealthy("Database connection returned false.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Database connectivity check failed.", ex);
            }
        }
    }
}
