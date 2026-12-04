using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class TravelAffiliateSyncAndRoomPrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeenAt",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastSyncRunId",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TPCountryCode",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "ContentSyncedAt",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MinPriceRoomName",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PriceAdults",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PriceSyncedAt",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TPCountryCode",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telephone",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TravelAffiliateHotelRoomPrices",
                schema: "Prologue",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TpHotelId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RoomId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RoomName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomTypeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoomType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RatePlanCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RateCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBreakfastIncluded = table.Column<bool>(type: "bit", nullable: false),
                    OnRequest = table.Column<bool>(type: "bit", nullable: false),
                    FreeCancellationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CheckIn = table.Column<DateTime>(type: "date", nullable: false),
                    CheckOut = table.Column<DateTime>(type: "date", nullable: false),
                    Adults = table.Column<int>(type: "int", nullable: false),
                    Rooms = table.Column<int>(type: "int", nullable: false),
                    SyncRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SyncedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TravelAffiliateHotelRoomPrices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TravelAffiliateSyncRun",
                schema: "Prologue",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TriggerSource = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TriggeredBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TriggeredByName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CountryIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryCodes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TPCityId = table.Column<int>(type: "int", nullable: true),
                    Steps = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MachineName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FireInstanceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QueuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationMs = table.Column<long>(type: "bigint", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CurrentStep = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProgressMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountriesProcessed = table.Column<int>(type: "int", nullable: false),
                    CitiesFetched = table.Column<int>(type: "int", nullable: false),
                    CitiesAdded = table.Column<int>(type: "int", nullable: false),
                    CitiesUpdated = table.Column<int>(type: "int", nullable: false),
                    CitiesFailed = table.Column<int>(type: "int", nullable: false),
                    HotelsFetched = table.Column<int>(type: "int", nullable: false),
                    HotelsInserted = table.Column<int>(type: "int", nullable: false),
                    HotelsUpdated = table.Column<int>(type: "int", nullable: false),
                    HotelsDeactivated = table.Column<int>(type: "int", nullable: false),
                    ContentSaved = table.Column<int>(type: "int", nullable: false),
                    ContentFailed = table.Column<int>(type: "int", nullable: false),
                    HotelsPriced = table.Column<int>(type: "int", nullable: false),
                    HotelsWithoutRates = table.Column<int>(type: "int", nullable: false),
                    PriceRowsSaved = table.Column<int>(type: "int", nullable: false),
                    PricesFailed = table.Column<int>(type: "int", nullable: false),
                    ApiCalls = table.Column<int>(type: "int", nullable: false),
                    ApiFailures = table.Column<int>(type: "int", nullable: false),
                    ErrorCount = table.Column<int>(type: "int", nullable: false),
                    ErrorSummary = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TravelAffiliateSyncRun", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TravelAffiliateSyncRunItem",
                schema: "Prologue",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SyncRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Step = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    TPCityId = table.Column<int>(type: "int", nullable: true),
                    CityName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TpHotelId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HotelName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HttpStatus = table.Column<int>(type: "int", nullable: true),
                    DurationMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TravelAffiliateSyncRunItem", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateHotels_TPCityId",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                column: "TPCityId");

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateHotels_TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                column: "TpHotelId");

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateHotelDetails_TPCityId_MinPrice",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                columns: new[] { "TPCityId", "MinPrice" });

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateHotelDetails_TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                column: "TpHotelId");

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateHotelRoomPrices_TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotelRoomPrices",
                column: "TpHotelId");

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateSyncRun_StartedAt",
                schema: "Prologue",
                table: "TravelAffiliateSyncRun",
                column: "StartedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateSyncRun_Status",
                schema: "Prologue",
                table: "TravelAffiliateSyncRun",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateSyncRunItem_CreatedAt",
                schema: "Prologue",
                table: "TravelAffiliateSyncRunItem",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateSyncRunItem_SyncRunId_Step_Action",
                schema: "Prologue",
                table: "TravelAffiliateSyncRunItem",
                columns: new[] { "SyncRunId", "Step", "Action" });

            migrationBuilder.CreateIndex(
                name: "IX_TravelAffiliateSyncRunItem_TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateSyncRunItem",
                column: "TpHotelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TravelAffiliateHotelRoomPrices",
                schema: "Prologue");

            migrationBuilder.DropTable(
                name: "TravelAffiliateSyncRun",
                schema: "Prologue");

            migrationBuilder.DropTable(
                name: "TravelAffiliateSyncRunItem",
                schema: "Prologue");

            migrationBuilder.DropIndex(
                name: "IX_TravelAffiliateHotels_TPCityId",
                schema: "Prologue",
                table: "TravelAffiliateHotels");

            migrationBuilder.DropIndex(
                name: "IX_TravelAffiliateHotels_TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotels");

            migrationBuilder.DropIndex(
                name: "IX_TravelAffiliateHotelDetails_TPCityId_MinPrice",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.DropIndex(
                name: "IX_TravelAffiliateHotelDetails_TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.DropColumn(
                name: "LastSeenAt",
                schema: "Prologue",
                table: "TravelAffiliateHotels");

            migrationBuilder.DropColumn(
                name: "LastSyncRunId",
                schema: "Prologue",
                table: "TravelAffiliateHotels");

            migrationBuilder.DropColumn(
                name: "TPCountryCode",
                schema: "Prologue",
                table: "TravelAffiliateHotels");

            migrationBuilder.DropColumn(
                name: "ContentSyncedAt",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.DropColumn(
                name: "MinPriceRoomName",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.DropColumn(
                name: "PriceAdults",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.DropColumn(
                name: "PriceSyncedAt",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.DropColumn(
                name: "TPCountryCode",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.DropColumn(
                name: "Telephone",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails");

            migrationBuilder.AlterColumn<string>(
                name: "TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "TpHotelId",
                schema: "Prologue",
                table: "TravelAffiliateHotelDetails",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
