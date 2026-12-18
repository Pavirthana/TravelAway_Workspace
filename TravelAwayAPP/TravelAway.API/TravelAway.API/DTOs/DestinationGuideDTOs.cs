namespace TravelAway.API.DTOs
{
    public class DestinationGuideSummaryDto
    {
        public int Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string DestinationName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string HeroSubtitle { get; set; } = string.Empty;
        public string LocalCurrency { get; set; } = string.Empty;
        public string BestSeasons { get; set; } = string.Empty;
        public List<string> MatchKeywords { get; set; } = new();
        public int HubProcedureCount { get; set; }
        public int TransitLegCount { get; set; }
        public int RestaurantCount { get; set; }
        public int PhotoSpotCount { get; set; }
        public int ScamAlertCount { get; set; }
    }

    public class DestinationGuideDetailDto
    {
        public int Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string DestinationName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string HeroSubtitle { get; set; } = string.Empty;
        public string PassportValidityRule { get; set; } = string.Empty;
        public string VisaSummary { get; set; } = string.Empty;
        public List<NationalityVisaRuleDto> VisaByNationality { get; set; } = new();
        public string ArrivalCardNotes { get; set; } = string.Empty;
        public string CustomsRules { get; set; } = string.Empty;
        public string BestSeasons { get; set; } = string.Empty;
        public string WeatherProfile { get; set; } = string.Empty;
        public string DressCode { get; set; } = string.Empty;
        public string LocalCurrency { get; set; } = string.Empty;
        public EmergencyContactsDto EmergencyNumbers { get; set; } = new();
        public List<OfficialPortalDto> OfficialPortals { get; set; } = new();
        public HotelCheckInGuideDto HotelCheckInGuide { get; set; } = new();
        public List<GuideAttractionDto> Attractions { get; set; } = new();
        public BudgetTemplateDto BudgetTemplate { get; set; } = new();
        public List<string> MatchKeywords { get; set; } = new();
        public DateTime UpdatedAt { get; set; }

        public List<HubProcedureDto> HubProcedures { get; set; } = new();
        public List<TransitLegDto> TransitLegs { get; set; } = new();
        public List<RestaurantDto> Restaurants { get; set; } = new();
        public List<PhotoSpotDto> PhotoSpots { get; set; } = new();
        public List<ScamAlertDto> ScamAlerts { get; set; } = new();
        public List<PackingItemDto> PackingItems { get; set; } = new();
        public List<ShoppingItemDto> ShoppingItems { get; set; } = new();
        public List<LocalFoodDto> LocalFoods { get; set; } = new();
    }

    public class NationalityVisaRuleDto
    {
        public string Nationality { get; set; } = string.Empty;
        public string VisaType { get; set; } = string.Empty;
        public string MaxStay { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string OfficialPortalUrl { get; set; } = string.Empty;
    }

    public class EmergencyContactsDto
    {
        public string Police { get; set; } = string.Empty;
        public string Ambulance { get; set; } = string.Empty;
        public string TouristPolice { get; set; } = string.Empty;
        public string EmbassyNotes { get; set; } = string.Empty;
    }

    public class OfficialPortalDto
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsOfficialGovernment { get; set; }
    }

    public class HotelCheckInGuideDto
    {
        public string StandardCheckIn { get; set; } = "14:00 - 15:00";
        public string StandardCheckOut { get; set; } = "11:00 - 12:00";
        public string EarlyDropAndLuggageRules { get; set; } = string.Empty;
        public string DepositExpectation { get; set; } = string.Empty;
        public string IdPassportPolicy { get; set; } = string.Empty;
        public string WifiAndPowerNotes { get; set; } = string.Empty;
        public string LocalTaxesAndFees { get; set; } = string.Empty;
    }

    public class GuideAttractionDto
    {
        public string Name { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string BookingPlatform { get; set; } = string.Empty;
        public string BookingUrl { get; set; } = string.Empty;
        public decimal EstimatedTicketInr { get; set; }
        public string AdvanceBookingAlert { get; set; } = string.Empty;
        public string TimeSlots { get; set; } = string.Empty;
        public string CancellationPolicy { get; set; } = string.Empty;
        public bool IsNearbyFreeTimeSpot { get; set; }
    }

    public class BudgetTemplateDto
    {
        public int DefaultDays { get; set; } = 5;
        public decimal FlightsOrIntercityInr { get; set; }
        public decimal StayPerNightInr { get; set; }
        public decimal LocalTransitPerDayInr { get; set; }
        public decimal FoodPerDayInr { get; set; }
        public decimal AttractionTicketsInr { get; set; }
        public decimal SimOrEsimInr { get; set; }
        public decimal ShoppingInr { get; set; }
        public decimal ContingencyPercent { get; set; } = 10;
    }

    public class HubProcedureDto
    {
        public int Id { get; set; }
        public string HubName { get; set; } = string.Empty;
        public string HubCode { get; set; } = string.Empty;
        public string HubType { get; set; } = string.Empty;
        public string TransportMode { get; set; } = string.Empty;
        public string FlowType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string CheckInWindow { get; set; } = string.Empty;
        public List<string> Steps { get; set; } = new();
        public string BaggageNotes { get; set; } = string.Empty;
        public string ImmigrationCustomsNotes { get; set; } = string.Empty;
        public string ExitAndSimNotes { get; set; } = string.Empty;
        public int? MinimumConnectionMinutes { get; set; }
    }

    public class TransitLegDto
    {
        public int Id { get; set; }
        public string RouteName { get; set; } = string.Empty;
        public string FromHub { get; set; } = string.Empty;
        public string ToArea { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public string OperatorCategory { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public decimal EstimatedCostInr { get; set; }
        public int DurationMinutes { get; set; }
        public string LuggageFriendliness { get; set; } = string.Empty;
        public string BoardingOrRentalPoint { get; set; } = string.Empty;
        public string? BookingUrl { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class RestaurantDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public List<string> DietaryTags { get; set; } = new();
        public string MustTryDishes { get; set; } = string.Empty;
        public string PriceRangeInr { get; set; } = string.Empty;
        public string SafeEatingTip { get; set; } = string.Empty;
        public string? MapLink { get; set; }
    }

    public class PhotoSpotDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Coordinates { get; set; } = string.Empty;
        public string BestTimeOfDay { get; set; } = string.Empty;
        public string LightingNote { get; set; } = string.Empty;
        public string AngleTip { get; set; } = string.Empty;
        public string CrowdAvoidanceWindow { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public bool IsInstagramWorthy { get; set; }
    }

    public class ScamAlertDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string RiskArea { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string HowItWorks { get; set; } = string.Empty;
        public string HowToAvoid { get; set; } = string.Empty;
        public string WhatToSay { get; set; } = string.Empty;
    }

    public class PackingItemDto
    {
        public int Id { get; set; }
        public string Scope { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string WeatherCondition { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public bool IsEssential { get; set; }
    }

    public class ShoppingItemDto
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string WhereToBuy { get; set; } = string.Empty;
        public decimal PriceBenchmarkInr { get; set; }
        public string BargainingTip { get; set; } = string.Empty;
        public string TaxRefundNote { get; set; } = string.Empty;
    }

    public class LocalFoodDto
    {
        public int Id { get; set; }
        public string DishName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> DietaryTags { get; set; } = new();
        public decimal TypicalPriceInr { get; set; }
        public string WhereToTry { get; set; } = string.Empty;
        public string SafeEatingTip { get; set; } = string.Empty;
    }
}
