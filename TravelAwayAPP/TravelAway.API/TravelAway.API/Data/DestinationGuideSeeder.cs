using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TravelAway.API.DTOs;
using TravelAway.API.Models;

namespace TravelAway.API.Data
{
    /// <summary>
    /// Idempotent seeder for End-to-End Door-to-Door Trip Companion guides across global destinations.
    /// Each guide includes nationality visa rules, hub departure/arrival/transit procedures, government vs rental
    /// transit options, hotel check-in rules, attractions &amp; photo spots, dietary-tagged restaurants &amp; local foods,
    /// universal + weather packing lists, scam alerts, shopping benchmarks, and multi-currency budget templates.
    /// </summary>
    public static class DestinationGuideSeeder
    {
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static async Task<int> SeedAsync(
            TravelAwayDbContext context,
            ILogger? logger = null,
            CancellationToken ct = default)
        {
            var existingSlugs = new HashSet<string>(
                await context.DestinationGuides.AsNoTracking().Select(g => g.Slug).ToListAsync(ct),
                StringComparer.OrdinalIgnoreCase);

            var guidesToAdd = BuildAllGuides()
                .Where(g => !existingSlugs.Contains(g.Slug))
                .ToList();

            if (guidesToAdd.Count == 0)
            {
                return 0;
            }

            await context.DestinationGuides.AddRangeAsync(guidesToAdd, ct);
            await context.SaveChangesAsync(ct);

            logger?.LogInformation("Seeded {Count} Door-to-Door Trip Companion destination guides.", guidesToAdd.Count);
            return guidesToAdd.Count;
        }

        private static string ToJson<T>(T value) => JsonSerializer.Serialize(value, JsonOpts);

        private static List<PackingItem> BuildUniversalPackingItems() => new()
        {
            new() { Scope = "Universal", Category = "Documents", ItemName = "Passport (6+ months validity) + 2 printed copies & digital PDFs", WeatherCondition = "All Conditions", Reason = "Required for airline check-in, immigration, hotel registration, and SIM KYC.", IsEssential = true },
            new() { Scope = "Universal", Category = "Documents", ItemName = "Flight e-tickets, hotel vouchers, travel insurance & e-Visa / ETA printouts", WeatherCondition = "All Conditions", Reason = "Immigration officers frequently ask for return ticket and stay confirmation offline.", IsEssential = true },
            new() { Scope = "Universal", Category = "Electronics", ItemName = "Universal travel adapter (Type A/C/G) + 10,000–20,000 mAh power bank (carry-on only)", WeatherCondition = "All Conditions", Reason = "Power banks MUST be carried in cabin baggage (<100Wh); never pack in checked bags.", IsEssential = true },
            new() { Scope = "Universal", Category = "Navigation & Money", ItemName = "Offline Google Maps downloaded + backup debit/credit card + small local cash", WeatherCondition = "All Conditions", Reason = "Essential for islands, rural highways, ferries, and cash-only street stalls.", IsEssential = true },
            new() { Scope = "Universal", Category = "Health", ItemName = "Basic med kit (ORS electrolytes, motion-sickness tabs, painkiller, band-aids, hand sanitizer)", WeatherCondition = "All Conditions", Reason = "Crucial for boat/ferry crossings, spicy street food, and long transit days.", IsEssential = true },
            new() { Scope = "Universal", Category = "Hydration", ItemName = "Collapsible reusable water bottle (empty before airport security)", WeatherCondition = "All Conditions", Reason = "Refill after airport security and save plastic across day tours.", IsEssential = false }
        };

        private static List<DestinationGuide> BuildAllGuides() => new()
        {
            BuildPhuQuocGuide(),
            BuildCebuBoholGuide(),
            BuildSeoulGangwonGuide(),
            BuildGoaHosurGuide(),
            BuildBaliGuide(),
            BuildTokyoKyotoGuide()
        };

