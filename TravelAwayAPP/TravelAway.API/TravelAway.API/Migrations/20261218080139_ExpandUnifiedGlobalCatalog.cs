using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAway.API.Migrations
{
    /// <inheritdoc />
    public partial class ExpandUnifiedGlobalCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BaggageAllowance",
                table: "Vehicles",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Destination",
                table: "Vehicles",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationMinutes",
                table: "Vehicles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GearIncluded",
                table: "Vehicles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "InstantConfirmation",
                table: "Vehicles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "Vehicles",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PricingUnit",
                table: "Vehicles",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "per day");

            migrationBuilder.AddColumn<string>(
                name: "SeatClass",
                table: "Vehicles",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Stops",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ItineraryLegs",
                table: "Packages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "Packages",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tier",
                table: "Packages",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "Mid-Range");

            migrationBuilder.AddColumn<bool>(
                name: "BeachAccess",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BreakfastIncluded",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FamilyRooms",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FreeCancellation",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "GuestReviewScore",
                table: "Hotels",
                type: "decimal(3,1)",
                precision: 3,
                scale: 1,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "HasPool",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasWifi",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PayAtProperty",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PetFriendly",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PropertyType",
                table: "Hotels",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "Hotel");

            migrationBuilder.AddColumn<string>(
                name: "RoomOptions",
                table: "Hotels",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_Destination",
                table: "Vehicles",
                column: "Destination");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_Origin",
                table: "Vehicles",
                column: "Origin");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_Country",
                table: "Packages",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_Tier",
                table: "Packages",
                column: "Tier");

            migrationBuilder.CreateIndex(
                name: "IX_Hotels_PropertyType",
                table: "Hotels",
                column: "PropertyType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vehicles_Destination",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_Origin",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Packages_Country",
                table: "Packages");

            migrationBuilder.DropIndex(
                name: "IX_Packages_Tier",
                table: "Packages");

            migrationBuilder.DropIndex(
                name: "IX_Hotels_PropertyType",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "BaggageAllowance",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Destination",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "DurationMinutes",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "GearIncluded",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "InstantConfirmation",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Origin",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "PricingUnit",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "SeatClass",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Stops",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "ItineraryLegs",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "Tier",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "BeachAccess",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "BreakfastIncluded",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "FamilyRooms",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "FreeCancellation",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "GuestReviewScore",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "HasPool",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "HasWifi",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "PayAtProperty",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "PetFriendly",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "PropertyType",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "RoomOptions",
                table: "Hotels");
        }
    }
}
