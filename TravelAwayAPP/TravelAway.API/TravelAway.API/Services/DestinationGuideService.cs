using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TravelAway.API.Data;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Services
{
    public class DestinationGuideService : IDestinationGuideService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly TravelAwayDbContext _db;

        public DestinationGuideService(TravelAwayDbContext db)
        {
            _db = db;
        }

        public async Task<List<DestinationGuideSummaryDto>> GetAllGuidesAsync(CancellationToken ct = default)
        {
            var guides = await _db.DestinationGuides
                .AsNoTracking()
                .OrderBy(g => g.DestinationName)
                .Select(g => new DestinationGuideSummaryDto
                {
                    Id = g.Id,
                    Slug = g.Slug,
                    DestinationName = g.DestinationName,
                    Country = g.Country,
                    Region = g.Region,
                    HeroSubtitle = g.HeroSubtitle,
                    LocalCurrency = g.LocalCurrency,
                    BestSeasons = g.BestSeasons,
                    MatchKeywords = SplitCsv(g.MatchKeywords),
                    HubProcedureCount = g.HubProcedures.Count,
                    TransitLegCount = g.TransitLegs.Count,
                    RestaurantCount = g.Restaurants.Count,
                    PhotoSpotCount = g.PhotoSpots.Count,
                    ScamAlertCount = g.ScamAlerts.Count
                })
                .ToListAsync(ct);

            return guides;
        }

        public async Task<DestinationGuideDetailDto?> GetGuideBySlugAsync(string destinationSlug, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(destinationSlug))
            {
                return null;
            }

            var normalized = destinationSlug.Trim().ToLowerInvariant();
            var slugCandidate = normalized.Replace(' ', '-');

            var query = _db.DestinationGuides
                .AsNoTracking()
                .AsSplitQuery()
                .Include(g => g.HubProcedures)
                .Include(g => g.TransitLegs)
                .Include(g => g.Restaurants)
                .Include(g => g.PhotoSpots)
                .Include(g => g.ScamAlerts)
                .Include(g => g.PackingItems)
                .Include(g => g.ShoppingItems)
                .Include(g => g.LocalFoods);

            var guide = await query.FirstOrDefaultAsync(
                g => g.Slug.ToLower() == normalized || g.Slug.ToLower() == slugCandidate,
                ct);

            if (guide == null)
            {
                // Fallback match by destination name, country, or comma-separated match keywords
                var all = await query.ToListAsync(ct);
                guide = all.FirstOrDefault(g =>
                    g.DestinationName.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                    g.Country.Equals(normalized, StringComparison.OrdinalIgnoreCase) ||
                    SplitCsv(g.MatchKeywords).Any(k =>
                        k.Equals(normalized, StringComparison.OrdinalIgnoreCase) ||
                        normalized.Contains(k, StringComparison.OrdinalIgnoreCase) ||
                        k.Contains(normalized, StringComparison.OrdinalIgnoreCase)));
            }

            return guide == null ? null : MapDetail(guide);
        }

        private static DestinationGuideDetailDto MapDetail(DestinationGuide g)
        {
            return new DestinationGuideDetailDto
            {
                Id = g.Id,
                Slug = g.Slug,
                DestinationName = g.DestinationName,
                Country = g.Country,
                Region = g.Region,
                HeroSubtitle = g.HeroSubtitle,
                PassportValidityRule = g.PassportValidityRule,
                VisaSummary = g.VisaSummary,
                VisaByNationality = DeserializeOrDefault<List<NationalityVisaRuleDto>>(g.VisaByNationalityJson, new()),
                ArrivalCardNotes = g.ArrivalCardNotes,
                CustomsRules = g.CustomsRules,
                BestSeasons = g.BestSeasons,
                WeatherProfile = g.WeatherProfile,
                DressCode = g.DressCode,
                LocalCurrency = g.LocalCurrency,
                EmergencyNumbers = DeserializeOrDefault<EmergencyContactsDto>(g.EmergencyNumbersJson, new()),
                OfficialPortals = DeserializeOrDefault<List<OfficialPortalDto>>(g.OfficialPortalsJson, new()),
                HotelCheckInGuide = DeserializeOrDefault<HotelCheckInGuideDto>(g.HotelCheckInGuideJson, new()),
                Attractions = DeserializeOrDefault<List<GuideAttractionDto>>(g.AttractionsJson, new()),
                BudgetTemplate = DeserializeOrDefault<BudgetTemplateDto>(g.BudgetTemplateJson, new()),
                MatchKeywords = SplitCsv(g.MatchKeywords),
                UpdatedAt = g.UpdatedAt,

                HubProcedures = g.HubProcedures
                    .OrderBy(h => h.Id)
                    .Select(h => new HubProcedureDto
                    {
                        Id = h.Id,
                        HubName = h.HubName,
                        HubCode = h.HubCode,
                        HubType = h.HubType,
                        TransportMode = h.TransportMode,
                        FlowType = h.FlowType,
                        Title = h.Title,
                        CheckInWindow = h.CheckInWindow,
                        Steps = DeserializeOrDefault<List<string>>(h.StepsJson, new()),
                        BaggageNotes = h.BaggageNotes,
                        ImmigrationCustomsNotes = h.ImmigrationCustomsNotes,
                        ExitAndSimNotes = h.ExitAndSimNotes,
                        MinimumConnectionMinutes = h.MinimumConnectionMinutes
                    })
                    .ToList(),

                TransitLegs = g.TransitLegs
                    .OrderBy(t => t.Id)
                    .Select(t => new TransitLegDto
                    {
                        Id = t.Id,
                        RouteName = t.RouteName,
                        FromHub = t.FromHub,
                        ToArea = t.ToArea,
                        Mode = t.Mode,
                        OperatorCategory = t.OperatorCategory,
                        ProviderName = t.ProviderName,
                        EstimatedCostInr = t.EstimatedCostInr,
                        DurationMinutes = t.DurationMinutes,
                        LuggageFriendliness = t.LuggageFriendliness,
                        BoardingOrRentalPoint = t.BoardingOrRentalPoint,
                        BookingUrl = t.BookingUrl,
                        Notes = t.Notes
                    })
                    .ToList(),

                Restaurants = g.Restaurants
                    .OrderBy(r => r.Id)
                    .Select(r => new RestaurantDto
                    {
                        Id = r.Id,
                        Name = r.Name,
                        Area = r.Area,
                        DietaryTags = SplitCsv(r.DietaryTags).Select(t => t.ToLowerInvariant()).ToList(),
                        MustTryDishes = r.MustTryDishes,
                        PriceRangeInr = r.PriceRangeInr,
                        SafeEatingTip = r.SafeEatingTip,
                        MapLink = r.MapLink
                    })
                    .ToList(),

                PhotoSpots = g.PhotoSpots
                    .OrderBy(p => p.Id)
                    .Select(p => new PhotoSpotDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Area = p.Area,
                        Coordinates = p.Coordinates,
                        BestTimeOfDay = p.BestTimeOfDay,
                        LightingNote = p.LightingNote,
                        AngleTip = p.AngleTip,
                        CrowdAvoidanceWindow = p.CrowdAvoidanceWindow,
                        Tags = SplitCsv(p.Tags),
                        IsInstagramWorthy = p.IsInstagramWorthy
                    })
                    .ToList(),

                ScamAlerts = g.ScamAlerts
                    .OrderBy(s => s.Id)
                    .Select(s => new ScamAlertDto
                    {
                        Id = s.Id,
                        Title = s.Title,
                        RiskArea = s.RiskArea,
                        Severity = s.Severity,
                        HowItWorks = s.HowItWorks,
                        HowToAvoid = s.HowToAvoid,
                        WhatToSay = s.WhatToSay
                    })
                    .ToList(),

                PackingItems = g.PackingItems
                    .OrderBy(p => p.Id)
                    .Select(p => new PackingItemDto
                    {
                        Id = p.Id,
                        Scope = p.Scope,
                        Category = p.Category,
                        ItemName = p.ItemName,
                        WeatherCondition = p.WeatherCondition,
                        Reason = p.Reason,
                        IsEssential = p.IsEssential
                    })
                    .ToList(),

                ShoppingItems = g.ShoppingItems
                    .OrderBy(s => s.Id)
                    .Select(s => new ShoppingItemDto
                    {
                        Id = s.Id,
                        ItemName = s.ItemName,
                        Category = s.Category,
                        WhereToBuy = s.WhereToBuy,
                        PriceBenchmarkInr = s.PriceBenchmarkInr,
                        BargainingTip = s.BargainingTip,
                        TaxRefundNote = s.TaxRefundNote
                    })
                    .ToList(),

                LocalFoods = g.LocalFoods
                    .OrderBy(f => f.Id)
                    .Select(f => new LocalFoodDto
                    {
                        Id = f.Id,
                        DishName = f.DishName,
                        Description = f.Description,
                        DietaryTags = SplitCsv(f.DietaryTags).Select(t => t.ToLowerInvariant()).ToList(),
                        TypicalPriceInr = f.TypicalPriceInr,
                        WhereToTry = f.WhereToTry,
                        SafeEatingTip = f.SafeEatingTip
                    })
                    .ToList()
            };
        }

        private static T DeserializeOrDefault<T>(string? json, T fallback)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return fallback;
            }
            try
            {
                return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? fallback;
            }
            catch
            {
                return fallback;
            }
        }

        private static List<string> SplitCsv(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new List<string>();
            }
            return value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }
    }
}