        private static DestinationGuide BuildPhuQuocGuide()
        {
            var packing = BuildUniversalPackingItems();
            packing.AddRange(new PackingItem[]
            {
                new() { Scope = "WeatherSpecific", Category = "Wardrobe", ItemName = "Breathable linen/cotton outfits + swimwear + quick-dry cover-up", WeatherCondition = "26–33°C Tropical & Humid", Reason = "Island humidity stays high year-round; quick-dry layers keep you comfortable after Hon Thom waterpark.", IsEssential = true },
                new() { Scope = "WeatherSpecific", Category = "Sun & Rain", ItemName = "Reef-safe SPF 50+ sunscreen, polarized sunglasses & compact UV umbrella", WeatherCondition = "High UV / Brief Tropical Showers", Reason = "Sunset Town promenade and Kiss Bridge have minimal midday shade.", IsEssential = true },
                new() { Scope = "DestinationSpecific", Category = "Footwear", ItemName = "Water shoes / strap sandals + comfortable walking sneakers", WeatherCondition = "Beach & Cobblestone Streets", Reason = "Protects feet on Hon Thom coral beaches and Sunset Town's Mediterranean sloped steps.", IsEssential = true },
                new() { Scope = "DestinationSpecific", Category = "Gear", ItemName = "Waterproof phone pouch + mosquito repellent (DEET/Picaridin)", WeatherCondition = "Evening Coastal Breeze", Reason = "Useful for 4-island snorkeling boats and night markets.", IsEssential = false }
            });

            return new DestinationGuide
            {
                Slug = "phu-quoc",
                DestinationName = "Phu Quoc Island",
                Country = "Vietnam",
                Region = "Southeast Asia",
                HeroSubtitle = "Sunset Town, Kiss Bridge, Hon Thom Cable Car, Vinpearl & VinWonders — complete door-to-door island playbook.",
                PassportValidityRule = "Passport valid for at least 6 months from arrival date with 2+ blank pages.",
                VisaSummary = "Phu Quoc offers a special 30-day Visa Exemption for ALL nationalities flying directly into Phu Quoc International Airport (PQC) or transiting airside in Hanoi/Ho Chi Minh City without entering mainland Vietnam. If you plan to visit mainland Vietnam (HCMC/Hanoi/Da Nang), obtain a Vietnam e-Visa beforehand.",
                VisaByNationalityJson = ToJson(new List<NationalityVisaRuleDto>
                {
                    new() { Nationality = "India", VisaType = "30-Day Phu Quoc Visa-Free (direct/airside) OR Vietnam e-Visa ($25)", MaxStay = "30 days (island) / 90 days (e-Visa)", Notes = "Direct flights or same-PNR airside transit into PQC are visa-free; self-transfer via SGN/HAN requires Vietnam e-Visa.", OfficialPortalUrl = "https://evisa.gov.vn" },
                    new() { Nationality = "South Korea", VisaType = "45-Day Visa-Free (All Vietnam)", MaxStay = "45 days", Notes = "Visa-exempt across Phu Quoc and mainland Vietnam with return ticket.", OfficialPortalUrl = "https://evisa.gov.vn" },
                    new() { Nationality = "Philippines", VisaType = "21-Day Visa-Free (30 days Phu Quoc)", MaxStay = "21–30 days", Notes = "ASEAN passport holders enjoy visa-free entry.", OfficialPortalUrl = "https://evisa.gov.vn" },
                    new() { Nationality = "USA / EU / UK", VisaType = "30-Day Phu Quoc Visa-Free (EU/UK 45-day mainland; US e-Visa for mainland)", MaxStay = "30–45 days", Notes = "Check return ticket and hotel voucher at immigration.", OfficialPortalUrl = "https://evisa.gov.vn" },
                    new() { Nationality = "Singapore", VisaType = "30-Day Visa-Free", MaxStay = "30 days", Notes = "ASEAN visa-free entry across all Vietnam airports.", OfficialPortalUrl = "https://evisa.gov.vn" }
                }),
                ArrivalCardNotes = "Vietnam does not require a paper arrival card for most tourists; simply present your passport, printed e-Visa (if visiting mainland), return flight ticket, and hotel booking at PQC immigration.",
                CustomsRules = "Duty-free allowance: 200 cigarettes, 1.5L spirits (>20% ABV). Declare cash above USD 5,000 or VND 15,000,000. Drones require prior Ministry of Defense permit — avoid flying near airports or military zones.",
                BestSeasons = "November – April (Dry, calm turquoise seas & clear sunsets). May – October is lush green season with short afternoon showers.",
                WeatherProfile = "26°C–33°C year-round, coastal breeze, UV index 9–11 midday; dry season Nov–Apr has crystal skies for Kiss Bridge sunsets.",
                DressCode = "Smart-casual resort wear everywhere; cover shoulders and knees when visiting Ho Quoc Pagoda or Dinh Cau Shrine.",
                LocalCurrency = "VND (Vietnamese Dong)",
                EmergencyNumbersJson = ToJson(new EmergencyContactsDto
                {
                    Police = "113",
                    Ambulance = "115",
                    TouristPolice = "+84 297 384 6999 (Kien Giang Tourism Hotline)",
                    EmbassyNotes = "Nearest embassies/consulates are in Ho Chi Minh City (1 hr flight). Keep digital passport scans saved offline."
                }),
                OfficialPortalsJson = ToJson(new List<OfficialPortalDto>
                {
                    new() { Name = "Vietnam Official Immigration e-Visa", Category = "Government / Visa", Url = "https://evisa.gov.vn", Description = "Only official government portal for Vietnam e-Visas (avoid markup agencies).", IsOfficialGovernment = true },
                    new() { Name = "Sun World Hon Thom & Kiss Bridge", Category = "Official Venue", Url = "https://honthom.sunworld.vn", Description = "Official cable car, Aquatopia Water Park & Kiss of the Sea show tickets.", IsOfficialGovernment = false },
                    new() { Name = "VinWonders & Vinpearl Safari", Category = "Official Venue", Url = "https://vinwonders.com", Description = "Combo passes for VinWonders, Vinpearl Safari & Grand World.", IsOfficialGovernment = false },
                    new() { Name = "Klook Phu Quoc Passes", Category = "Trusted Booking", Url = "https://www.klook.com/city/168-phu-quoc-things-to-do/", Description = "Instant QR vouchers for Hon Thom Cable Car, 4-Island Boat Tours & eSIMs.", IsOfficialGovernment = false },
                    new() { Name = "Grab App (Taxi & Food)", Category = "Local Transit App", Url = "https://www.grab.com", Description = "Fixed upfront pricing for cars, motorbikes & airport transfers.", IsOfficialGovernment = false }
                }),
                HotelCheckInGuideJson = ToJson(new HotelCheckInGuideDto
                {
                    StandardCheckIn = "14:00 (Resorts in North/South: 15:00)",
                    StandardCheckOut = "12:00",
                    EarlyDropAndLuggageRules = "Nearly all Sunset Town boutique stays and Vinpearl resorts store luggage free before 14:00; ask for poolside shower access if arriving on a morning flight.",
                    DepositExpectation = "Mid-range & luxury resorts hold VND 1,000,000–2,000,000/night (card pre-auth or cash); boutique homestays rarely require a deposit.",
                    IdPassportPolicy = "Hotels must scan your passport photo page + entry stamp for Vietnam police residence registration. Never leave your original passport overnight—insist they copy and return it immediately.",
                    WifiAndPowerNotes = "Strong fiber Wi-Fi in hotels/cafes. Power sockets accept Type A, C, and F (220V, 50Hz).",
                    LocalTaxesAndFees = "8%–10% VAT + 5% service charge is usually already included in online totals; double-check if breakfast and Sunset Town cable-car perks are bundled."
                }),
                AttractionsJson = ToJson(new List<GuideAttractionDto>
                {
                    new() { Name = "Hon Thom 3-Wire Sea Cable Car & Aquatopia", Area = "Sunset Town / An Thoi", Category = "Signature Landmark", Summary = "World's longest over-sea cable car (7.9 km) soaring over turquoise fishing boats to Hon Thom island waterpark.", BookingPlatform = "Klook / Sun World", BookingUrl = "https://www.klook.com/city/168-phu-quoc-things-to-do/", EstimatedTicketInr = 2250, AdvanceBookingAlert = "Book combo with Kiss Bridge 24 hrs early to skip ticket counter lines.", TimeSlots = "09:00–11:30 & 13:30–17:00 (Check midday maintenance pause 11:30–13:30)", CancellationPolicy = "Free cancellation up to 24 hrs before via Klook", IsNearbyFreeTimeSpot = false },
                    new() { Name = "Kiss Bridge & Kiss of the Sea Multimedia Show", Area = "Sunset Town", Category = "Sunset & Show", Summary = "Iconic twin-arch bridge meeting 30 cm apart at sunset, followed by nightly fire-water-laser show & fireworks.", BookingPlatform = "Sun World / Klook", BookingUrl = "https://honthom.sunworld.vn", EstimatedTicketInr = 1750, AdvanceBookingAlert = "Arrive at Kiss Bridge by 17:10 for golden-hour walk; show starts 21:00 (closed Tuesdays).", TimeSlots = "Bridge: 07:00–20:00 | Show: 21:00–21:35", CancellationPolicy = "Non-refundable on same-day show tickets", IsNearbyFreeTimeSpot = false },
                    new() { Name = "VinWonders Theme Park & Vinpearl Safari", Area = "Ganh Dau (North)", Category = "Family & Theme Park", Summary = "Vietnam's largest theme park, giant turtle aquarium (Sea Shell), and open-bus wildlife safari.", BookingPlatform = "VinWonders / Klook", BookingUrl = "https://vinwonders.com", EstimatedTicketInr = 3400, AdvanceBookingAlert = "Start Safari at 09:00 when animals are active, then VinWonders afternoon through 19:00 castle show.", TimeSlots = "Safari: 09:00–16:00 | VinWonders: 09:00–19:30", CancellationPolicy = "Free cancellation up to 24 hrs prior", IsNearbyFreeTimeSpot = false },
                    new() { Name = "VUI-Fest Bazaar Waterfront & Grand World Venice Canal", Area = "Sunset Town / North", Category = "Free-Time Walk", Summary = "Free evening seaside night market with acoustic street performances, lanterns, and waterfront cafes near hotels.", BookingPlatform = "Free Entry", BookingUrl = "https://honthom.sunworld.vn", EstimatedTicketInr = 0, AdvanceBookingAlert = "Best enjoyed 18:30–22:00 after sunset; free electric VinBus connects North hotels.", TimeSlots = "Open daily 16:00–23:00", CancellationPolicy = "Free entry", IsNearbyFreeTimeSpot = true }
                }),
                BudgetTemplateJson = ToJson(new BudgetTemplateDto
                {
                    DefaultDays = 5,
                    FlightsOrIntercityInr = 22000,
                    StayPerNightInr = 4500,
                    LocalTransitPerDayInr = 650,
                    FoodPerDayInr = 1200,
                    AttractionTicketsInr = 7400,
                    SimOrEsimInr = 750,
                    ShoppingInr = 3500,
                    ContingencyPercent = 10
                }),
                MatchKeywords = "phu quoc,sunset town,hon thom,vinpearl,vinwonders,duong dong,vietnam",
                HubProcedures = new List<HubProcedure>
                {
                    new()
                    {
                        HubName = "Phu Quoc International Airport",
                        HubCode = "PQC",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "ArrivalInternational",
                        Title = "PQC International Arrival & 30-Day Visa-Free Exit",
                        CheckInWindow = "Allow 35–50 mins from touchdown to curb",
                        StepsJson = ToJson(new[]
                        {
                            "Follow 'International Arrivals / Immigration' signs down to the ground-floor passport hall.",
                            "Present passport, return flight ticket, and hotel booking; tell officer 'Phu Quoc 30-day visa exemption' (or hand printed Vietnam e-Visa).",
                            "Proceed directly behind immigration to Baggage Carousels 1–3; check oversized desk on the far right for strollers/surf gear.",
                            "Walk through the Green Customs Channel (Nothing to Declare) — bags are X-rayed at the exit.",
                            "Buy a Viettel SIM/eSIM at the official Arrivals Hall kiosk, withdraw VND from Vietcombank/TPBank ATMs, and step outside to the official Grab/VinBus pickup bay."
                        }),
                        BaggageNotes = "Carousels are compact and fast (15–20 mins). Keep baggage claim stub ready as staff occasionally verify tags.",
                        ImmigrationCustomsNotes = "All bags pass a customs X-ray scanner after baggage claim. Keep lithium power banks in carry-on.",
                        ExitAndSimNotes = "Viettel has the strongest island-wide 4G/5G coverage (even at Hon Thom & Vinpearl). Ignore unlicensed taxi touts inside the terminal; book Grab outside Gate A or board the free electric green VinBus #17/#19."
                    },
                    new()
                    {
                        HubName = "Phu Quoc International Airport",
                        HubCode = "PQC",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "DepartureInternational",
                        Title = "PQC International Departure Checklist",
                        CheckInWindow = "Arrive 2.5–3 hrs before departure; counters close 50 mins prior",
                        StepsJson = ToJson(new[]
                        {
                            "Enter Level 1 Departure Hall (East Wing for International flights) and complete bag drop at airline desks.",
                            "Double-check liquids (≤100 ml per bottle in 1L zip bag) and keep all power banks & camera batteries in cabin bag.",
                            "Clear Exit Immigration on Level 2 (have boarding pass & passport ready; no departure card required).",
                            "Pass Security Screening (remove belts, laptops, jackets, and footwear if requested).",
                            "Board at Gates 1–6 (gates close 15–20 mins before departure; compact terminal with 5-min walk)."
                        }),
                        BaggageNotes = "Fish sauce bottles are strictly banned in cabin AND most airlines restrict them in checked luggage — use licensed courier shipping from island shops instead.",
                        ImmigrationCustomsNotes = "Exit immigration queues peak between 11:00–14:00 and 20:00–22:30 for Seoul/Kuala Lumpur/Bangkok flights.",
                        ExitAndSimNotes = "Spend leftover small VND coins/notes at airside coffee & pearl souvenir shops; limited ATM access after security."
                    },
                    new()
                    {
                        HubName = "HCMC (SGN) / Hanoi (HAN) → Phu Quoc (PQC)",
                        HubCode = "SGN/HAN",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "TransitSelfTransfer",
                        Title = "Self-Transfer vs Same-PNR Transit via Ho Chi Minh City or Hanoi",
                        CheckInWindow = "Minimum 3.5 hrs for self-transfer (requires Vietnam e-Visa!); 2 hrs for Same-PNR",
                        StepsJson = ToJson(new[]
                        {
                            "CRITICAL: If booked on separate tickets (Self-Transfer via SGN/HAN), you MUST clear mainland Vietnam Immigration — a Vietnam e-Visa is mandatory even though Phu Quoc is visa-free.",
                            "Collect checked luggage at the International Terminal, exit Customs, and walk 5–7 minutes outdoors to the Domestic Terminal (follow yellow 'Domestic Terminal' walkway signs).",
                            "Re-check bags at Domestic Departure counters (close 40 mins before domestic flight).",
                            "If booked on a single Same-PNR ticket with Vietnam Airlines/VietJet airside transfer, stay in the Transfer Desk area to remain eligible for Phu Quoc island exemption."
                        }),
                        BaggageNotes = "Self-transfer bags are NEVER checked through; allow 60–90 mins for SGN immigration queues during peak morning/evening waves.",
                        ImmigrationCustomsNotes = "Fast-track immigration at SGN is worth booking if your self-transfer buffer is under 3 hours.",
                        ExitAndSimNotes = "Domestic terminal at SGN has Highlands Coffee, Pho stalls, and official ATMs before security.",
                        MinimumConnectionMinutes = 210
                    },
                    new()
                    {
                        HubName = "Bai Vong Ferry Port",
                        HubCode = "BVG",
                        HubType = "Ferry Port",
                        TransportMode = "Ferry",
                        FlowType = "DepartureDomestic",
                        Title = "High-Speed Ferry Boarding (Rach Gia / Ha Tien ↔ Phu Quoc)",
                        CheckInWindow = "Arrive 45 mins prior; boarding closes 15 mins before sailing",
                        StepsJson = ToJson(new[]
                        {
                            "Exchange e-voucher or show QR ticket + passport at Superdong or Phu Quoc Express pier kiosk.",
                            "Stow large suitcases on the rear luggage rack (tag with your seat number) and keep valuables at your seat.",
                            "Board via Pier Gate and take your assigned air-conditioned seat (seasickness tablets recommended 30 mins prior in May–Oct)."
                        }),
                        BaggageNotes = "20 kg free luggage; motorbikes can be loaded onto car ferries from Ha Tien for a small surcharge.",
                        ImmigrationCustomsNotes = "Domestic ferry route requires original passport or Vietnam national ID.",
                        ExitAndSimNotes = "Book Grab or pre-arranged hotel pickup at Bai Vong exit; avoid aggressive shared-van touts quoting inflated per-person rates."
                    }
                },
                TransitLegs = new List<TransitLeg>
                {
                    new() { RouteName = "PQC Airport → Duong Dong / Grand World (North)", FromHub = "PQC Airport", ToArea = "Duong Dong & Vinpearl North", Mode = "Public Bus", OperatorCategory = "Government / Public", ProviderName = "VinBus Electric Route 17 & 19", EstimatedCostInr = 0, DurationMinutes = 45, LuggageFriendliness = "Good (dedicated luggage rack)", BoardingOrRentalPoint = "Green VinBus stop directly outside PQC Arrivals Gate A", BookingUrl = "https://maps.vinbus.vn", Notes = "100% FREE electric AC bus every 15–20 mins; live tracking on VinBus app." },
                    new() { RouteName = "PQC Airport → Sunset Town (South)", FromHub = "PQC Airport", ToArea = "Sunset Town / An Thoi", Mode = "Ride-Hailing", OperatorCategory = "Private / Rental", ProviderName = "Grab Car / Xanh SM Electric Taxi", EstimatedCostInr = 850, DurationMinutes = 25, LuggageFriendliness = "Excellent (3 suitcases)", BoardingOrRentalPoint = "PQC Arrivals outer pickup lane (match plate number)", BookingUrl = "https://www.grab.com", Notes = "Fixed upfront price (VND 240,000–280,000); Xanh SM teal electric cars are spotless and metered." },
                    new() { RouteName = "Island-Wide Coastal Exploration", FromHub = "Duong Dong / Sunset Town", ToArea = "Sao Beach, Starfish Beach & Night Market", Mode = "Motorbike/Scooter", OperatorCategory = "Private / Rental", ProviderName = "Hotel / Verified Local Scooter Rental", EstimatedCostInr = 480, DurationMinutes = 30, LuggageFriendliness = "Backpack / under-seat only", BoardingOrRentalPoint = "Delivered to hotel lobby (bring International Driving Permit)", Notes = "VND 150,000/day + VND 60,000 fuel. Always film a 360-degree walkaround video before riding." },
                    new() { RouteName = "Sunset Town Waterfront & Beach Promenade", FromHub = "Sunset Town Hotels", ToArea = "Kiss Bridge, Clock Tower & VUI-Fest", Mode = "Bicycle/Cycle", OperatorCategory = "Private / Rental", ProviderName = "Resort Bikes / Sunset Town Buggy & Cycle", EstimatedCostInr = 180, DurationMinutes = 12, LuggageFriendliness = "Daypack only", BoardingOrRentalPoint = "Hotel reception or Sun World promenade stands", Notes = "Flat waterfront sections are ideal for sunrise cycling; electric buggies available for steep Mediterranean alleys." },
                    new() { RouteName = "Sunset Town Hillside Alleys & Night Market", FromHub = "Kiss Bridge", ToArea = "Central Village & Venice Clock Tower", Mode = "Walk", OperatorCategory = "Government / Public", ProviderName = "Pedestrian Promenade", EstimatedCostInr = 0, DurationMinutes = 10, LuggageFriendliness = "Light daypack", BoardingOrRentalPoint = "Pedestrian-only cobblestone paths throughout Sunset Town", Notes = "Best explored on foot from 16:30 to 21:30 for golden-hour photography." }
                },
                Restaurants = new List<Restaurant>
                {
                    new() { Name = "Ganesh Indian Restaurant Phu Quoc", Area = "Duong Dong (Tran Hung Dao)", DietaryTags = "pure_veg,jain,vegan,halal,non_veg,asian,allergy_friendly", MustTryDishes = "Jain Dal Tadka (no onion/garlic), Paneer Butter Masala, Garlic Naan, Veg Biryani", PriceRangeInr = "₹450 – ₹900 / person", SafeEatingTip = "Clearly mention 'No onion, no garlic (Jain)' when ordering — kitchen is experienced with Indian & Jain groups." },
                    new() { Name = "Maharaja Lounge — Authentic Pure Veg & Indian", Area = "Duong Dong", DietaryTags = "pure_veg,jain,vegan,asian,allergy_friendly", MustTryDishes = "Chana Masala, Aloo Gobi, Thali platters, Mango Lassi", PriceRangeInr = "₹400 – ₹800 / person", SafeEatingTip = "100% vegetarian kitchen option with freshly cooked rotis and bottled water." },
                    new() { Name = "Nha Hang Chay Minh Tam (Buddhist Vegan)", Area = "Duong Dong Center", DietaryTags = "pure_veg,vegan,asian,street_food", MustTryDishes = "Vegan Pho Chay, Lemongrass Tofu Claypot, Fresh Spring Rolls", PriceRangeInr = "₹180 – ₹350 / person", SafeEatingTip = "Traditional Vietnamese Buddhist kitchen — zero fish sauce or meat stock used." },
                    new() { Name = "Halal Phu Quoc — Sri Mutiara & Nusantara", Area = "Duong Dong", DietaryTags = "halal,non_veg,seafood,asian", MustTryDishes = "Halal Beef Pho, Nasi Goreng, Grilled Red Snapper", PriceRangeInr = "₹350 – ₹700 / person", SafeEatingTip = "Muslim-owned Halal kitchen with prayer space nearby." },
                    new() { Name = "Xin Chao Seafood & Sunset Town Bistro", Area = "Duong Dong Waterfront / Sunset Town", DietaryTags = "seafood,non_veg,asian", MustTryDishes = "Bun Quay (stirred squid noodles), Grilled Sea Urchin, Pepper Crab", PriceRangeInr = "₹650 – ₹1,400 / person", SafeEatingTip = "Confirm per-kilogram seafood price on the written menu BEFORE weighing live catch." }
                },
                PhotoSpots = new List<PhotoSpot>
                {
                    new() { Name = "Kiss Bridge Twin-Arch Center Gap", Area = "Sunset Town", Coordinates = "10.0298, 104.0063", BestTimeOfDay = "Sunset (17:15 – 18:10)", LightingNote = "Sun drops directly between the two bridge tips (especially Dec–Jan) creating golden silhouette reflections.", AngleTip = "Have a friend shoot from the opposite bridge tip with 2x–3x telephoto zoom for the dramatic silhouette frame.", CrowdAvoidanceWindow = "Arrive by 16:45 or shoot calm pastel reflections at 07:30 sunrise.", Tags = "sunset,couples,architecture,iconic", IsInstagramWorthy = true },
                    new() { Name = "Venice Clock Tower & Mediterranean Steps", Area = "Sunset Town Central Village", Coordinates = "10.0315, 104.0078", BestTimeOfDay = "Golden Hour & Blue Hour (17:00 – 19:00)", LightingNote = "Warm pastel facades glow orange at golden hour; lanterns & fountain illuminate at blue hour.", AngleTip = "Shoot looking down the terracotta stairways toward the turquoise sea with the cable car cabins gliding overhead.", CrowdAvoidanceWindow = "07:00–09:00 for completely empty pastel streets.", Tags = "european-vibes,architecture,blue-hour", IsInstagramWorthy = true },
                    new() { Name = "Hon Thom Cable Car Sea Crossing Cabin", Area = "An Thoi Station → Hon Thom", Coordinates = "10.0252, 104.0091", BestTimeOfDay = "Morning (09:00 – 10:30)", LightingNote = "High clear morning sun makes the shallow coral reefs & hundreds of colorful fishing boats pop emerald green.", AngleTip = "Stand at the glass rear corner facing An Thoi harbor and press lens against glass to avoid glare.", CrowdAvoidanceWindow = "First cabin wave at 09:00 before tour buses arrive.", Tags = "aerial,ocean,boats,adventure", IsInstagramWorthy = true },
                    new() { Name = "Sunset Sanato Beach Sky-Walk Elephants", Area = "Bai Truong (Long Beach)", Coordinates = "10.1456, 103.9721", BestTimeOfDay = "Sunset (17:10 – 18:00)", LightingNote = "Backlit orange sky frames the iconic tall-legged elephant art installations wading in shallow surf.", AngleTip = "Crouch low near the wet sand shoreline to capture mirror reflections of the sculptures.", CrowdAvoidanceWindow = "Arrive 45 mins before sunset to claim a clean foreground.", Tags = "beach,sunset,instagram,silhouettes", IsInstagramWorthy = true },
                    new() { Name = "Grand World Bamboo Legend & Venice Canal", Area = "North Phu Quoc (Vinpearl)", Coordinates = "10.3267, 103.8588", BestTimeOfDay = "Blue Hour (18:00 – 19:30)", LightingNote = "Glowing canal boats and warm-lit 42,000-bamboo dome mirror dramatically on still water.", AngleTip = "Stand on the arched Love Bridge facing the colorful canal shophouses.", CrowdAvoidanceWindow = "17:30 before the 21:30 Colors of Venice show rush.", Tags = "architecture,canal,night-lights", IsInstagramWorthy = true }
                },
                ScamAlerts = new List<ScamAlert>
                {
                    new() { Title = "Unmetered Airport & Night Market Taxis", RiskArea = "PQC Arrivals Curb & Duong Dong Night Market", Severity = "High", HowItWorks = "Touts hold fake Grab badges or offer 'cheap fixed rides' that double on arrival with fabricated airport toll surcharges.", HowToAvoid = "Book exclusively inside the Grab or Xanh SM app, or ride the free green VinBus #17/#19.", WhatToSay = "'No thank you, my hotel transfer / Grab is already booked.' (Keep walking to the outer curb.)" },
                    new() { Title = "Night Market Live Seafood Weight Inflation", RiskArea = "Duong Dong Night Market Stalls", Severity = "High", HowItWorks = "Stalls display a low price per 100g (written tiny) or quote per piece, then bill per kilogram after grilling.", HowToAvoid = "Ask for the TOTAL final VND price written down on paper BEFORE the chef cooks anything.", WhatToSay = "'Total price for this whole dish in VND? Please write it down before cooking.'" },
                    new() { Title = "Scooter Pre-Existing Scratch Claims", RiskArea = "Roadside Scooter Rentals", Severity = "Medium", HowItWorks = "Unverified rental shops point to pre-existing scratches on return and demand VND 1–3 million while holding your passport.", HowToAvoid = "Never surrender your original passport (offer a copy + cash deposit) and record a slow 360-degree video at pickup.", WhatToSay = "'Here is my passport photocopy and cash deposit; let's note existing scratches on the receipt.'" }
                },
                PackingItems = packing,
                ShoppingItems = new List<ShoppingItem>
                {
                    new() { ItemName = "Phu Quoc Black & Red Peppercorns (Sim & Pepper Farms)", Category = "Spices & Food", WhereToBuy = "Khu Tuong Pepper Farms or King Kong Mart", PriceBenchmarkInr = 450, BargainingTip = "Fixed fair prices at King Kong Mart (best one-stop supermarket); compare before buying at night markets.", TaxRefundNote = "VAT refund (8.5%) available at major international departure airports (SGN/HAN) on eligible invoices ≥ VND 2,000,000." },
                    new() { ItemName = "Cultured Freshwater & Akoya Pearl Jewelry", Category = "Jewelry", WhereToBuy = "Ngoc Hien Pearl Farm (official showroom with certificates)", PriceBenchmarkInr = 3500, BargainingTip = "Avoid cheap roadside 'real pearls' (often glass/shell beads); ask for authenticity certificate.", TaxRefundNote = "Keep official red VAT invoice if departing internationally via SGN/HAN." },
                    new() { ItemName = "Vietnamese Drip Coffee (Phin) & Roasted Arabica/Robusta", Category = "Food & Coffee", WhereToBuy = "King Kong Mart or Highlands Coffee", PriceBenchmarkInr = 550, BargainingTip = "Fixed supermarket pricing — no haggling needed.", TaxRefundNote = "Pack ground coffee in checked luggage or sealed cabin bag." }
                },
                LocalFoods = new List<LocalFood>
                {
                    new() { DishName = "Bun Quay (Phu Quoc Stirred Seafood Noodles)", Description = "Hand-pressed fresh rice noodles served with shrimp/fish paste and custom lime-chili dipping sauce you whip yourself.", DietaryTags = "seafood,non_veg,asian", TypicalPriceInr = 220, WhereToTry = "Bun Quay Kien Xay (Duong Dong)", SafeEatingTip = "Served piping hot directly from boiling broth — very safe and authentic." },
                    new() { DishName = "Banh Mi Chay (Crispy Vegetarian Baguette)", Description = "Crackling French-Vietnamese baguette stuffed with lemongrass tofu, pickled daikon/carrot, cucumber, and soy glaze.", DietaryTags = "pure_veg,vegan,street_food,asian", TypicalPriceInr = 110, WhereToTry = "Local vegetarian Banh Mi carts & Chay cafes", SafeEatingTip = "Specify 'Chay — khong pate, khong nuoc mam' (vegetarian, no meat pate, no fish sauce)." },
                    new() { DishName = "Fresh Coconut Ice Cream & Grilled Rice Paper (Banh Trang Nuong)", Description = "Creamy coconut scoop served inside a young coconut shell with toasted peanuts, paired with crispy Vietnamese street pizza.", DietaryTags = "pure_veg,street_food,asian", TypicalPriceInr = 150, WhereToTry = "VUI-Fest Bazaar & Duong Dong Night Market", SafeEatingTip = "Pick stalls with high customer turnover and freshly cooked hot toppings." }
                }
            };
        }

