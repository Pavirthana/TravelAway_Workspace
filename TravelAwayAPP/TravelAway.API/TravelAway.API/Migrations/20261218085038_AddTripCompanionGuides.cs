using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAway.API.Migrations
{
    /// <inheritdoc />
    public partial class AddTripCompanionGuides : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DestinationGuides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DestinationName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HeroSubtitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PassportValidityRule = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    VisaSummary = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    VisaByNationalityJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ArrivalCardNotes = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                    CustomsRules = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    BestSeasons = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    WeatherProfile = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    DressCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LocalCurrency = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    EmergencyNumbersJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OfficialPortalsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HotelCheckInGuideJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttractionsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BudgetTemplateJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatchKeywords = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DestinationGuides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HubProcedures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    HubName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    HubCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HubType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TransportMode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    FlowType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CheckInWindow = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StepsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaggageNotes = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                    ImmigrationCustomsNotes = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                    ExitAndSimNotes = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                    MinimumConnectionMinutes = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HubProcedures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HubProcedures_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LocalFoods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    DishName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DietaryTags = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    TypicalPriceInr = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    WhereToTry = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SafeEatingTip = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalFoods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocalFoods_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackingItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    WeatherCondition = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    IsEssential = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingItems_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhotoSpots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Area = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    Coordinates = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    BestTimeOfDay = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    LightingNote = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AngleTip = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    CrowdAvoidanceWindow = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsInstagramWorthy = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhotoSpots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhotoSpots_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Restaurants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Area = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DietaryTags = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    MustTryDishes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PriceRangeInr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SafeEatingTip = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MapLink = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restaurants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Restaurants_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScamAlerts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    RiskArea = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HowItWorks = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    HowToAvoid = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    WhatToSay = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScamAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScamAlerts_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    WhereToBuy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceBenchmarkInr = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BargainingTip = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    TaxRefundNote = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingItems_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransitLegs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DestinationGuideId = table.Column<int>(type: "int", nullable: false),
                    RouteName = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    FromHub = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ToArea = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    OperatorCategory = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    EstimatedCostInr = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    LuggageFriendliness = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    BoardingOrRentalPoint = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BookingUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransitLegs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransitLegs_DestinationGuides_DestinationGuideId",
                        column: x => x.DestinationGuideId,
                        principalTable: "DestinationGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DestinationGuides_Country",
                table: "DestinationGuides",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_DestinationGuides_DestinationName",
                table: "DestinationGuides",
                column: "DestinationName");

            migrationBuilder.CreateIndex(
                name: "IX_DestinationGuides_Slug",
                table: "DestinationGuides",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HubProcedures_DestinationGuideId_TransportMode_FlowType",
                table: "HubProcedures",
                columns: new[] { "DestinationGuideId", "TransportMode", "FlowType" });

            migrationBuilder.CreateIndex(
                name: "IX_LocalFoods_DestinationGuideId",
                table: "LocalFoods",
                column: "DestinationGuideId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingItems_DestinationGuideId_Scope",
                table: "PackingItems",
                columns: new[] { "DestinationGuideId", "Scope" });

            migrationBuilder.CreateIndex(
                name: "IX_PhotoSpots_DestinationGuideId",
                table: "PhotoSpots",
                column: "DestinationGuideId");

            migrationBuilder.CreateIndex(
                name: "IX_Restaurants_DestinationGuideId",
                table: "Restaurants",
                column: "DestinationGuideId");

            migrationBuilder.CreateIndex(
                name: "IX_ScamAlerts_DestinationGuideId",
                table: "ScamAlerts",
                column: "DestinationGuideId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingItems_DestinationGuideId",
                table: "ShoppingItems",
                column: "DestinationGuideId");

            migrationBuilder.CreateIndex(
                name: "IX_TransitLegs_DestinationGuideId_Mode_OperatorCategory",
                table: "TransitLegs",
                columns: new[] { "DestinationGuideId", "Mode", "OperatorCategory" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HubProcedures");

            migrationBuilder.DropTable(
                name: "LocalFoods");

            migrationBuilder.DropTable(
                name: "PackingItems");

            migrationBuilder.DropTable(
                name: "PhotoSpots");

            migrationBuilder.DropTable(
                name: "Restaurants");

            migrationBuilder.DropTable(
                name: "ScamAlerts");

            migrationBuilder.DropTable(
                name: "ShoppingItems");

            migrationBuilder.DropTable(
                name: "TransitLegs");

            migrationBuilder.DropTable(
                name: "DestinationGuides");
        }
    }
}
