using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAway.API.Models
{
    [Table("DestinationGuides")]
    public class DestinationGuide
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Slug { get; set; } = string.Empty;

        [Required, MaxLength(160)]
        public string DestinationName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Country { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Region { get; set; } = string.Empty;

        [MaxLength(500)]
        public string HeroSubtitle { get; set; } = string.Empty;

        [MaxLength(400)]
        public string PassportValidityRule { get; set; } = "Passport valid for at least 6 months beyond arrival date with 2+ blank pages.";

        [MaxLength(1500)]
        public string VisaSummary { get; set; } = string.Empty;

        /// <summary>JSON array of nationality-specific visa rules (e.g. India, South Korea, Philippines, USA, EU, Singapore).</summary>
        public string VisaByNationalityJson { get; set; } = "[]";

        [MaxLength(800)]
        public string ArrivalCardNotes { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string CustomsRules { get; set; } = string.Empty;

        [MaxLength(300)]
        public string BestSeasons { get; set; } = string.Empty;

        [MaxLength(600)]
        public string WeatherProfile { get; set; } = string.Empty;

        [MaxLength(500)]
        public string DressCode { get; set; } = string.Empty;

        [MaxLength(40)]
        public string LocalCurrency { get; set; } = "USD";

        /// <summary>JSON object with police, ambulance, touristPolice, embassyNotes.</summary>
        public string EmergencyNumbersJson { get; set; } = "{}";

        /// <summary>JSON array of official government portals & trusted booking apps (Klook, rail, ferry, transit).</summary>
        public string OfficialPortalsJson { get; set; } = "[]";

        /// <summary>JSON object detailing check-in/out times, early drop, luggage storage, deposit, ID scan, Wi-Fi, local taxes.</summary>
        public string HotelCheckInGuideJson { get; set; } = "{}";

        /// <summary>JSON array of curated attractions, nearby hotel free-time spots, ticket booking links, advance alerts.</summary>
        public string AttractionsJson { get; set; } = "[]";

        /// <summary>JSON object with realistic base INR daily/trip estimates (flights, stays, transit, food, tickets, sim, shopping).</summary>
        public string BudgetTemplateJson { get; set; } = "{}";

        /// <summary>Comma-separated city/destination keywords used to match packages, stays, and vehicles to this guide.</summary>
        [MaxLength(500)]
        public string MatchKeywords { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<HubProcedure> HubProcedures { get; set; } = new List<HubProcedure>();
        public ICollection<TransitLeg> TransitLegs { get; set; } = new List<TransitLeg>();
        public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
        public ICollection<PhotoSpot> PhotoSpots { get; set; } = new List<PhotoSpot>();
        public ICollection<ScamAlert> ScamAlerts { get; set; } = new List<ScamAlert>();
        public ICollection<PackingItem> PackingItems { get; set; } = new List<PackingItem>();
        public ICollection<ShoppingItem> ShoppingItems { get; set; } = new List<ShoppingItem>();
        public ICollection<LocalFood> LocalFoods { get; set; } = new List<LocalFood>();
    }

    [Table("HubProcedures")]
    public class HubProcedure
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        [Required, MaxLength(160)]
        public string HubName { get; set; } = string.Empty;

        [MaxLength(30)]
        public string HubCode { get; set; } = string.Empty;

        /// <summary>Airport, Train Station, Bus Terminal, Ferry Port.</summary>
        [Required, MaxLength(50)]
        public string HubType { get; set; } = "Airport";

        /// <summary>Flight, Train, Bus, Ferry.</summary>
        [Required, MaxLength(40)]
        public string TransportMode { get; set; } = "Flight";

        /// <summary>
        /// DepartureInternational, DepartureDomestic, ArrivalInternational,
        /// ArrivalDomestic, TransitSamePnr, TransitSelfTransfer.
        /// </summary>
        [Required, MaxLength(50)]
        public string FlowType { get; set; } = "ArrivalInternational";

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(200)]
        public string CheckInWindow { get; set; } = string.Empty;

        /// <summary>JSON array of ordered step-by-step instructions.</summary>
        public string StepsJson { get; set; } = "[]";

        [MaxLength(800)]
        public string BaggageNotes { get; set; } = string.Empty;

        [MaxLength(800)]
        public string ImmigrationCustomsNotes { get; set; } = string.Empty;

        [MaxLength(800)]
        public string ExitAndSimNotes { get; set; } = string.Empty;

        public int? MinimumConnectionMinutes { get; set; }
    }

    [Table("TransitLegs")]
    public class TransitLeg
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        [Required, MaxLength(180)]
        public string RouteName { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string FromHub { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string ToArea { get; set; } = string.Empty;

        /// <summary>Public Bus, Metro/Train, Ferry, Private Car/Taxi, Ride-Hailing, Motorbike/Scooter, E-Bike, Bicycle/Cycle, Walk.</summary>
        [Required, MaxLength(60)]
        public string Mode { get; set; } = "Public Bus";

        /// <summary>Government / Public vs Private / Rental.</summary>
        [Required, MaxLength(40)]
        public string OperatorCategory { get; set; } = "Government / Public";

        [MaxLength(140)]
        public string ProviderName { get; set; } = string.Empty;

        public decimal EstimatedCostInr { get; set; }

        public int DurationMinutes { get; set; }

        [MaxLength(80)]
        public string LuggageFriendliness { get; set; } = "Good (2 large suitcases)";

        [MaxLength(300)]
        public string BoardingOrRentalPoint { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? BookingUrl { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    [Table("Restaurants")]
    public class Restaurant
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        [Required, MaxLength(160)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(120)]
        public string Area { get; set; } = string.Empty;

        /// <summary>Comma-separated normalized tags: pure_veg, jain, vegan, halal, non_veg, seafood, asian, street_food, allergy_friendly.</summary>
        [Required, MaxLength(300)]
        public string DietaryTags { get; set; } = string.Empty;

        [MaxLength(300)]
        public string MustTryDishes { get; set; } = string.Empty;

        [MaxLength(100)]
        public string PriceRangeInr { get; set; } = string.Empty;

        [MaxLength(500)]
        public string SafeEatingTip { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? MapLink { get; set; }
    }

    [Table("PhotoSpots")]
    public class PhotoSpot
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        [Required, MaxLength(180)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(140)]
        public string Area { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Coordinates { get; set; } = string.Empty;

        [MaxLength(120)]
        public string BestTimeOfDay { get; set; } = "Sunset / Golden Hour";

        [MaxLength(300)]
        public string LightingNote { get; set; } = string.Empty;

        [MaxLength(400)]
        public string AngleTip { get; set; } = string.Empty;

        [MaxLength(200)]
        public string CrowdAvoidanceWindow { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Tags { get; set; } = string.Empty;

        public bool IsInstagramWorthy { get; set; } = true;
    }

    [Table("ScamAlerts")]
    public class ScamAlert
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        [Required, MaxLength(180)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(140)]
        public string RiskArea { get; set; } = string.Empty;

        /// <summary>High, Medium, Low.</summary>
        [MaxLength(20)]
        public string Severity { get; set; } = "High";

        [Required, MaxLength(600)]
        public string HowItWorks { get; set; } = string.Empty;

        [Required, MaxLength(600)]
        public string HowToAvoid { get; set; } = string.Empty;

        [MaxLength(400)]
        public string WhatToSay { get; set; } = string.Empty;
    }

    [Table("PackingItems")]
    public class PackingItem
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        /// <summary>Universal vs WeatherSpecific vs DestinationSpecific.</summary>
        [Required, MaxLength(40)]
        public string Scope { get; set; } = "Universal";

        [MaxLength(80)]
        public string Category { get; set; } = "Documents";

        [Required, MaxLength(160)]
        public string ItemName { get; set; } = string.Empty;

        [MaxLength(120)]
        public string WeatherCondition { get; set; } = "All Conditions";

        [MaxLength(400)]
        public string Reason { get; set; } = string.Empty;

        public bool IsEssential { get; set; } = true;
    }

    [Table("ShoppingItems")]
    public class ShoppingItem
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        [Required, MaxLength(160)]
        public string ItemName { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Category { get; set; } = "Souvenir";

        [MaxLength(200)]
        public string WhereToBuy { get; set; } = string.Empty;

        public decimal PriceBenchmarkInr { get; set; }

        [MaxLength(400)]
        public string BargainingTip { get; set; } = string.Empty;

        [MaxLength(400)]
        public string TaxRefundNote { get; set; } = string.Empty;
    }

    [Table("LocalFoods")]
    public class LocalFood
    {
        [Key]
        public int Id { get; set; }

        public int DestinationGuideId { get; set; }
        public DestinationGuide? DestinationGuide { get; set; }

        [Required, MaxLength(160)]
        public string DishName { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(250)]
        public string DietaryTags { get; set; } = string.Empty;

        public decimal TypicalPriceInr { get; set; }

        [MaxLength(200)]
        public string WhereToTry { get; set; } = string.Empty;

        [MaxLength(400)]
        public string SafeEatingTip { get; set; } = string.Empty;
    }
}