        private static DestinationGuide BuildCebuBoholGuide()
        {
            var packing = BuildUniversalPackingItems();
            packing.AddRange(new PackingItem[]
            {
                new() { Scope = "WeatherSpecific", Category = "Adventure & Water", ItemName = "Quick-dry rash guard, water shoes (closed-toe grip) & 10L dry bag", WeatherCondition = "27–32°C Tropical Island", Reason = "Mandatory grip for Kawasan Falls canyoneering slippery limestone and Balicasag reef snorkeling.", IsEssential = true },
                new() { Scope = "WeatherSpecific", Category = "Sun & Rain", ItemName = "Reef-safe sunscreen, lightweight rain poncho & microfiber towel", WeatherCondition = "Humid Coastal / Sudden Showers", Reason = "Boat crossings between Cebu, Bohol, and Balicasag spray seawater and sun exposure is intense.", IsEssential = true },
                new() { Scope = "DestinationSpecific", Category = "Electronics", ItemName = "Action camera (GoPro/Insta360) with floating grip + waterproof phone case", WeatherCondition = "Underwater Snorkeling", Reason = "Captures Moalboal's million-sardine baitball and Balicasag sea turtles effortlessly.", IsEssential = false }
            });

            return new DestinationGuide
            {
                Slug = "cebu-bohol",
                DestinationName = "Cebu & Bohol Islands",
                Country = "Philippines",
                Region = "Southeast Asia",
                HeroSubtitle = "Mactan-Cebu hub, Moalboal Sardine Run, Kawasan Canyoneering, Bohol Chocolate Hills & Balicasag Island.",
                PassportValidityRule = "Passport valid for 6+ months beyond planned stay with confirmed onward/return ticket.",
                VisaSummary = "Many nationalities (South Korea, Singapore, USA, EU, UK) enjoy 30-day Visa-Free entry. Indian citizens with a valid AJACSSUK visa (US/Japan/Australia/Canada/Schengen/Singapore/UK) get 14-day visa-free entry; otherwise apply for a Philippine e-Visa or embassy visa.",
                VisaByNationalityJson = ToJson(new List<NationalityVisaRuleDto>
                {
                    new() { Nationality = "India", VisaType = "14-Day Visa-Free (with valid US/Schengen/UK/JP/AU/CA/SG visa) OR Philippine e-Visa", MaxStay = "14–30 days", Notes = "Print your AJACSSUK visa + onward flight ticket + eTravel QR before boarding.", OfficialPortalUrl = "https://etravel.gov.ph" },
                    new() { Nationality = "South Korea", VisaType = "30-Day Visa-Free", MaxStay = "30 days", Notes = "Direct flights from ICN/PUS into CEB; complete eTravel QR within 72 hrs of arrival.", OfficialPortalUrl = "https://etravel.gov.ph" },
                    new() { Nationality = "Philippines", VisaType = "Domestic Travel", MaxStay = "Unlimited", Notes = "Valid government ID required for flights and OceanJet ferries.", OfficialPortalUrl = "https://etravel.gov.ph" },
                    new() { Nationality = "USA / EU / UK / Singapore", VisaType = "30-Day Visa-Free", MaxStay = "30 days", Notes = "Complete mandatory free eTravel QR code before boarding.", OfficialPortalUrl = "https://etravel.gov.ph" }
                }),
                ArrivalCardNotes = "MANDATORY: Register on the official FREE Philippines eTravel portal (etravel.gov.ph) within 72 hours before arrival AND before international departure to generate your green QR code.",
                CustomsRules = "Duty-free: 400 cigarettes, 2 bottles alcohol (≤1L each). Declare PHP > 50,000 or foreign currency > USD 10,000. Strictly prohibited: coral, seashells, and pork products from restricted zones.",
                BestSeasons = "December – May (Dry season — calm seas for Balicasag & clear blue Kawasan waterfalls).",
                WeatherProfile = "27°C–33°C tropical maritime; sunny mornings with occasional brief tropical rain showers Jun–Nov.",
                DressCode = "Casual island wear; cover shoulders & knees at Basilica del Santo Nino and Magellan's Cross in Cebu City.",
                LocalCurrency = "PHP (Philippine Peso)",
                EmergencyNumbersJson = ToJson(new EmergencyContactsDto
                {
                    Police = "911",
                    Ambulance = "911",
                    TouristPolice = "+63 32 254 2811 (DOT Central Visayas)",
                    EmbassyNotes = "Major embassies are in Manila (1 hr 20 min flight); Honorary Consulates operate in Cebu City."
                }),
                OfficialPortalsJson = ToJson(new List<OfficialPortalDto>
                {
                    new() { Name = "Official Philippines eTravel Portal", Category = "Government / Arrival Card", Url = "https://etravel.gov.ph", Description = "100% FREE mandatory immigration & customs QR portal (beware paid copycat sites).", IsOfficialGovernment = true },
                    new() { Name = "OceanJet Fast Ferry", Category = "Ferry Booking", Url = "https://www.oceanjet.net", Description = "2-hour fast ferry connecting Cebu Pier 1 ↔ Tagbilaran (Bohol).", IsOfficialGovernment = false },
                    new() { Name = "Klook Cebu & Bohol Activities", Category = "Trusted Booking", Url = "https://www.klook.com/city/40-cebu-things-to-do/", Description = "Verified Kawasan Canyoneering, Bohol Countryside & Balicasag island hopping.", IsOfficialGovernment = false },
                    new() { Name = "Grab Philippines", Category = "Local Transit App", Url = "https://www.grab.com", Description = "Safe metered/fixed cars across Cebu City and Mactan airport.", IsOfficialGovernment = false }
                }),
                HotelCheckInGuideJson = ToJson(new HotelCheckInGuideDto
                {
                    StandardCheckIn = "14:00 – 15:00",
                    StandardCheckOut = "12:00",
                    EarlyDropAndLuggageRules = "Cebu City hotels and Panglao/Moalboal resorts freely store bags during early ferry arrivals or morning canyoneering tours.",
                    DepositExpectation = "PHP 1,000–2,000 cash or card incidental hold at Mactan & Panglao resorts.",
                    IdPassportPolicy = "Passport or valid photo ID is photocopied at check-in; original is returned immediately.",
                    WifiAndPowerNotes = "Power sockets are Type A/B (220V, 60Hz). Carry a Globe/Smart local SIM for reliable signal in Moalboal & Bohol.",
                    LocalTaxesAndFees = "12% VAT included on major platforms; Bohol ecological/environmental fees (PHP 100–300) are collected in cash at ports/beaches."
                }),
                AttractionsJson = ToJson(new List<GuideAttractionDto>
                {
                    new() { Name = "Kawasan Falls Canyoneering & Moalboal Sardine Run", Area = "Badian & Moalboal (South Cebu)", Category = "Adventure", Summary = "Jump and swim down electric-blue jungle canyons, then snorkel directly off Panagsama Beach with millions of sardines.", BookingPlatform = "Klook / Local Accredited Guides", BookingUrl = "https://www.klook.com/city/40-cebu-things-to-do/", EstimatedTicketInr = 3200, AdvanceBookingAlert = "Book accredited Badian guides 24 hrs early; start by 07:00 to avoid midday queues.", TimeSlots = "06:30–14:00 (Closed Wednesdays periodically for river cleanup — check schedule)", CancellationPolicy = "Free cancellation up to 24 hrs prior", IsNearbyFreeTimeSpot = false },
                    new() { Name = "Bohol Chocolate Hills, Tarsier Sanctuary & Loboc River", Area = "Bohol Countryside", Category = "Nature & Culture", Summary = "Over 1,200 symmetrical limestone hills, world's smallest primates at Corella Sanctuary, and scenic river cruise.", BookingPlatform = "Klook", BookingUrl = "https://www.klook.com/city/41-bohol-things-to-do/", EstimatedTicketInr = 2600, AdvanceBookingAlert = "Book Cebu Pier 1 ↔ Tagbilaran OceanJet ferry at least 2 days ahead during weekends.", TimeSlots = "08:00–17:00", CancellationPolicy = "Free cancellation up to 24 hrs prior", IsNearbyFreeTimeSpot = false },
                    new() { Name = "Alona Beach Sunset Walk & Panagsama Boardwalk", Area = "Panglao (Bohol) / Moalboal", Category = "Free-Time Walk", Summary = "Lively white-sand beachfront promenade packed with acoustic live music, cafes, and dive shops steps from hotels.", BookingPlatform = "Free Entry", BookingUrl = "https://www.klook.com", EstimatedTicketInr = 0, AdvanceBookingAlert = "Walk the quiet east end of Alona Beach at sunrise for serene photos.", TimeSlots = "Open 24 hrs", CancellationPolicy = "Free entry", IsNearbyFreeTimeSpot = true }
                }),
                BudgetTemplateJson = ToJson(new BudgetTemplateDto
                {
                    DefaultDays = 6,
                    FlightsOrIntercityInr = 26000,
                    StayPerNightInr = 4200,
                    LocalTransitPerDayInr = 900,
                    FoodPerDayInr = 1100,
                    AttractionTicketsInr = 6800,
                    SimOrEsimInr = 650,
                    ShoppingInr = 3000,
                    ContingencyPercent = 10
                }),
                MatchKeywords = "cebu,bohol,moalboal,kawasan,balicasag,panglao,manila,philippines",
                HubProcedures = new List<HubProcedure>
                {
                    new()
                    {
                        HubName = "Mactan-Cebu International Airport (Terminal 2)",
                        HubCode = "CEB",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "ArrivalInternational",
                        Title = "CEB Terminal 2 International Arrival & eTravel QR",
                        CheckInWindow = "30–45 mins from touchdown to arrivals plaza",
                        StepsJson = ToJson(new[]
                        {
                            "Have your green eTravel QR code open on your phone (offline screenshot works) before entering Immigration.",
                            "Clear Immigration (present passport, onward flight ticket, and hotel booking).",
                            "Collect bags from the timber-arched baggage hall and pass the eTravel Customs QR scan.",
                            "Pick up a Smart or Globe 5G SIM/eSIM at the Arrivals Plaza kiosks and use BDO/BPI ATMs.",
                            "Walk straight outside to the MyBus Airport Shuttle bay (Government/Public) or the official Grab Pickup Lounge."
                        }),
                        BaggageNotes = "CEB Terminal 2 is award-winning, bright, and easy to navigate; free trolleys are available.",
                        ImmigrationCustomsNotes = "eTravel QR combines both arrival card and customs declaration.",
                        ExitAndSimNotes = "Avoid 'Yellow Airport Taxis' if they refuse the meter — use Grab or the MyBus PHP 50 shuttle into Cebu City."
                    },
                    new()
                    {
                        HubName = "Manila Ninoy Aquino International Airport (NAIA T1–T4)",
                        HubCode = "MNL",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "TransitSelfTransfer",
                        Title = "Manila (MNL) Self-Transfer Between Terminals (T1/T2/T3/T4)",
                        CheckInWindow = "Minimum 4 hours required between international arrival and domestic Cebu flight",
                        StepsJson = ToJson(new[]
                        {
                            "CRITICAL: NAIA Terminals 1, 2, 3, and 4 are NOT connected airside — traffic between terminals can take 45–90 minutes.",
                            "Clear Immigration and Customs at your arrival terminal, collect checked luggage, and exit to the official Grab booth or Airport Loop Shuttle.",
                            "Confirm your domestic airline terminal (Cebu Pacific = T3/T4, Philippine Airlines = T2, AirAsia = T2).",
                            "Re-check luggage at least 60 minutes before domestic departure."
                        }),
                        BaggageNotes = "Domestic airlines strictly weigh carry-on bags (7 kg limit). Buy prepaid checked baggage online before arriving.",
                        ImmigrationCustomsNotes = "International-to-domestic transfers ALWAYS clear immigration at your first Philippine port of entry (Manila).",
                        ExitAndSimNotes = "If flying direct into Cebu (CEB) via Seoul/Singapore/Hong Kong, you completely bypass Manila terminal transfers!",
                        MinimumConnectionMinutes = 240
                    },
                    new()
                    {
                        HubName = "Cebu Pier 1 Ferry Terminal",
                        HubCode = "PIER1",
                        HubType = "Ferry Port",
                        TransportMode = "Ferry",
                        FlowType = "DepartureDomestic",
                        Title = "Cebu Pier 1 → Bohol (Tagbilaran) Fast Ferry Procedure",
                        CheckInWindow = "Arrive 60 mins prior; check-in closes 20 mins before sailing",
                        StepsJson = ToJson(new[]
                        {
                            "Pay the PHP 25 Terminal Fee at the Pier 1 Port Authority window (cash only) after showing your OceanJet ticket.",
                            "Check in large trolley bags at the baggage counter (PHP 100/bag) — only small backpacks fit in cabin seats.",
                            "Pass port X-ray security, enter the AC waiting lounge, and board when your vessel gate is announced (2-hour crossing)."
                        }),
                        BaggageNotes = "Pack a light jacket — OceanJet Tourist Class AC is famously cold!",
                        ImmigrationCustomsNotes = "Valid passport or ID is checked against passenger manifest.",
                        ExitAndSimNotes = "At Tagbilaran Port (Bohol), step past the first row of shouting van touts to hire fixed-rate hotel transfers or verified Grab/tricycles."
                    }
                },
                TransitLegs = new List<TransitLeg>
                {
                    new() { RouteName = "CEB Airport → SM City Cebu / Pier 1 Area", FromHub = "Mactan-Cebu Airport", ToArea = "Cebu City Center", Mode = "Public Bus", OperatorCategory = "Government / Public", ProviderName = "MyBus Official Airport Shuttle", EstimatedCostInr = 75, DurationMinutes = 40, LuggageFriendliness = "Good (underfloor & aisle racks)", BoardingOrRentalPoint = "MyBus bay outside CEB Terminal 1 & 2 Arrivals", Notes = "PHP 50 flat fare, air-conditioned, departs every 20–30 minutes." },
                    new() { RouteName = "Cebu South Bus Terminal → Moalboal", FromHub = "Cebu South Bus Terminal", ToArea = "Moalboal Town", Mode = "Public Bus", OperatorCategory = "Government / Public", ProviderName = "Ceres Liner Yellow AC Bus (via Barili)", EstimatedCostInr = 320, DurationMinutes = 195, LuggageFriendliness = "Good (under-bus belly storage)", BoardingOrRentalPoint = "Cebu South Bus Terminal Bay 8–12 (buy ticket onboard in cash)", Notes = "Departs every 30 mins 24/7 (PHP 210); ask conductor to drop you at Moalboal Jollibee." },
                    new() { RouteName = "Cebu Pier 1 → Bohol (Tagbilaran)", FromHub = "Cebu Pier 1", ToArea = "Tagbilaran Port (Bohol)", Mode = "Ferry", OperatorCategory = "Private / Rental", ProviderName = "OceanJet Fast Ferry", EstimatedCostInr = 1250, DurationMinutes = 120, LuggageFriendliness = "Good (baggage check-in PHP 100)", BoardingOrRentalPoint = "Cebu Pier 1 Passenger Terminal", BookingUrl = "https://www.oceanjet.net", Notes = "Multiple daily sailings from 06:00 to 18:40." },
                    new() { RouteName = "CEB Airport → Mactan / Cebu Hotel", FromHub = "CEB Airport", ToArea = "Mactan Resorts / Cebu IT Park", Mode = "Ride-Hailing", OperatorCategory = "Private / Rental", ProviderName = "Grab Car", EstimatedCostInr = 650, DurationMinutes = 30, LuggageFriendliness = "Excellent (3 suitcases)", BoardingOrRentalPoint = "Marked Grab Booth outside Terminal 2", BookingUrl = "https://www.grab.com", Notes = "No haggling; cash or card accepted." },
                    new() { RouteName = "Panglao / Moalboal Beach & Waterfall Loop", FromHub = "Alona Beach / Panagsama", ToArea = "Beaches, Caves & Cafes", Mode = "Motorbike/Scooter", OperatorCategory = "Private / Rental", ProviderName = "Verified Resort Scooter / E-Bike Rental", EstimatedCostInr = 680, DurationMinutes = 25, LuggageFriendliness = "Daypack only", BoardingOrRentalPoint = "Panagsama main strip or Alona Beach accredited shops", Notes = "PHP 450–500/day; helmets are mandatory across Cebu & Bohol." }
                },
                Restaurants = new List<Restaurant>
                {
                    new() { Name = "Bharat Spice & Indian Curry House", Area = "Cebu City (Banilad) / Alona Beach (Panglao)", DietaryTags = "pure_veg,jain,vegan,halal,non_veg,asian,allergy_friendly", MustTryDishes = "Jain Yellow Dal, Aloo Jeera, Paneer Tikka, Butter Naan", PriceRangeInr = "₹450 – ₹850 / person", SafeEatingTip = "Request 'strictly no onion/garlic, pure veg utensils' — popular with Indian families." },
                    new() { Name = "Shaka Bohol & Moalboal Smoothie Bowls", Area = "Alona Beach (Bohol) & Panagsama (Moalboal)", DietaryTags = "pure_veg,vegan,allergy_friendly", MustTryDishes = "Tropical Mango Acai Bowl, Vegan Power Wrap, Cold Brew", PriceRangeInr = "₹350 – ₹600 / person", SafeEatingTip = "100% plant-based menu with purified ice and fresh island fruit." },
                    new() { Name = "Shawarma Gourmet & Halal Grill Cebu", Area = "Cebu IT Park / Colon", DietaryTags = "halal,non_veg,asian", MustTryDishes = "Halal Chicken Biryani, Beef Shawarma, Grilled Kebabs", PriceRangeInr = "₹300 – ₹600 / person", SafeEatingTip = "Certified Halal meat sourcing in central Cebu." },
                    new() { Name = "Bohol Bee Farm & Buzz Cafe", Area = "Panglao (Bohol)", DietaryTags = "pure_veg,seafood,non_veg,asian,allergy_friendly", MustTryDishes = "Organic Garden Salad, Malunggay Ice Cream, Grilled Catch of the Day", PriceRangeInr = "₹500 – ₹950 / person", SafeEatingTip = "Farm-to-table organic kitchen overlooking the sea; great vegetarian & seafood choices." }
                },
                PhotoSpots = new List<PhotoSpot>
                {
                    new() { Name = "Kawasan Falls Main Turquoise Lagoon", Area = "Badian, South Cebu", Coordinates = "9.8025, 123.3742", BestTimeOfDay = "Morning (08:30 – 10:30)", LightingNote = "Morning shafts hit the milky-turquoise waterfall before midday glare washes out color.", AngleTip = "Frame the bamboo edge on the left foreground with 0.5x wide angle to capture the full jungle canopy.", CrowdAvoidanceWindow = "Arrive before 09:00 ahead of Cebu City day-trip vans.", Tags = "waterfall,jungle,adventure,nature", IsInstagramWorthy = true },
                    new() { Name = "Chocolate Hills Complex Viewing Deck", Area = "Carmen, Bohol", Coordinates = "9.8297, 124.1397", BestTimeOfDay = "Sunrise (06:00) or Late Afternoon (16:00 – 17:30)", LightingNote = "Low angled sunlight casts dramatic shadows across the 1,268 symmetrical cones (chocolate-brown in Feb–May dry season).", AngleTip = "Use 2x zoom from the upper stone parapet to compress dozens of rolling mounds into one shot.", CrowdAvoidanceWindow = "Before 08:30 or after 16:00.", Tags = "landscape,unesco,sunset", IsInstagramWorthy = true },
                    new() { Name = "Moalboal Sardine Run Reef Drop-Off", Area = "Panagsama Beach, Moalboal", Coordinates = "9.9482, 123.3676", BestTimeOfDay = "Late Morning (09:30 – 11:30)", LightingNote = "Overhead sun illuminates silver swirling walls of millions of sardines just 15m from shore.", AngleTip = "Shoot slightly upward with an underwater wide-angle camera so sunbeams pierce the sardine tornado.", CrowdAvoidanceWindow = "07:30–09:00 before dive boats anchor.", Tags = "underwater,wildlife,snorkeling", IsInstagramWorthy = true }
                },
                ScamAlerts = new List<ScamAlert>
                {
                    new() { Title = "Harbor 'Official' Porter & Van Overcharging", RiskArea = "Tagbilaran Port (Bohol) & Cebu Pier 1", Severity = "High", HowItWorks = "Men grab suitcases without asking and demand PHP 500+, or quote triple rates for Panglao van transfers.", HowToAvoid = "Keep hands on your bags until you agree on a price; walk past the port gate to compare rates or pre-book via Klook/hotel.", WhatToSay = "'No thank you, I will carry my own bag — my driver is waiting outside the gate.'" },
                    new() { Title = "Inflated Tricycle & Private Tour Quotes", RiskArea = "Moalboal & Alona Beach", Severity = "Medium", HowItWorks = "Unmetered tricycles quote PHP 400–600 for a 5-minute ride that costs PHP 100–150 locally.", HowToAvoid = "Ask your hotel reception for the standard local tricycle fare before stepping out and agree on total price (for the whole vehicle, not per person) upfront.", WhatToSay = "'PHP 150 total for both of us to Panagsama? Confirm before we go.'" }
                },
                PackingItems = packing,
                ShoppingItems = new List<ShoppingItem>
                {
                    new() { ItemName = "Cebu Dried Mangoes (7D / Profood) & Otap Pastries", Category = "Snacks & Food", WhereToBuy = "SM Supermarket or Ayala Center Cebu (best prices)", PriceBenchmarkInr = 320, BargainingTip = "Supermarket prices are 30–40% cheaper than airport souvenir stalls.", TaxRefundNote = "Keep receipts for VAT refund schemes on major mall purchases." },
                    new() { ItemName = "Bohol Peanut Kisses & Tablea Cacao", Category = "Local Treats", WhereToBuy = "Island City Mall (Tagbilaran) or Bohol Bee Farm", PriceBenchmarkInr = 280, BargainingTip = "Fixed retail prices; check expiry dates on artisanal cacao.", TaxRefundNote = "Pack neatly in carry-on to prevent crushing." }
                },
                LocalFoods = new List<LocalFood>
                {
                    new() { DishName = "Halo-Halo (Filipino Shaved Ice Dessert)", Description = "Refreshing layered dessert of shaved ice, sweet purple yam (ube), coconut, jackfruit, sweet beans, and evaporated milk.", DietaryTags = "pure_veg,street_food,asian", TypicalPriceInr = 190, WhereToTry = "Chowking, Ayala Food Hall, or local Bohol cafes", SafeEatingTip = "Choose clean sit-down cafes that use purified commercial ice." },
                    new() { DishName = "Cebu Grilled Seafood Platter & Kinilaw (Ceviche)", Description = "Freshly caught reef fish cured in calamansi lime, ginger, and coconut milk alongside char-grilled squid.", DietaryTags = "seafood,non_veg,asian", TypicalPriceInr = 550, WhereToTry = "Larsian BBQ / STK ta Bay (Cebu) / Alona beachfront", SafeEatingTip = "Order kinilaw at busy established restaurants for maximum freshness." }
                }
            };
        }

