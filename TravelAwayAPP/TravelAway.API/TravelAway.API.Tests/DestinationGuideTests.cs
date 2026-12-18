using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TravelAway.API.Data;
using TravelAway.API.DTOs;
using TravelAway.API.Services;
using Xunit;

namespace TravelAway.API.Tests
{
    public class DestinationGuideTests : IClassFixture<ApiIntegrationTests.TravelAwayApiFactory>
    {
        private readonly ApiIntegrationTests.TravelAwayApiFactory _factory;

        public DestinationGuideTests(ApiIntegrationTests.TravelAwayApiFactory factory)
        {
            _factory = factory;
        }

        private static TravelAwayDbContext CreateInMemoryDb(string name)
        {
            var options = new DbContextOptionsBuilder<TravelAwayDbContext>()
                .UseInMemoryDatabase(name)
                .Options;
            return new TravelAwayDbContext(options);
        }

        [Fact]
        public async Task DestinationGuideSeeder_SeedsRichIdempotentGlobalGuidesAcrossAll9Sections()
        {
            await using var db = CreateInMemoryDb(nameof(DestinationGuideSeeder_SeedsRichIdempotentGlobalGuidesAcrossAll9Sections));

            var firstCount = await DestinationGuideSeeder.SeedAsync(db);
            var secondCount = await DestinationGuideSeeder.SeedAsync(db);

            Assert.True(firstCount >= 6, $"Expected at least 6 seeded guides, got {firstCount}");
            Assert.Equal(0, secondCount); // Idempotent

            var service = new DestinationGuideService(db);
            var summaries = await service.GetAllGuidesAsync();
            Assert.Contains(summaries, g => g.Slug == "phu-quoc");
            Assert.Contains(summaries, g => g.Slug == "cebu-bohol");
            Assert.Contains(summaries, g => g.Slug == "seoul-gangwon");
            Assert.Contains(summaries, g => g.Slug == "goa-hosur");
            Assert.Contains(summaries, g => g.Slug == "bali");
            Assert.Contains(summaries, g => g.Slug == "tokyo-kyoto");

            var phuQuoc = await service.GetGuideBySlugAsync("phu-quoc");
            Assert.NotNull(phuQuoc);
            Assert.NotEmpty(phuQuoc!.VisaByNationality);
            Assert.NotEmpty(phuQuoc.OfficialPortals);
            Assert.NotEmpty(phuQuoc.HubProcedures);
            Assert.NotEmpty(phuQuoc.TransitLegs);
            Assert.Contains(phuQuoc.TransitLegs, t => t.OperatorCategory.Contains("Government"));
            Assert.Contains(phuQuoc.TransitLegs, t => t.OperatorCategory.Contains("Private"));
            Assert.NotEmpty(phuQuoc.Restaurants);
            Assert.Contains(phuQuoc.Restaurants, r => r.DietaryTags.Contains("pure_veg"));
            Assert.Contains(phuQuoc.Restaurants, r => r.DietaryTags.Contains("jain"));
            Assert.Contains(phuQuoc.Restaurants, r => r.DietaryTags.Contains("vegan"));
            Assert.Contains(phuQuoc.Restaurants, r => r.DietaryTags.Contains("halal"));
            Assert.NotEmpty(phuQuoc.PhotoSpots);
            Assert.Contains(phuQuoc.PhotoSpots, p => p.Name.Contains("Kiss Bridge"));
            Assert.NotEmpty(phuQuoc.ScamAlerts);
            Assert.Contains(phuQuoc.PackingItems, p => p.Scope == "Universal");
            Assert.Contains(phuQuoc.PackingItems, p => p.Scope != "Universal");
            Assert.NotEmpty(phuQuoc.ShoppingItems);
            Assert.NotEmpty(phuQuoc.LocalFoods);
            Assert.True(phuQuoc.BudgetTemplate.StayPerNightInr > 0);

            // Fuzzy keyword matching: "Sunset Town" resolves directly to phu-quoc guide
            var matched = await service.GetGuideBySlugAsync("Sunset Town");
            Assert.NotNull(matched);
            Assert.Equal("phu-quoc", matched!.Slug);
        }

        [Fact]
        public async Task GuidesEndpoints_ReturnGuideList_FullGuideBySlug_And404ForUnknown()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<TravelAwayDbContext>();
                await DestinationGuideSeeder.SeedAsync(db);
            }

            var client = _factory.CreateClient();

            var listResp = await client.GetAsync("/api/guides");
            Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);
            var list = await listResp.Content.ReadFromJsonAsync<List<DestinationGuideSummaryDto>>();
            Assert.NotNull(list);
            Assert.True(list!.Count >= 6);

            var seoulResp = await client.GetAsync("/api/guides/seoul-gangwon");
            Assert.Equal(HttpStatusCode.OK, seoulResp.StatusCode);
            var seoul = await seoulResp.Content.ReadFromJsonAsync<DestinationGuideDetailDto>();
            Assert.NotNull(seoul);
            Assert.Equal("Seoul & Gangwon", seoul!.DestinationName);
            Assert.NotEmpty(seoul.HubProcedures);
            Assert.Contains(seoul.TransitLegs, t => t.ProviderName.Contains("AREX"));
            Assert.Contains(seoul.Restaurants, r => r.DietaryTags.Contains("jain"));

            var missingResp = await client.GetAsync("/api/guides/atlantis-nonexistent-slug");
            Assert.Equal(HttpStatusCode.NotFound, missingResp.StatusCode);
        }
    }
}