        private static DestinationGuide BuildSeoulGangwonGuide()
        {
            var packing = BuildUniversalPackingItems();
            packing.AddRange(new PackingItem[]
            {
                new() { Scope = "WeatherSpecific", Category = "Wardrobe", ItemName = "Breathable layers (spring/autumn) OR thermal heat-tech + insulated coat (Nov–Mar)", WeatherCondition = "-8°C Winter to 31°C Summer", Reason = "Gangwon mountain coasts (Seoraksan/Nami) run 4–6°C cooler than central Seoul.", IsEssential = true },
                new() { Scope = "WeatherSpecific", Category = "Footwear", ItemName = "Cushioned walking sneakers (15,000+ steps/day)", WeatherCondition = "Urban Hills & Subway Stairs", Reason = "Seoul's Bukchon slopes, palaces, and subway transfers involve extensive walking and stairs.", IsEssential = true },
                new() { Scope = "DestinationSpecific", Category = "Apps & Transit", ItemName = "Naver Map / KakaoMap + Papago Translator + Kakao T downloaded before landing", WeatherCondition = "Digital Navigation", Reason = "Google Maps walking/driving turn-by-turn navigation is limited in South Korea — Naver Map works flawlessly in English.", IsEssential = true }
            });

            return new DestinationGuide
            {
                Slug = "seoul-gangwon",
                DestinationName = "Seoul & Gangwon",
                Country = "South Korea",
                Region = "East Asia",
                HeroSubtitle = "Incheon Airport (ICN), KTX high-speed rail, Gyeongbokgung, Bukchon Hanok, Nami Island & Gangwon coast.",
                PassportValidityRule = "Passport valid for the duration of stay (6+ months strongly recommended by airlines).",
                VisaSummary = "Visa-exempt nationalities (USA, EU, UK, Singapore, etc.) check current K-ETA exemption or apply online ($8). Indian and Philippine citizens apply for a South Korea tourist visa (C-3) via KVAC/embassy (note: Jeju Island offers 30-day visa-free entry on direct flights).",
                VisaByNationalityJson = ToJson(new List<NationalityVisaRuleDto>
                {
                    new() { Nationality = "India", VisaType = "South Korea Tourist Visa (C-3-9) via VFS/Embassy", MaxStay = "30–90 days", Notes = "Apply 3–4 weeks ahead with itinerary, bank statements & employment proof.", OfficialPortalUrl = "https://www.visa.go.kr" },
                    new() { Nationality = "South Korea", VisaType = "Domestic / Citizen", MaxStay = "Unlimited", Notes = "Use SmartPass facial recognition at ICN for rapid departure.", OfficialPortalUrl = "https://www.airport.kr" },
                    new() { Nationality = "Philippines", VisaType = "South Korea C-3 Tourist Visa (or simplified OECD/credit-card track)", MaxStay = "59 days", Notes = "Apply through KVAC Manila/Cebu with confirmed flights & hotel.", OfficialPortalUrl = "https://www.visa.go.kr" },
                    new() { Nationality = "USA / EU / UK / Singapore", VisaType = "Visa-Free (90 days; check K-ETA status)", MaxStay = "90 days", Notes = "Register Korea e-Arrival Card online within 3 days before arrival to skip paper forms.", OfficialPortalUrl = "https://www.k-eta.go.kr" }
                }),
                ArrivalCardNotes = "Complete the Korea Electronic Arrival Card (e-arrivalcard.go.kr) within 3 days before arrival (or fill the paper card on the plane). Q-CODE health QR is only required if arriving from designated quarantine inspection areas.",
                CustomsRules = "Duty-free: USD 800 goods, 2L alcohol (≤USD 400), 200 cigarettes. Strictly NO fresh fruit, meat, or dairy products (heavy fines at Incheon). Use the 'Nothing to Declare' green lane if within limits.",
                BestSeasons = "April (Cherry Blossoms) & October–November (Autumn Foliage in Seoraksan & Nami Island). Dec–Feb for Gangwon ski resorts.",
                WeatherProfile = "4 distinct seasons: Spring 10–22°C, Summer 24–33°C (Jul monsoon), Autumn 8–20°C crisp skies, Winter -10°C to 4°C.",
                DressCode = "Stylish casual; modest attire for Buddhist temples (Jogyesa/Bongeunsa). Renting Hanbok grants FREE entry to all 5 royal palaces!",
                LocalCurrency = "KRW (South Korean Won)",
                EmergencyNumbersJson = ToJson(new EmergencyContactsDto
                {
                    Police = "112",
                    Ambulance = "119",
                    TouristPolice = "1330 (24/7 Korea Travel Helpline — English/Multilingual)",
                    EmbassyNotes = "All major embassies are located in Jongno/Yongsan, Seoul. Call 1330 for free live translation."
                }),
                OfficialPortalsJson = ToJson(new List<OfficialPortalDto>
                {
                    new() { Name = "Korea Visa & K-ETA Official Portal", Category = "Government / Visa", Url = "https://www.k-eta.go.kr", Description = "Official Ministry of Justice portal for K-ETA and entry verification.", IsOfficialGovernment = true },
                    new() { Name = "Korail KTX High-Speed Rail", Category = "Government Rail", Url = "https://www.letskorail.com", Description = "Official KTX tickets from Seoul to Gangneung, Chuncheon, and Busan.", IsOfficialGovernment = true },
                    new() { Name = "AREX Airport Express Train", Category = "Airport Rail", Url = "https://www.arex.or.kr", Description = "43-min nonstop express train from Incheon T1/T2 to Seoul Station.", IsOfficialGovernment = true },
                    new() { Name = "Klook Seoul & Gangwon", Category = "Trusted Booking", Url = "https://www.klook.com/city/13-seoul-things-to-do/", Description = "AREX QR tickets, Nami Island + Alpaca World tours, eSIMs & N Seoul Tower.", IsOfficialGovernment = false }
                }),
                HotelCheckInGuideJson = ToJson(new HotelCheckInGuideDto
                {
                    StandardCheckIn = "15:00",
                    StandardCheckOut = "11:00",
                    EarlyDropAndLuggageRules = "Hotels in Myeongdong/Hongdae store bags free; Seoul Station & major subway stations also have automated coin/card luggage lockers (KRW 3,000–6,000).",
                    DepositExpectation = "Most mid-range hotels require no deposit; 5-star properties pre-authorize KRW 100,000/night.",
                    IdPassportPolicy = "Passport is scanned at check-in and returned immediately. Under Korea's eco-law, disposable toothbrushes/razors are not provided free — bring your own or buy for KRW 1,000 at CU/GS25.",
                    WifiAndPowerNotes = "Blazing-fast free Wi-Fi everywhere. Power sockets are Type C/F (220V, 60Hz — standard European two-round-pin).",
                    LocalTaxesAndFees = "10% VAT included on bookings; eligible foreign tourists can claim hotel VAT refund at select certified hotels."
                }),
                AttractionsJson = ToJson(new List<GuideAttractionDto>
                {
                    new() { Name = "Gyeongbokgung Palace & Bukchon Hanok Village", Area = "Jongno, Central Seoul", Category = "Heritage & Culture", Summary = "Joseon Dynasty main palace with Royal Guard Changing Ceremony (10:00 & 14:00) and centuries-old wooden hanok alleys.", BookingPlatform = "Official / Klook", BookingUrl = "https://www.klook.com/city/13-seoul-things-to-do/", EstimatedTicketInr = 220, AdvanceBookingAlert = "Palace is CLOSED Tuesdays (visit Changdeokgung instead); wear rented Hanbok for free entry.", TimeSlots = "09:00–18:00 (Closed Tuesdays)", CancellationPolicy = "Tickets sold at gate / Hanbok free cancellation 24h", IsNearbyFreeTimeSpot = false },
                    new() { Name = "Nami Island, Petite France & Gangchon Rail Bike", Area = "Chuncheon, Gangwon", Category = "Day Trip", Summary = "Tree-lined metasequoia avenues on Nami Island plus scenic riverside pedal rail-biking through Gangwon valleys.", BookingPlatform = "Klook", BookingUrl = "https://www.klook.com/city/13-seoul-things-to-do/", EstimatedTicketInr = 4500, AdvanceBookingAlert = "Book autumn (late Oct) and cherry blossom (mid Apr) rail-bike slots 1 week ahead.", TimeSlots = "08:00–19:00", CancellationPolicy = "Free cancellation up to 24–48 hrs prior", IsNearbyFreeTimeSpot = false },
                    new() { Name = "Cheonggyecheon Stream & Seongsu-dong Cafe Street", Area = "Central / East Seoul", Category = "Free-Time Walk", Summary = "Illuminated sunken urban stream walk downtown and trendy bakery/pop-up neighborhood near subway stops.", BookingPlatform = "Free Entry", BookingUrl = "https://english.visitseoul.net", EstimatedTicketInr = 0, AdvanceBookingAlert = "Evening lantern reflections along Cheonggyecheon are stunning after 19:30.", TimeSlots = "Open 24 hrs", CancellationPolicy = "Free entry", IsNearbyFreeTimeSpot = true }
                }),
                BudgetTemplateJson = ToJson(new BudgetTemplateDto
                {
                    DefaultDays = 6,
                    FlightsOrIntercityInr = 38000,
                    StayPerNightInr = 6800,
                    LocalTransitPerDayInr = 650,
                    FoodPerDayInr = 1800,
                    AttractionTicketsInr = 6200,
                    SimOrEsimInr = 1100,
                    ShoppingInr = 8500,
                    ContingencyPercent = 10
                }),
                MatchKeywords = "seoul,gangwon,nami island,incheon,busan,jeju,korea,south korea,gangneung",
                HubProcedures = new List<HubProcedure>
                {
                    new()
                    {
                        HubName = "Incheon International Airport (T1 & T2)",
                        HubCode = "ICN",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "ArrivalInternational",
                        Title = "Incheon (ICN) International Arrival, T-money & AREX Flow",
                        CheckInWindow = "35–55 mins from gate to AREX / Limousine Bus curb",
                        StepsJson = ToJson(new[]
                        {
                            "If landing at Terminal 1 Concourse (Gates 101–132), take the free underground Starline Shuttle Train (3 mins) to the main Immigration Hall.",
                            "Follow 'Foreign Passports' (fingerprints + photo taken; show e-Arrival QR or paper card).",
                            "Collect luggage at Arrivals Floor 1F and exit through Customs Green Lane.",
                            "Pick up pre-booked LG U+/KT/SKT eSIM or SIM at 1F Arrivals counters, buy & load a T-money / Climate Card at CU/GS25 convenience store (cash KRW needed for T-money top-up).",
                            "Descend to B1 Transportation Center for AREX Express/All-Stop Train, OR exit Floor 1F Gates 4–13 for Airport Limousine Buses."
                        }),
                        BaggageNotes = "ICN is one of the world's fastest airports; free luggage carts and luggage-delivery-to-hotel services (T-Luggage) operate on 1F.",
                        ImmigrationCustomsNotes = "Keep your Entry Confirmation slip (small printed paper) given by the immigration officer — needed for duty-free/tax refund checks.",
                        ExitAndSimNotes = "Download ICN SmartPass before departure; ATM withdrawals work reliably at Woori/Hana Global ATMs."
                    },
                    new()
                    {
                        HubName = "Incheon International Airport (T1 & T2)",
                        HubCode = "ICN",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "DepartureInternational",
                        Title = "ICN Departure, Tax Refund & SmartPass Boarding",
                        CheckInWindow = "Arrive 3 hrs before flight (extra 25 mins for VAT tax refund)",
                        StepsJson = ToJson(new[]
                        {
                            "BEFORE checking bags: Scan Tax-Free shopping receipts at Global Tax Free / Orange kiosks on Level 3 Departure Hall (required if tax-free items are inside checked luggage).",
                            "Check in & drop bags (or use City Airport Terminal at Seoul Station if riding AREX Express on Korean Air/Asiana/Jeju Air/T'way).",
                            "Clear Security & Automated Exit Immigration (register face in ICN SmartPass app to use fast-track lane).",
                            "Collect cash/card VAT refund airside near Gate 28 (T1) or Gate 253 (T2) before boarding."
                        }),
                        BaggageNotes = "Power banks, e-cigarettes, and lithium batteries MUST be in cabin bags (clear zip pouch / terminal tape recommended by Korean carriers).",
                        ImmigrationCustomsNotes = "Liquid kimchi/gochujang jars over 100 ml MUST go in checked luggage.",
                        ExitAndSimNotes = "Free cultural shows, showers, and nap zones are available airside in both T1 and T2."
                    },
                    new()
                    {
                        HubName = "Seoul Station (KTX High-Speed Rail)",
                        HubCode = "SEL-KTX",
                        HubType = "Train Station",
                        TransportMode = "Train",
                        FlowType = "DepartureDomestic",
                        Title = "KTX High-Speed Train to Gangneung / Gangwon Coast",
                        CheckInWindow = "Arrive 20 mins before departure — NO ticket barriers!",
                        StepsJson = ToJson(new[]
                        {
                            "Check the main departure board at Seoul Station Concourse for your KTX train number and Platform (announced 15 mins prior).",
                            "Walk straight onto the platform (Korea KTX has open boarding — inspectors check mobile QR tickets onboard randomly).",
                            "Store large suitcases in the luggage racks at the ends of each car and sit in your assigned car/seat (1 hr 50 min to Gangneung)."
                        }),
                        BaggageNotes = "Oversized racks fill quickly on weekends; arrive 15 mins early to place large 28-inch suitcases easily.",
                        ImmigrationCustomsNotes = "No security screening or ID check required to board KTX.",
                        ExitAndSimNotes = "Grab Gimbap and coffee from the concourse before descending to the platform."
                    }
                },
                TransitLegs = new List<TransitLeg>
                {
                    new() { RouteName = "Incheon Airport (ICN) → Seoul Station", FromHub = "ICN T1 / T2 (B1)", ToArea = "Seoul Station (Central)", Mode = "Metro/Train", OperatorCategory = "Government / Public", ProviderName = "AREX Express & All-Stop Train", EstimatedCostInr = 680, DurationMinutes = 43, LuggageFriendliness = "Excellent (overhead & car-end racks)", BoardingOrRentalPoint = "B1 Transportation Center (Orange = Express KRW 11,000; Blue = All-Stop KRW 4,450 with T-money)", BookingUrl = "https://www.arex.or.kr", Notes = "Traffic-proof, punctual to the minute; All-Stop connects directly to Hongdae & Gimpo." },
                    new() { RouteName = "Incheon Airport → Myeongdong / Gangnam Hotels", FromHub = "ICN Arrivals 1F", ToArea = "Myeongdong, Gangnam & Dongdaemun", Mode = "Public Bus", OperatorCategory = "Government / Public", ProviderName = "Airport Limousine Bus (6001 / 6015 / 6701)", EstimatedCostInr = 1050, DurationMinutes = 70, LuggageFriendliness = "Excellent (driver loads bags into belly)", BoardingOrRentalPoint = "Floor 1F Bus Ticket Booths & Curbside Gates 4–13", Notes = "Drops steps from major hotel lobbies — ideal if carrying heavy suitcases." },
                    new() { RouteName = "Seoul City → Anywhere Door-to-Door", FromHub = "Hotels / Stations", ToArea = "Palaces, Itaewon, Gangnam & Night Markets", Mode = "Ride-Hailing", OperatorCategory = "Private / Rental", ProviderName = "Kakao T / Uber (UT)", EstimatedCostInr = 750, DurationMinutes = 20, LuggageFriendliness = "Good (2–3 suitcases)", BoardingOrRentalPoint = "Street pickup via Kakao T (pay driver with card/T-money) or Uber app", Notes = "All official orange/silver/white taxis are strictly metered and safe." },
                    new() { RouteName = "Han River Park & Seongsu Cycling", FromHub = "Yeouinaru / Ttukseom Park", ToArea = "Han River Bike Paths", Mode = "Bicycle/Cycle", OperatorCategory = "Government / Public", ProviderName = "Seoul Bike (Ttareungi)", EstimatedCostInr = 120, DurationMinutes = 60, LuggageFriendliness = "Front basket only", BoardingOrRentalPoint = "3,000+ green docking racks across Seoul via Seoul Bike app (KRW 1,000/hr)", Notes = "Dedicated flat riverfront bike highways with sunset views." }
                },
                Restaurants = new List<Restaurant>
                {
                    new() { Name = "Balwoo Gongyang & Sanchon (Korean Buddhist Temple Food)", Area = "Insadong / Jongno", DietaryTags = "pure_veg,jain,vegan,asian,allergy_friendly", MustTryDishes = "Seasonal Lotus Leaf Rice, Mushroom Jeongol, Fermented Doenjang Course (zero garlic/onion/meat!)", PriceRangeInr = "₹1,200 – ₹2,600 / person", SafeEatingTip = "Korean Temple Food naturally avoids the 'Five Pungent Roots' (onion, garlic, scallion, chives, leek) — making it genuinely Jain-friendly!" },
                    new() { Name = "Plant Cafe Seoul", Area = "Itaewon & Yeonnam-dong", DietaryTags = "pure_veg,vegan,allergy_friendly", MustTryDishes = "Vegan Chili Bowl, Lentil Veggie Burger, Peanut Butter Cake", PriceRangeInr = "₹850 – ₹1,400 / person", SafeEatingTip = "100% plant-based English-speaking staff; clear nut/gluten allergen labels." },
                    new() { Name = "Jyoti Indian Restaurant & Eid Halal Korean Food", Area = "Sinchon / Itaewon", DietaryTags = "pure_veg,jain,halal,non_veg,asian", MustTryDishes = "Halal Bulgogi, Halal Samgyetang (Eid) / Pure Veg & Jain Thali (Jyoti)", PriceRangeInr = "₹700 – ₹1,300 / person", SafeEatingTip = "Itaewon Mosque street has dozens of KMF-certified Halal Korean & Middle Eastern restaurants." },
                    new() { Name = "Gwangjang Market & Myeongdong Kyoja", Area = "Jongno / Myeongdong", DietaryTags = "non_veg,seafood,asian,street_food", MustTryDishes = "Bindaetteok (Mung Bean Pancake), Knife-Cut Kalguksu Noodles, Tteokbokki", PriceRangeInr = "₹400 – ₹800 / person", SafeEatingTip = "Confirm if broth contains anchovy/beef stock if vegetarian; street stalls are strictly inspected and hygienic." }
                },
                PhotoSpots = new List<PhotoSpot>
                {
                    new() { Name = "Bukchon Hanok Village Alley #5 (Bukchon-ro 11-gil)", Area = "Jongno, Seoul", Coordinates = "37.5826, 126.9830", BestTimeOfDay = "Early Morning (07:30 – 09:00)", LightingNote = "Soft morning sun hits tiled Joseon roofs with N Seoul Tower rising cleanly in the background.", AngleTip = "Shoot from the bottom looking uphill at 2x zoom to align traditional eaves with modern Seoul skyline.", CrowdAvoidanceWindow = "Visit 07:30–09:00 (respect silent residential zone hours; tourist curfew 17:00–10:00 enforced on select alleys).", Tags = "heritage,architecture,skyline", IsInstagramWorthy = true },
                    new() { Name = "Nami Island Metasequoia Lane", Area = "Chuncheon, Gangwon", Coordinates = "37.7913, 127.5255", BestTimeOfDay = "First Ferry (08:30 – 09:30)", LightingNote = "Tall symmetrical redwood canopy filters golden morning rays; vibrant gold/red in late Oct.", AngleTip = "Center yourself down the walkway and shoot low with a 50mm/2x lens for dramatic leading lines.", CrowdAvoidanceWindow = "Catch the 08:00–08:30 ferry before group buses arrive at 10:30.", Tags = "nature,autumn,couples,iconic", IsInstagramWorthy = true },
                    new() { Name = "N Seoul Tower & Naksan Park Fortress Wall", Area = "Namsan / Hyehwa", Coordinates = "37.5512, 126.9882", BestTimeOfDay = "Sunset to Blue Hour (17:30 – 19:30)", LightingNote = "Glowing medieval fortress stones curve down toward twinkling Seoul skyline lights.", AngleTip = "Walk down from Naksan Park toward Dongdaemun for uncrowded skyline silhouettes.", CrowdAvoidanceWindow = "Weeknights at Naksan Park are far quieter than Namsan cable car queues.", Tags = "night-lights,skyline,sunset", IsInstagramWorthy = true }
                },
                ScamAlerts = new List<ScamAlert>
                {
                    new() { Title = "Unlicensed 'Black Van' Airport Taxis", RiskArea = "Incheon Airport Arrivals & Myeongdong Late Night", Severity = "Medium", HowItWorks = "Unlicensed drivers approach tourists inside arrivals quoting KRW 150,000+ (double normal taxi fare) or refuse to turn on the meter.", HowToAvoid = "Use official AREX trains, Airport Limousine buses, or book inside the Kakao T / Uber app.", WhatToSay = "'No thank you — I am taking AREX / Kakao T.'" },
                    new() { Title = "Friendly Street 'Cultural Survey' Cult Recruitment", RiskArea = "Hongdae, Myeongdong & Gangnam Stations", Severity = "Low", HowItWorks = "Polite English-speaking pairs ask if you want to attend a 'free traditional Korean ceremony' to solicit donations.", HowToAvoid = "Politely decline invitations to follow strangers to private apartments or unmarked halls.", WhatToSay = "'Sorry, I'm meeting friends right now, thank you!'" }
                },
                PackingItems = packing,
                ShoppingItems = new List<ShoppingItem>
                {
                    new() { ItemName = "K-Beauty Skincare (Sunscreen, Sheet Masks, Serums)", Category = "Skincare", WhereToBuy = "Olive Young Flagship (Myeongdong / Seongsu)", PriceBenchmarkInr = 1200, BargainingTip = "Fixed prices — look for '1+1' (Buy 1 Get 1) stickers and bring your physical passport for INSTANT tax-free deduction at checkout!", TaxRefundNote = "Instant tax-free discount applies on purchases ≥ KRW 15,000 at Olive Young & major department stores (show physical passport)." },
                    new() { ItemName = "Honey Butter Almonds (HBAF), Roasted Seaweed & Korean Teas", Category = "Snacks", WhereToBuy = "Lotte Mart (Seoul Station) — better value than tourist shops", PriceBenchmarkInr = 450, BargainingTip = "Lotte Mart also offers instant tax refund and free cardboard packing boxes for airport check-in.", TaxRefundNote = "Single receipts ≥ KRW 15,000 qualify for instant tax refund." }
                },
                LocalFoods = new List<LocalFood>
                {
                    new() { DishName = "Bibimbap (Vegetable Rice Bowl)", Description = "Steamed rice topped with seasoned spinach, bean sprouts, mushrooms, carrots, sesame oil, and spicy gochujang.", DietaryTags = "pure_veg,vegan,asian", TypicalPriceInr = 650, WhereToTry = "Gogung (Myeongdong) or Temple Food kitchens", SafeEatingTip = "Ask 'Gogi ppae-juseyo' (no meat) and 'Gyeran ppae-juseyo' (no egg) for strict vegan/veg." },
                    new() { DishName = "Hotteok (Sweet Cinnamon & Nut Stuffed Griddle Pancake)", Description = "Crispy pan-fried dough filled with molten brown sugar, cinnamon, and crushed sunflower/pumpkin seeds.", DietaryTags = "pure_veg,street_food,asian", TypicalPriceInr = 140, WhereToTry = "Namdaemun Market Gate 2 & Insadong", SafeEatingTip = "Bite carefully — the molten sugar filling is scorching hot!" }
                }
            };
        }

        private static DestinationGuide BuildGoaHosurGuide()
        {
            var packing = BuildUniversalPackingItems();
            packing.AddRange(new PackingItem[]
            {
                new() { Scope = "WeatherSpecific", Category = "Wardrobe", ItemName = "Breezy cotton/linen resort wear + sun hat + flip-flops", WeatherCondition = "24–33°C Warm Coastal", Reason = "Humid beaches and sunny Latin Quarter walks require breathable natural fabrics.", IsEssential = true },
                new() { Scope = "WeatherSpecific", Category = "Monsoon / Evening", ItemName = "Light rain jacket (Jun–Sep) + mosquito repellent for beach shacks", WeatherCondition = "Monsoon Showers / Coastal Dusk", Reason = "Lush Goa monsoon brings heavy bursts; repellent helps at sunset shacks.", IsEssential = true }
            });

            return new DestinationGuide
            {
                Slug = "goa-hosur",
                DestinationName = "Goa & South India Hub (Hosur / Bengaluru)",
                Country = "India",
                Region = "South Asia",
                HeroSubtitle = "GOX Mopa & GOI Dabolim airports, Hosur/Bengaluru sleeper bus corridor, North & South Goa beaches, Fontainhas & Konkani food.",
                PassportValidityRule = "Domestic Indian travelers: valid Aadhaar, Passport, Voter ID, or Driving License. International travelers: Passport with 6+ months validity + 2 blank pages.",
                VisaSummary = "Indian nationals travel visa-free domestically. International visitors from 165+ countries (South Korea, Philippines, USA, EU, UK, Singapore) can obtain an India e-Tourist Visa online in 72 hours.",
                VisaByNationalityJson = ToJson(new List<NationalityVisaRuleDto>
                {
                    new() { Nationality = "India", VisaType = "Domestic Travel (Govt Photo ID)", MaxStay = "Unlimited", Notes = "DigiYatra app enables paperless facial-recognition fast boarding at BLR & GOX Mopa airports.", OfficialPortalUrl = "https://digiyatra.com" },
                    new() { Nationality = "South Korea / USA / EU / UK / Singapore", VisaType = "India e-Tourist Visa (30-Day / 1-Year)", MaxStay = "30–90 days per visit", Notes = "Apply at least 4 days prior on indianvisaonline.gov.in and print ETA approval.", OfficialPortalUrl = "https://indianvisaonline.gov.in" },
                    new() { Nationality = "Philippines", VisaType = "India e-Tourist Visa", MaxStay = "30 days", Notes = "Valid for entry via Goa (GOI/GOX), Bengaluru (BLR), and Mumbai (BOM).", OfficialPortalUrl = "https://indianvisaonline.gov.in" }
                }),
                ArrivalCardNotes = "Domestic flights & buses require no arrival card. Foreign nationals arriving internationally complete a brief Disembarkation Card on arrival.",
                CustomsRules = "Domestic travelers: standard airline liquid/power-bank rules (power banks strictly in cabin). Note Goa interstate liquor excise limit when carrying bottles out of Goa.",
                BestSeasons = "November – February (Cool breezy beach season & festivals). June – September for emerald monsoon waterfalls (Dudhsagar).",
                WeatherProfile = "22°C–33°C coastal tropical; dry & sunny Nov–Feb, hot Mar–May, dramatic monsoon rains Jun–Sep.",
                DressCode = "Relaxed resort wear at beaches; cover shoulders & knees at Basilica of Bom Jesus (Old Goa) and Shanta Durga Temple.",
                LocalCurrency = "INR (Indian Rupee)",
                EmergencyNumbersJson = ToJson(new EmergencyContactsDto
                {
                    Police = "112",
                    Ambulance = "108",
                    TouristPolice = "1363 (Incredible India 24/7 Multilingual Tourist Helpline)",
                    EmbassyNotes = "Foreign embassies operate in New Delhi with consulates in Mumbai & Bengaluru."
                }),
                OfficialPortalsJson = ToJson(new List<OfficialPortalDto>
                {
                    new() { Name = "GoaMiles Official Government Taxi App", Category = "Government Transit", Url = "https://www.goamiles.com", Description = "Goa Tourism's official metered/fixed-rate taxi app (best way to avoid taxi cartel rates).", IsOfficialGovernment = true },
                    new() { Name = "KSRTC / Kadamba Transport Corporation", Category = "Government Bus", Url = "https://ksrtc.in", Description = "Official AC Volvo sleeper buses from Hosur/Bengaluru to Panaji/Madgaon & KTCL airport shuttles.", IsOfficialGovernment = true },
                    new() { Name = "Official India e-Visa Portal", Category = "Government / Visa", Url = "https://indianvisaonline.gov.in", Description = "Only official portal for India e-Tourist visas.", IsOfficialGovernment = true },
                    new() { Name = "IRCTC Indian Railways", Category = "Government Rail", Url = "https://www.irctc.co.in", Description = "Official train booking to Madgaon (MAO) & Thivim (THVM) stations.", IsOfficialGovernment = true }
                }),
                HotelCheckInGuideJson = ToJson(new HotelCheckInGuideDto
                {
                    StandardCheckIn = "14:00 (Resorts: 15:00)",
                    StandardCheckOut = "11:00",
                    EarlyDropAndLuggageRules = "Hotels hold luggage free for early morning sleeper bus arrivals (06:00–08:00); ask ahead for half-day freshen-up rooms.",
                    DepositExpectation = "Usually ₹1,000–₹2,000 refundable key/minibar deposit at beach resorts.",
                    IdPassportPolicy = "Every adult guest must show original Govt ID (Aadhaar/DL/Passport); foreign guests fill Form C via hotel reception.",
                    WifiAndPowerNotes = "Type D/M/C sockets (230V, 50Hz). UPI QR payments work at 99% of shacks, scooters, and cafés; carry some cash for rural ferries.",
                    LocalTaxesAndFees = "12% GST on rooms up to ₹7,500/night, 18% GST above ₹7,500/night."
                }),
                AttractionsJson = ToJson(new List<GuideAttractionDto>
                {
                    new() { Name = "Old Goa Churches (UNESCO) & Fontainhas Latin Quarter", Area = "Panaji & Old Goa", Category = "Heritage & Culture", Summary = "16th-century Basilica of Bom Jesus followed by pastel ochre Portuguese villas and bakeries in Fontainhas.", BookingPlatform = "Free / Guided Heritage Walk", BookingUrl = "https://www.klook.com", EstimatedTicketInr = 0, AdvanceBookingAlert = "Visit Fontainhas before 09:30 for peaceful streets; respect 'No Photography' signs on private porches.", TimeSlots = "09:00–18:00", CancellationPolicy = "Free entry", IsNearbyFreeTimeSpot = true },
                    new() { Name = "Palolem Sunset Kayak & Butterfly Beach Boat", Area = "South Goa", Category = "Nature & Beach", Summary = "Calm crescent bay ideal for beginner sea kayaking and morning dolphin-spotting trips.", BookingPlatform = "Local Accredited Boat Union", BookingUrl = "https://www.klook.com", EstimatedTicketInr = 1200, AdvanceBookingAlert = "Go at 07:30–09:00 for glassy water and active dolphins.", TimeSlots = "07:00–17:30", CancellationPolicy = "Weather-dependent free reschedule", IsNearbyFreeTimeSpot = false }
                }),
                BudgetTemplateJson = ToJson(new BudgetTemplateDto
                {
                    DefaultDays = 4,
                    FlightsOrIntercityInr = 6500,
                    StayPerNightInr = 3800,
                    LocalTransitPerDayInr = 550,
                    FoodPerDayInr = 950,
                    AttractionTicketsInr = 1500,
                    SimOrEsimInr = 400,
                    ShoppingInr = 2200,
                    ContingencyPercent = 10
                }),
                MatchKeywords = "goa,panaji,calangute,palolem,hosur,bengaluru,bangalore,india,south india",
                HubProcedures = new List<HubProcedure>
                {
                    new()
                    {
                        HubName = "Manohar International Airport (GOX Mopa) & Dabolim (GOI)",
                        HubCode = "GOX/GOI",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "ArrivalDomestic",
                        Title = "Goa Domestic Airport Arrival (Mopa GOX vs Dabolim GOI)",
                        CheckInWindow = "20–30 mins from landing to KTCL bus / GoaMiles counter",
                        StepsJson = ToJson(new[]
                        {
                            "Confirm which Goa airport you land at: GOX (Mopa) is closest to North Goa (40 mins to Anjuna/Calangute); GOI (Dabolim) is closest to Panaji & South Goa (35–55 mins).",
                            "Collect checked baggage and ignore unofficial taxi touts inside arrivals.",
                            "Book a metered ride at the official GoaMiles app kiosk OR board the air-conditioned Kadamba (KTCL) EV Airport Shuttle Bus directly outside Arrivals (₹150–₹250 to Panaji/Calangute/Margao)."
                        }),
                        BaggageNotes = "Domestic allowance is typically 15 kg checked + 7 kg cabin; power banks strictly in cabin.",
                        ImmigrationCustomsNotes = "Domestic flights skip immigration; keep boarding pass until terminal exit.",
                        ExitAndSimNotes = "Uber/Ola do NOT operate in Goa — download GoaMiles before landing!"
                    },
                    new()
                    {
                        HubName = "Hosur / Bengaluru Majestic & Madgaon Intercity Bus Corridor",
                        HubCode = "HSR-BUS",
                        HubType = "Bus Terminal",
                        TransportMode = "Bus",
                        FlowType = "DepartureDomestic",
                        Title = "Overnight AC Sleeper Bus (Hosur / Bengaluru → Goa)",
                        CheckInWindow = "Arrive at boarding bay 25 mins prior; bus departs sharp on schedule",
                        StepsJson = ToJson(new[]
                        {
                            "Verify your exact boarding point (Hosur Bus Stand / Electronic City / Majestic KSRTC Terminal) and SMS bus registration plate.",
                            "Show mobile ticket + photo ID to conductor and load large suitcases into the locked under-bus luggage bay.",
                            "Keep valuables, light shawl, and water bottle inside your sleeper berth (AC runs cold overnight; 10–12 hr journey)."
                        }),
                        BaggageNotes = "Never place laptops or passports in the under-bus compartment; keep them inside your berth.",
                        ImmigrationCustomsNotes = "State border checkpoints are quick and routine; carry photo ID.",
                        ExitAndSimNotes = "Most buses stop at Mapusa (for North Goa), Panaji Kadamba Stand (central), and Madgaon (South Goa)."
                    }
                },
                TransitLegs = new List<TransitLeg>
                {
                    new() { RouteName = "GOX Mopa / GOI Airport → Panaji, Calangute & Margao", FromHub = "GOX / GOI Airport", ToArea = "North & South Goa Hubs", Mode = "Public Bus", OperatorCategory = "Government / Public", ProviderName = "KTCL Kadamba Electric AC Shuttle", EstimatedCostInr = 200, DurationMinutes = 55, LuggageFriendliness = "Good (designated luggage rack)", BoardingOrRentalPoint = "Blue KTCL EV Bus Bay outside Arrivals", Notes = "Clean, reliable government electric buses running every 30–60 mins." },
                    new() { RouteName = "Airport / Station → Any Beach Hotel", FromHub = "GOX / GOI / Madgaon", ToArea = "Hotels & Resorts", Mode = "Ride-Hailing", OperatorCategory = "Government / Public", ProviderName = "GoaMiles (Govt-Backed App)", EstimatedCostInr = 1100, DurationMinutes = 45, LuggageFriendliness = "Excellent (3 suitcases)", BoardingOrRentalPoint = "Official GoaMiles pickup counter outside terminal", BookingUrl = "https://www.goamiles.com", Notes = "Transparent upfront pricing; 30–40% cheaper than unmetered local taxi stands." },
                    new() { RouteName = "North / South Goa Beach & Village Hopping", FromHub = "Hotel / Calangute / Palolem", ToArea = "Beaches, Forts & Cafes", Mode = "Motorbike/Scooter", OperatorCategory = "Private / Rental", ProviderName = "Yellow-on-Black Commercial Plate Scooter Rental", EstimatedCostInr = 450, DurationMinutes = 25, LuggageFriendliness = "Under-seat daypack", BoardingOrRentalPoint = "Licensed hotel partner or main beach road shops", Notes = "ONLY rent yellow-lettering-on-black commercial plates; helmet & valid driving license are mandatory." },
                    new() { RouteName = "Panaji ↔ Betim / Divar Island River Crossing", FromHub = "Panaji Jetty", ToArea = "Divar Island / Chorao", Mode = "Ferry", OperatorCategory = "Government / Public", ProviderName = "Goa River Navigation Dept Ferry", EstimatedCostInr = 20, DurationMinutes = 10, LuggageFriendliness = "Takes pedestrians, cycles & scooters", BoardingOrRentalPoint = "Old Goa & Panaji Ferry Wharves", Notes = "Free for pedestrians and bicycles, ₹10–₹20 for scooters — super scenic local experience!" }
                },
                Restaurants = new List<Restaurant>
                {
                    new() { Name = "Navtara Veg Restaurant & Kamat", Area = "Panaji, Calangute, Mapusa & Margao", DietaryTags = "pure_veg,jain,vegan,asian,allergy_friendly", MustTryDishes = "Jain Paneer Tikka Masala, South Indian Ghee Roast Dosa, Goan Veg Thali", PriceRangeInr = "₹250 – ₹500 / person", SafeEatingTip = "100% Pure Veg chain across Goa with dedicated Jain (no onion/garlic) options." },
                    new() { Name = "Bean Me Up & Artjuna Garden Cafe", Area = "Vagator & Anjuna (North Goa)", DietaryTags = "pure_veg,vegan,allergy_friendly", MustTryDishes = "Tofu Benedict, Vegan Falafel Platter, Smoothie Bowls", PriceRangeInr = "₹450 – ₹800 / person", SafeEatingTip = "Dedicated plant-based/vegetarian garden kitchens with filtered water." },
                    new() { Name = "Ritz Classic & Fishermen's Wharf", Area = "Panaji & Cavelossim (South Goa)", DietaryTags = "seafood,non_veg,asian", MustTryDishes = "Goan Fish Curry Rice Thali, Rava Fried Kingfish, Prawn Balchao", PriceRangeInr = "₹450 – ₹1,100 / person", SafeEatingTip = "High turnover ensures ultra-fresh daily catch." },
                    new() { Name = "Biryani Palace & Halal Mughlai Kitchen", Area = "Panaji & Margao", DietaryTags = "halal,non_veg,asian", MustTryDishes = "Hyderabadi Chicken Dum Biryani, Mutton Seekh Kebab", PriceRangeInr = "₹350 – ₹700 / person", SafeEatingTip = "Halal-certified kitchens popular with families." }
                },
                PhotoSpots = new List<PhotoSpot>
                {
                    new() { Name = "Fontainhas Pastel Lanes & St. Sebastian Chapel", Area = "Panaji", Coordinates = "15.4959, 73.8308", BestTimeOfDay = "Early Morning (07:30 – 09:30)", LightingNote = "Soft sunlight brings out mustard-yellow, indigo, and terracotta Portuguese facades.", AngleTip = "Shoot along Rua 31 de Janeiro with leading colonial balconies.", CrowdAvoidanceWindow = "Before 09:30 ahead of walking tour groups.", Tags = "heritage,colorful,architecture", IsInstagramWorthy = true },
                    new() { Name = "Chapora Fort Cliff Overlooking Vagator", Area = "North Goa", Coordinates = "15.6064, 73.7367", BestTimeOfDay = "Sunset (17:30 – 18:20)", LightingNote = "Warm amber sunset dips straight into the Arabian Sea beyond palm-fringed Vagator bay.", AngleTip = "Walk to the north-west rampart edge for uncluttered cliff + sea curve framing.", CrowdAvoidanceWindow = "Arrive 45 mins before sunset or at 07:30 sunrise.", Tags = "sunset,fort,coastal", IsInstagramWorthy = true }
                },
                ScamAlerts = new List<ScamAlert>
                {
                    new() { Title = "Unmetered Airport & Beach Taxi Cartel Quotes", RiskArea = "GOI/GOX Airports & Calangute", Severity = "High", HowItWorks = "Unmetered stands quote ₹2,500–₹3,500 for rides that cost ₹900–₹1,200 on GoaMiles.", HowToAvoid = "Book via GoaMiles app or ride the official ₹200 Kadamba EV Airport Shuttle.", WhatToSay = "'Thank you, I have booked GoaMiles / KTCL shuttle.'" },
                    new() { Title = "White-Plate Illegal Scooter Rentals & Scratch Claims", RiskArea = "Roadside Beach Stalls", Severity = "Medium", HowItWorks = "Renting private white-plate scooters attracts heavy traffic police fines, and some shops inflate minor scratch fees.", HowToAvoid = "Rent ONLY yellow-on-black commercial plates, film a walkaround video, and never hand over your original passport.", WhatToSay = "'I need a commercial yellow-on-black plate scooter and a written rental receipt.'" }
                },
                PackingItems = packing,
                ShoppingItems = new List<ShoppingItem>
                {
                    new() { ItemName = "Goan Roasted Cashews & Bebinca Layered Cake", Category = "Local Treats", WhereToBuy = "Zantye's Cashews & Confeitaria 31 de Janeiro (Panaji)", PriceBenchmarkInr = 750, BargainingTip = "Buy sealed factory tins at Zantye's for authentic weight and freshness rather than loose street packets.", TaxRefundNote = "GST already included in MRP." },
                    new() { ItemName = "Hand-Painted Azulejos Ceramic Tiles", Category = "Handicrafts", WhereToBuy = "Velha Goa Galeria (Fontainhas)", PriceBenchmarkInr = 600, BargainingTip = "Fixed artisanal studio prices; ask for bubble-wrap packing for luggage.", TaxRefundNote = "Carry fragile ceramic tiles in cabin baggage." }
                },
                LocalFoods = new List<LocalFood>
                {
                    new() { DishName = "Goan Veg Xacuti & Poi Bread", Description = "Aromatic roasted coconut, poppy-seed, and spiced curry scooped up with warm, hollow Goan whole-wheat poi bread.", DietaryTags = "pure_veg,vegan,asian", TypicalPriceInr = 260, WhereToTry = "Navtara, Mum's Kitchen & local Panaji cafes", SafeEatingTip = "Freshly cooked coconut-based curry; specify vegetarian/Jain at pure-veg restaurants." },
                    new() { DishName = "Serradura (Sawdust Pudding) & Bebinca", Description = "Layered whipped cream & crushed biscuit dessert alongside Goa's iconic 7-layer coconut-jaggery cake.", DietaryTags = "pure_veg,street_food", TypicalPriceInr = 180, WhereToTry = "Confeitaria 31 de Janeiro & Panaji bakeries", SafeEatingTip = "Try chilled Serradura at busy Portuguese bakeries." }
                }
            };
        }

        private static DestinationGuide BuildBaliGuide()
        {
            var packing = BuildUniversalPackingItems();
            packing.AddRange(new PackingItem[]
            {
                new() { Scope = "WeatherSpecific", Category = "Wardrobe", ItemName = "Lightweight linen/cotton outfits + sarong/scarf for temple visits", WeatherCondition = "26–32°C Tropical Island", Reason = "Sarongs are required at all Balinese Hindu temples (Uluwatu, Tirta Empul, Besakih).", IsEssential = true },
                new() { Scope = "DestinationSpecific", Category = "Health", ItemName = "Probiotics + hand sanitizer + mosquito spray", WeatherCondition = "Tropical / Rice Terraces", Reason = "Helps prevent 'Bali Belly' and protects during Ubud evening walks.", IsEssential = true }
            });

            return new DestinationGuide
            {
                Slug = "bali",
                DestinationName = "Bali Island",
                Country = "Indonesia",
                Region = "Southeast Asia",
                HeroSubtitle = "Ngurah Rai Airport (DPS), Ubud rice terraces, Uluwatu clifftop temples, Canggu & Nusa Penida.",
                PassportValidityRule = "Passport strictly valid for 6+ months beyond arrival with zero water damage or torn pages (Indonesia enforces undamaged passport rules strictly).",
                VisaSummary = "India, South Korea, USA, EU, and UK qualify for the 30-day Indonesia e-VOA (IDR 500,000, apply online at evisa.imigrasi.go.id to use fast Autogates!). Singapore & Philippines enter 30-day Visa-Free.",
                VisaByNationalityJson = ToJson(new List<NationalityVisaRuleDto>
                {
                    new() { Nationality = "India / South Korea / USA / EU / UK", VisaType = "Indonesia e-VOA (IDR 500,000 / ~₹2,700)", MaxStay = "30 days (extendable +30)", Notes = "Apply online before flying so you can breeze through DPS Automated E-Gates in 60 seconds!", OfficialPortalUrl = "https://evisa.imigrasi.go.id" },
                    new() { Nationality = "Singapore / Philippines", VisaType = "30-Day ASEAN Visa-Free", MaxStay = "30 days", Notes = "Still complete Customs QR (ecd.beacukai.go.id) and Bali Tourist Levy (IDR 150,000).", OfficialPortalUrl = "https://lovebali.baliprov.go.id" }
                }),
                ArrivalCardNotes = "Complete 2 free/official digital steps before landing: (1) Electronic Customs Declaration (ecd.beacukai.go.id) within 3 days, and (2) Love Bali Tourist Levy (IDR 150,000 at lovebali.baliprov.go.id).",
                CustomsRules = "Duty-free: 1L alcohol, 200 cigarettes. Declare > IDR 100 million cash. Strict zero-tolerance narcotics law; carry doctor prescriptions for controlled medications.",
                BestSeasons = "April – October (Dry season — sunny beaches, calm Nusa Penida crossings & clear Mount Batur sunrises).",
                WeatherProfile = "26°C–32°C coastal; Ubud hills are slightly cooler & breezier (22°C–28°C).",
                DressCode = "Modest shoulders & sarong covering knees inside temples; smart beachwear in Seminyak/Canggu.",
                LocalCurrency = "IDR (Indonesian Rupiah)",
                EmergencyNumbersJson = ToJson(new EmergencyContactsDto
                {
                    Police = "110",
                    Ambulance = "118 / 119",
                    TouristPolice = "+62 361 224 111 (Bali Tourist Police)",
                    EmbassyNotes = "Consulates (India, Australia, Japan, US Consular Agency) operate in Denpasar/Sanur."
                }),
                OfficialPortalsJson = ToJson(new List<OfficialPortalDto>
                {
                    new() { Name = "Indonesia Official e-VOA Portal", Category = "Government / Visa", Url = "https://evisa.imigrasi.go.id", Description = "Official immigration portal unlocking DPS Autogates.", IsOfficialGovernment = true },
                    new() { Name = "Love Bali Official Tourist Levy", Category = "Government Levy", Url = "https://lovebali.baliprov.go.id", Description = "Official IDR 150,000 Bali tourism conservation levy.", IsOfficialGovernment = true },
                    new() { Name = "Klook Bali & Nusa Penida", Category = "Trusted Booking", Url = "https://www.klook.com/city/8-bali-things-to-do/", Description = "Fast boats to Nusa Penida, Uluwatu Kecak Dance & private full-day drivers.", IsOfficialGovernment = false }
                }),
                HotelCheckInGuideJson = ToJson(new HotelCheckInGuideDto
                {
                    StandardCheckIn = "14:00 – 15:00",
                    StandardCheckOut = "12:00",
                    EarlyDropAndLuggageRules = "Villas & resorts happily store luggage and offer welcome drinks if you arrive early.",
                    DepositExpectation = "IDR 500,000–1,000,000 card hold at 4/5-star resorts.",
                    IdPassportPolicy = "Passport copied on arrival and returned immediately.",
                    WifiAndPowerNotes = "Type C/F European round-pin sockets (230V, 50Hz). Always drink sealed bottled/filtered water (never tap water).",
                    LocalTaxesAndFees = "10% government tax + 11% service charge (21% '++' on restaurant menus) is standard."
                }),
                AttractionsJson = ToJson(new List<GuideAttractionDto>
                {
                    new() { Name = "Uluwatu Clifftop Temple & Sunset Kecak Fire Dance", Area = "Uluwatu (South Bali)", Category = "Culture & Sunset", Summary = "Dramatic 70m sea-cliff temple hosting rhythmic sunset Kecak fire dance overlooking crashing Indian Ocean waves.", BookingPlatform = "Klook", BookingUrl = "https://www.klook.com/city/8-bali-things-to-do/", EstimatedTicketInr = 950, AdvanceBookingAlert = "Book the 18:00 Kecak slot 2–3 days ahead — sells out daily!", TimeSlots = "Temple: 07:00–19:00 | Show: 18:00 & 19:00", CancellationPolicy = "Free cancellation up to 24 hrs prior", IsNearbyFreeTimeSpot = false },
                    new() { Name = "Tegallalang Rice Terraces & Campuhan Ridge Walk", Area = "Ubud", Category = "Nature & Free-Time", Summary = "Emerald UNESCO-inspired Subak rice terraces and a free panoramic hilltop morning walk right in central Ubud.", BookingPlatform = "Gate / Free", BookingUrl = "https://www.klook.com", EstimatedTicketInr = 250, AdvanceBookingAlert = "Walk Campuhan Ridge at 06:30–08:00 for cool mist and zero crowds.", TimeSlots = "Open sunrise to sunset", CancellationPolicy = "Pay at gate", IsNearbyFreeTimeSpot = true }
                }),
                BudgetTemplateJson = ToJson(new BudgetTemplateDto
                {
                    DefaultDays = 6,
                    FlightsOrIntercityInr = 27000,
                    StayPerNightInr = 4800,
                    LocalTransitPerDayInr = 850,
                    FoodPerDayInr = 1250,
                    AttractionTicketsInr = 5500,
                    SimOrEsimInr = 750,
                    ShoppingInr = 3500,
                    ContingencyPercent = 10
                }),
                MatchKeywords = "bali,ubud,seminyak,canggu,uluwatu,nusa penida,kuta,indonesia",
                HubProcedures = new List<HubProcedure>
                {
                    new()
                    {
                        HubName = "I Gusti Ngurah Rai International Airport",
                        HubCode = "DPS",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "ArrivalInternational",
                        Title = "Bali (DPS) Autogate Arrival, Customs QR & Grab Lounge",
                        CheckInWindow = "25–45 mins with e-VOA Autogates (60–90 mins if buying VOA on arrival)",
                        StepsJson = ToJson(new[]
                        {
                            "With pre-paid e-VOA (and biometric e-passport), walk straight to the Automated Immigration E-Gates (scan passport + face).",
                            "Collect baggage and scan your Electronic Customs Declaration (ECD) QR code before exiting.",
                            "Walk outside through the duty-free corridor to the official air-conditioned Grab Lounge or pre-booked hotel driver signboards."
                        }),
                        BaggageNotes = "Avoid airport 'helpers' wearing unofficial vests offering to carry trolleys unless agreed.",
                        ImmigrationCustomsNotes = "Have your e-VOA PDF, ECD QR, and Love Bali Levy QR saved offline as screenshots.",
                        ExitAndSimNotes = "Telkomsel offers the strongest coverage across Ubud, Uluwatu, and Nusa Penida."
                    }
                },
                TransitLegs = new List<TransitLeg>
                {
                    new() { RouteName = "DPS Airport → Kuta / Ubud / Sanur", FromHub = "DPS Airport", ToArea = "Central & South Bali", Mode = "Public Bus", OperatorCategory = "Government / Public", ProviderName = "Trans Metro Dewata Bus", EstimatedCostInr = 30, DurationMinutes = 65, LuggageFriendliness = "Moderate (1 suitcase)", BoardingOrRentalPoint = "Domestic Terminal Bus Stop (cashless e-money/QRIS)", Notes = "Budget-friendly IDR 4,400 government AC bus network." },
                    new() { RouteName = "DPS Airport → Seminyak / Ubud / Canggu", FromHub = "DPS Official Grab Lounge", ToArea = "Hotel Lobby", Mode = "Ride-Hailing", OperatorCategory = "Private / Rental", ProviderName = "Grab / Gojek / Bluebird Taxi", EstimatedCostInr = 950, DurationMinutes = 50, LuggageFriendliness = "Excellent (3 suitcases)", BoardingOrRentalPoint = "Official Grab Lounge outside International Arrivals", BookingUrl = "https://www.grab.com", Notes = "Fixed upfront fare; Bluebird official taxis are also strictly metered." },
                    new() { RouteName = "Full-Day Private Sightseeing (Ubud / Uluwatu)", FromHub = "Hotel Lobby", ToArea = "Temples, Waterfalls & Cafes", Mode = "Private Car/Taxi", OperatorCategory = "Private / Rental", ProviderName = "Private AC Car + English-Speaking Driver (10 hrs)", EstimatedCostInr = 3200, DurationMinutes = 600, LuggageFriendliness = "Excellent (up to 4 guests + bags)", BoardingOrRentalPoint = "Direct hotel lobby pickup", Notes = "IDR 600,000–700,000/day total per car (fuel included) — best value for 2–4 travelers." }
                },
                Restaurants = new List<Restaurant>
                {
                    new() { Name = "Queen's of India & Atithi Pure Veg", Area = "Seminyak, Kuta & Ubud", DietaryTags = "pure_veg,jain,vegan,halal,non_veg,asian,allergy_friendly", MustTryDishes = "Jain Paneer Lababdar, Dal Tadka, Veg Biryani, Tandoori Roti", PriceRangeInr = "₹500 – ₹950 / person", SafeEatingTip = "Dedicated Jain & Pure Veg menus widely trusted by Indian travelers in Bali." },
                    new() { Name = "Sayuri Healing Food & Clear Cafe", Area = "Ubud", DietaryTags = "pure_veg,vegan,allergy_friendly", MustTryDishes = "Raw Pad Thai, Jackfruit Rendang, Matcha Coconut Bowl", PriceRangeInr = "₹450 – ₹850 / person", SafeEatingTip = "Ubud is Asia's vegan capital — purified water & organic produce." },
                    new() { Name = "Warung Mak Beng & Bale Udang (Halal-Friendly)", Area = "Sanur & Ubud", DietaryTags = "halal,seafood,non_veg,asian", MustTryDishes = "Crispy Honey Prawns, Balinese Fish Soup, Nasi Goreng", PriceRangeInr = "₹450 – ₹900 / person", SafeEatingTip = "Look for 'No Pork, No Lard' / MUI Halal signage across Bali." }
                },
                PhotoSpots = new List<PhotoSpot>
                {
                    new() { Name = "Kelingking Beach T-Rex Cliff", Area = "Nusa Penida", Coordinates = "-8.7510, 115.4733", BestTimeOfDay = "Morning (08:30 – 10:00)", LightingNote = "Morning sunlight illuminates the turquoise cove below the iconic dinosaur-shaped headland.", AngleTip = "Walk 30m right along the ridge trail for a cleaner angle without railing crowds.", CrowdAvoidanceWindow = "Take the 07:00 Sanur fast boat to beat 10:30 day-trip crowds.", Tags = "cliff,ocean,iconic,adventure", IsInstagramWorthy = true },
                    new() { Name = "Tegallalang Rice Terrace Morning Rays", Area = "Ubud", Coordinates = "-8.4312, 115.2793", BestTimeOfDay = "Sunrise (07:00 – 08:30)", LightingNote = "Golden morning shafts filter through palm trees over misty emerald rice steps.", AngleTip = "Frame tiered curving paddies vertically from the mid-level trail.", CrowdAvoidanceWindow = "07:00–08:30 before midday heat.", Tags = "nature,sunrise,unesco", IsInstagramWorthy = true }
                },
                ScamAlerts = new List<ScamAlert>
                {
                    new() { Title = "Street Money Changer Sleight-of-Hand", RiskArea = "Kuta, Legian & Seminyak Alleys", Severity = "High", HowItWorks = "Unlicensed tiny booths advertise unrealistically high exchange rates, then subtly drop bills behind the counter while counting small IDR 50,000 notes.", HowToAvoid = "Exchange ONLY at authorized bank-grade changers (BMC / Central Kuta) or withdraw directly from BCA/Mandiri ATMs.", WhatToSay = "'No thank you, I only use BMC / bank ATMs.'" },
                    new() { Title = "Uluwatu Temple Monkey Snatching Glasses/Phones", RiskArea = "Uluwatu Cliff Path", Severity = "Medium", HowItWorks = "Clever macaques grab loose sunglasses, hats, and phones, trading them back only when handlers offer fruit (for a tip).", HowToAvoid = "Stow sunglasses, earrings, and loose water bottles inside a zipped backpack before entering Uluwatu.", WhatToSay = "Keep calm, hold phone with two hands, and never carry exposed snacks." }
                },
                PackingItems = packing,
                ShoppingItems = new List<ShoppingItem>
                {
                    new() { ItemName = "Handwoven Rattan Bags, Silver Jewelry & Balinese Coffee", Category = "Crafts & Coffee", WhereToBuy = "Ubud Art Market, Celuk Silver Village & Krisna Oleh-Oleh (fixed price)", PriceBenchmarkInr = 900, BargainingTip = "At Ubud Market start at 40–50% of opening quote with a smile; for zero haggling visit Krisna Oleh-Oleh.", TaxRefundNote = "VAT refund available at DPS Airport for participating stores on receipts ≥ IDR 500,000." }
                },
                LocalFoods = new List<LocalFood>
                {
                    new() { DishName = "Gado-Gado & Nasi Goreng Sayur", Description = "Steamed vegetables, tofu, and tempeh drizzled with warm roasted peanut sauce alongside smoky Indonesian fried rice.", DietaryTags = "pure_veg,vegan,halal,asian", TypicalPriceInr = 250, WhereToTry = "Ubud Warungs & Seminyak cafes", SafeEatingTip = "Specify 'Tanpa terasi' (no shrimp paste) for strict vegetarian/vegan." }
                }
            };
        }

        private static DestinationGuide BuildTokyoKyotoGuide()
        {
            var packing = BuildUniversalPackingItems();
            packing.AddRange(new PackingItem[]
            {
                new() { Scope = "WeatherSpecific", Category = "Footwear & Convenience", ItemName = "Slip-on walking shoes + small plastic pouch for personal trash + coin purse", WeatherCondition = "Urban Rail & Temples", Reason = "Japan has very few public trash bins, many temples require removing shoes, and coin lockers/shrines use ¥100 coins.", IsEssential = true },
                new() { Scope = "WeatherSpecific", Category = "Wardrobe", ItemName = "Compact umbrella + layered jacket (cool spring/autumn evenings)", WeatherCondition = "5°C Winter to 32°C Summer", Reason = "Weather shifts quickly between Tokyo bay breeze and Kyoto's basin hills.", IsEssential = true }
            });

            return new DestinationGuide
            {
                Slug = "tokyo-kyoto",
                DestinationName = "Tokyo & Kyoto",
                Country = "Japan",
                Region = "East Asia",
                HeroSubtitle = "Haneda/Narita arrivals, Shinkansen bullet train, Shibuya Sky, Fushimi Inari, Arashiyama & tax-free shopping.",
                PassportValidityRule = "Passport valid for the entire duration of stay (6+ months recommended).",
                VisaSummary = "South Korea, Singapore, USA, EU, and UK enjoy 90-day Visa-Free entry. Indian and Philippine citizens apply for a Japan e-Visa / sticker tourist visa prior to departure.",
                VisaByNationalityJson = ToJson(new List<NationalityVisaRuleDto>
                {
                    new() { Nationality = "India", VisaType = "Japan Tourist Visa / eVisa (via VFS)", MaxStay = "15–30 days", Notes = "Apply 2–3 weeks early; clear day-by-day itinerary required.", OfficialPortalUrl = "https://www.mofa.go.jp" },
                    new() { Nationality = "South Korea / Singapore / USA / EU / UK", VisaType = "90-Day Visa-Free", MaxStay = "90 days", Notes = "Complete Visit Japan Web QR before landing for rapid immigration & customs.", OfficialPortalUrl = "https://vjw-lp.digital.go.jp" },
                    new() { Nationality = "Philippines", VisaType = "Japan Tourist Visa (accredited agencies)", MaxStay = "15–30 days", Notes = "Carry printed hotel & flight itinerary.", OfficialPortalUrl = "https://www.mofa.go.jp" }
                }),
                ArrivalCardNotes = "Pre-register on Visit Japan Web (vjw-lp.digital.go.jp) before boarding to generate a unified Immigration + Customs QR code (skips paper forms).",
                CustomsRules = "Duty-free: 3 bottles alcohol (760 ml each), 200 cigarettes. Strictly NO meat products or fresh fruit; check restricted cold/sinus medicines (pseudoephedrine/codeine banned).",
                BestSeasons = "Late March – Mid April (Sakura) & November (Kyoto Autumn Crimson Maples).",
                WeatherProfile = "Mild spring/autumn (12–22°C), humid summer (26–34°C), crisp sunny winter (2–11°C).",
                DressCode = "Neat casual; remove shoes at tatami ryokans and select temple halls (wear clean socks!).",
                LocalCurrency = "JPY (Japanese Yen)",
                EmergencyNumbersJson = ToJson(new EmergencyContactsDto
                {
                    Police = "110",
                    Ambulance = "119",
                    TouristPolice = "050-3816-2787 (JNTO 24/7 Japan Visitor Hotline)",
                    EmbassyNotes = "All embassies are in central Tokyo (Minato/Chiyoda)."
                }),
                OfficialPortalsJson = ToJson(new List<OfficialPortalDto>
                {
                    new() { Name = "Visit Japan Web (Official Immigration & Customs QR)", Category = "Government / Arrival", Url = "https://vjw-lp.digital.go.jp", Description = "Official Digital Agency QR for airport immigration, customs, and tax-free shopping.", IsOfficialGovernment = true },
                    new() { Name = "SmartEX Shinkansen Official Booking", Category = "Government / Rail", Url = "https://smart-ex.jp", Description = "Direct Tokaido Shinkansen bullet train tickets (Tokyo ↔ Kyoto) with Mt. Fuji seat selection (Seat E!).", IsOfficialGovernment = true },
                    new() { Name = "Klook Japan & Shibuya Sky", Category = "Trusted Booking", Url = "https://www.klook.com/city/28-tokyo-things-to-do/", Description = "Shibuya Sky, teamLab Planets, Suica/ICOCA & Narita Express passes.", IsOfficialGovernment = false }
                }),
                HotelCheckInGuideJson = ToJson(new HotelCheckInGuideDto
                {
                    StandardCheckIn = "15:00 (strictly enforced — early check-in rarely available)",
                    StandardCheckOut = "10:00 – 11:00",
                    EarlyDropAndLuggageRules = "Hotels store luggage before 15:00; use Yamato Takkyubin luggage forwarding (¥2,200/suitcase) to ship large bags directly from your Tokyo hotel to your Kyoto hotel overnight!",
                    DepositExpectation = "No deposit at almost all business & boutique hotels.",
                    IdPassportPolicy = "Foreign visitors must legally carry their original passport at all times (also required for 10% Tax-Free shopping).",
                    WifiAndPowerNotes = "Type A flat-pin sockets (100V). Add Suica/PASMO directly inside Apple Wallet for instant tap-and-go rail & vending machines.",
                    LocalTaxesAndFees = "Tokyo/Kyoto accommodation tax (¥200–¥500/person/night) is sometimes collected at check-in."
                }),
                AttractionsJson = ToJson(new List<GuideAttractionDto>
                {
                    new() { Name = "Shibuya Sky Rooftop Observatory & teamLab Planets", Area = "Shibuya / Toyosu, Tokyo", Category = "Modern Icon", Summary = "360-degree open-air rooftop deck above Shibuya Crossing plus immersive barefoot digital art museum.", BookingPlatform = "Official / Klook", BookingUrl = "https://www.klook.com/city/28-tokyo-things-to-do/", EstimatedTicketInr = 1650, AdvanceBookingAlert = "Sunset slots (16:00–17:30) sell out 3–4 WEEKS ahead the moment tickets drop!", TimeSlots = "10:00–22:30 (strict timed entry)", CancellationPolicy = "Non-refundable timed tickets", IsNearbyFreeTimeSpot = false },
                    new() { Name = "Fushimi Inari Shrine & Arashiyama Bamboo Grove", Area = "Kyoto", Category = "Heritage & Free-Time", Summary = "Thousands of vermilion torii gates winding up Mt. Inari and towering emerald bamboo paths.", BookingPlatform = "Free Entry", BookingUrl = "https://www.japan.travel", EstimatedTicketInr = 0, AdvanceBookingAlert = "Visit at 06:30–07:30 AM for magical quiet photos before tour coaches arrive.", TimeSlots = "Open 24 hrs", CancellationPolicy = "Free entry", IsNearbyFreeTimeSpot = true }
                }),
                BudgetTemplateJson = ToJson(new BudgetTemplateDto
                {
                    DefaultDays = 7,
                    FlightsOrIntercityInr = 46000,
                    StayPerNightInr = 8500,
                    LocalTransitPerDayInr = 1100,
                    FoodPerDayInr = 2200,
                    AttractionTicketsInr = 7500,
                    SimOrEsimInr = 1200,
                    ShoppingInr = 10000,
                    ContingencyPercent = 10
                }),
                MatchKeywords = "tokyo,kyoto,osaka,shibuya,shinjuku,narita,haneda,japan,fuji",
                HubProcedures = new List<HubProcedure>
                {
                    new()
                    {
                        HubName = "Tokyo Haneda (HND) / Narita (NRT) International",
                        HubCode = "HND/NRT",
                        HubType = "Airport",
                        TransportMode = "Flight",
                        FlowType = "ArrivalInternational",
                        Title = "Tokyo Airport Arrival, Visit Japan Web QR & IC Card",
                        CheckInWindow = "40–60 mins from gate to rail platform",
                        StepsJson = ToJson(new[]
                        {
                            "Keep Visit Japan Web QR open for Immigration (biometric scan + landing sticker placed in passport).",
                            "Collect bags and scan Customs QR at the electronic customs kiosks before exiting.",
                            "Pick up a Welcome Suica card at the JR East Travel Service Center (or add Suica to Apple Wallet), withdraw JPY from 7-Bank ATMs, and board Tokyo Monorail/Keikyu (HND) or Narita Express/Skyliner (NRT)."
                        }),
                        BaggageNotes = "Ship extra large suitcases directly from the Yamato Airport counter to your hotel so you ride trains hands-free.",
                        ImmigrationCustomsNotes = "Keep the passport landing permission sticker intact for tax-free shopping.",
                        ExitAndSimNotes = "7-Eleven (7-Bank) ATMs accept nearly all international Visa/Mastercard debit cards with low fees."
                    },
                    new()
                    {
                        HubName = "Tokyo Station → Kyoto Station (Tokaido Shinkansen)",
                        HubCode = "TYO-SHINK",
                        HubType = "Train Station",
                        TransportMode = "Train",
                        FlowType = "DepartureDomestic",
                        Title = "Shinkansen Bullet Train Boarding & Oversized Bag Rule",
                        CheckInWindow = "Arrive 20 mins prior; trains depart to the exact second",
                        StepsJson = ToJson(new[]
                        {
                            "CRITICAL: Suitcases with combined L+W+H between 160–250 cm REQUIRE reserving an 'Oversized Baggage Area' seat on SmartEX (free when booked ahead; ¥1,000 penalty onboard).",
                            "Follow blue 'Shinkansen Transfer' gates, scan SmartEX QR or insert paper ticket + IC card.",
                            "Reserve Seat E (right side going Tokyo → Kyoto) for stunning Mount Fuji views around 45 mins after departure!"
                        }),
                        BaggageNotes = "Standard carry-on & medium suitcases (<160 cm total) fit easily on overhead racks.",
                        ImmigrationCustomsNotes = "Domestic rail — no passport or security checks.",
                        ExitAndSimNotes = "Buy a delicious Ekiben bento box at Tokyo Station's Ekibenya Matsuri before boarding."
                    }
                },
                TransitLegs = new List<TransitLeg>
                {
                    new() { RouteName = "Haneda Airport → Hamamatsucho / Shinjuku", FromHub = "HND Terminal 3", ToArea = "Central Tokyo", Mode = "Metro/Train", OperatorCategory = "Government / Public", ProviderName = "Tokyo Monorail / Keikyu Line", EstimatedCostInr = 320, DurationMinutes = 25, LuggageFriendliness = "Good (designated suitcase bays)", BoardingOrRentalPoint = "Direct indoor access from HND T3 Arrivals", Notes = "Tap Suica/PASMO card; runs every 4–6 minutes." },
                    new() { RouteName = "Narita Airport → Tokyo / Shinjuku", FromHub = "NRT T1 / T2", ToArea = "Central Tokyo", Mode = "Metro/Train", OperatorCategory = "Government / Public", ProviderName = "Narita Express (N'EX) / Keisei Skyliner", EstimatedCostInr = 1750, DurationMinutes = 53, LuggageFriendliness = "Excellent (locking luggage racks)", BoardingOrRentalPoint = "NRT B1 Rail Station", Notes = "Skyliner reaches Ueno in 41 minutes; N'EX goes direct to Tokyo, Shibuya & Shinjuku." },
                    new() { RouteName = "Kyoto Temple & Riverside Exploration", FromHub = "Kyoto Station / Arashiyama", ToArea = "Philosopher's Path & Kamo River", Mode = "E-Bike", OperatorCategory = "Private / Rental", ProviderName = "Kyoto Cycling Tour Project (KCTP)", EstimatedCostInr = 950, DurationMinutes = 180, LuggageFriendliness = "Front basket only", BoardingOrRentalPoint = "Kyoto Station Central Exit bicycle hub", Notes = "Kyoto is flat and magical by E-Bike — avoids crowded city buses!" }
                },
                Restaurants = new List<Restaurant>
                {
                    new() { Name = "T's Tantan (Tokyo Station) & Nataraj Pure Veg", Area = "Tokyo Station / Ginza / Shibuya", DietaryTags = "pure_veg,jain,vegan,asian,allergy_friendly", MustTryDishes = "Golden Sesame Vegan Tantanmen Ramen (T's Tantan), Jain Curry & Naan (Nataraj)", PriceRangeInr = "₹700 – ₹1,300 / person", SafeEatingTip = "T's Tantan is 100% plant-based (zero dashi fish stock!) right inside Tokyo Station Keiyo Street." },
                    new() { Name = "Ayam-Ya Halal Ramen & Honolu Kyoto", Area = "Okachimachi (Tokyo) & Central Kyoto", DietaryTags = "halal,non_veg,asian", MustTryDishes = "Rich Halal Chicken Paitan Ramen, Halal Gyoza, Karaage", PriceRangeInr = "₹750 – ₹1,250 / person", SafeEatingTip = "Certified Halal kitchens with prayer rooms on site." },
                    new() { Name = "Tsukiji Outer Market & Nishiki Market", Area = "Tokyo / Kyoto", DietaryTags = "seafood,non_veg,asian,street_food", MustTryDishes = "Tamagoyaki (sweet omelette), Fresh Sushi Bowls, Matcha Soft-Serve", PriceRangeInr = "₹600 – ₹1,500 / person", SafeEatingTip = "In Japan, eat street food standing beside the stall rather than walking while eating." }
                },
                PhotoSpots = new List<PhotoSpot>
                {
                    new() { Name = "Fushimi Inari Thousand Torii Tunnel", Area = "Kyoto", Coordinates = "34.9671, 135.7727", BestTimeOfDay = "Dawn (06:00 – 07:30)", LightingNote = "Soft early shafts glow through vermilion wooden pillars with zero people.", AngleTip = "Hike 15 minutes past the first Yotsutsuji crossroads where 80% of tourists turn back.", CrowdAvoidanceWindow = "Before 07:30 AM or illuminated after 20:00.", Tags = "shrine,iconic,sunrise", IsInstagramWorthy = true },
                    new() { Name = "Shibuya Sky Corner Glass Escalator & Deck", Area = "Shibuya, Tokyo", Coordinates = "35.6584, 139.7022", BestTimeOfDay = "Sunset / Blue Hour (16:45 – 18:15)", LightingNote = "Mt. Fuji silhouette glows pink on crisp winter/autumn sunsets before Tokyo neon ignites.", AngleTip = "Lock bags/hats in mandatory rooftop lockers; shoot Shibuya Scramble straight down from the north edge.", CrowdAvoidanceWindow = "Book timed entry 4 weeks in advance.", Tags = "skyline,sunset,modern", IsInstagramWorthy = true }
                },
                ScamAlerts = new List<ScamAlert>
                {
                    new() { Title = "Kabukicho / Roppongi Street Touts & Bar Overbilling", RiskArea = "Shinjuku Kabukicho & Roppongi Nightlife", Severity = "High", HowItWorks = "Friendly touts invite tourists into upstairs bars promising 'all-you-can-drink ¥3,000', then present inflated ¥50,000+ cover/seating bills.", HowToAvoid = "NEVER follow street touts in Kabukicho/Roppongi — choose well-reviewed izakayas directly from Google Maps/Tabelog.", WhatToSay = "'Daijoubu desu' (I'm fine, thank you) and keep walking without stopping." }
                },
                PackingItems = packing,
                ShoppingItems = new List<ShoppingItem>
                {
                    new() { ItemName = "Matcha Powder (Uji Kyoto), KitKat Flavors & Skincare", Category = "Snacks & Beauty", WhereToBuy = "Don Quijote, Matsumoto Kiyoshi & Uji Tea Shops", PriceBenchmarkInr = 850, BargainingTip = "Fixed pricing everywhere — never haggle in Japan. Present physical passport for 10% Tax-Free checkout!", TaxRefundNote = "Spend ≥ ¥5,000 (excl. tax) at a Tax-Free store with physical passport; sealed consumable bags must remain unopened until leaving Japan." }
                },
                LocalFoods = new List<LocalFood>
                {
                    new() { DishName = "Uji Matcha Parfait & Vegetable Tempura Soba", Description = "Stone-ground ceremonial Kyoto matcha layered with mochi and red bean, or crispy seasonal veggie tempura.", DietaryTags = "pure_veg,asian", TypicalPriceInr = 650, WhereToTry = "Nakamura Tokichi (Kyoto Station) & vegan soba shops", SafeEatingTip = "Standard soba/udon soup often uses bonito fish dashi — confirm 'katsuo-dashi nashi' (no fish broth) if strict veg." }
                }
            };
        }
    }
}
