using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class DeleteTenantTemp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "ZonePlace");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "Zone");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "VehicleType ");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "VehicleType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Users",
                table: "UserDetail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Booking",
                table: "UserDetail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Prologue",
                table: "TravelAffiliateHotels");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Payment",
                table: "TransactionLog");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Users",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "SurChargeType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "SurCharge");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "SubCategory");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "StaticPrice");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "StaticDetail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "SICPrice");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Coupon",
                table: "ServiceRestriction");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Booking",
                table: "SelectedRoomDetail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Booking",
                table: "SelectedRoom");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Client",
                table: "SearchHistory");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "RoomType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "RoomPhoto");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "RoomFacilities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "RoomAttribute");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "RoomAmenities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "RestrictionType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "Restriction");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "RequestRoomPrice");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "Request");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "RatePlan");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "Rate");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "Property");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "PriceRange");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "PricePerService");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "Price");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "PopularLandmark");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Tour",
                table: "PopularDestiation");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "Place");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "PhotoCategory");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "PaxRange");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Dynamic",
                table: "Page");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "MealType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "MealPlan");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Booking",
                table: "MealPlan");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "MasterPriceField");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "MarketRestriction");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Tour",
                table: "LocalWeather");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "Itinerary");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "InventoryConfiguration");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Prologue",
                table: "InternalHotels");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "Inclusions");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Setting",
                table: "HotelSupplierSettings");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "HotelSubChain");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelStories");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomNumber");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomFacilities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomAmenities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Setting",
                table: "HotelPaymentConfig");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelFacilities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelDetails");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelContactPerson");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelConfiguration");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Setting",
                table: "HotelCommission");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "HotelChain");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelBeddingType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelBeddings");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelAmenities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelAddress");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Users",
                table: "Hotel");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "Hotel");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Tour",
                table: "Guide");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "GroupName");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Setting",
                table: "Global");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Media",
                table: "FileMapping");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Media",
                table: "FileDetail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "Facilities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "ExtraBedConfig");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Setting",
                table: "ExternalHotelSurcharge");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "EBankCode");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "DetailZone ");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Booking",
                table: "DetailList");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "Detail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Enquiries",
                table: "Detail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Coupon",
                table: "Detail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Booking",
                table: "Detail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Blog",
                table: "Detail");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "Destination");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "DayToDayItinerary");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Forex",
                table: "CurrencyRate");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Payment",
                table: "CregisPaymentRequest");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Payment",
                table: "CregisPaymentLog");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "CountryWiseGroup");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "ContactType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Client",
                table: "ContactPerson");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "ClientType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Users",
                table: "ClientGVCTokenAddress");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Coupon",
                table: "ClaimHistory ");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "ChildMealPlan");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "ChildExtraBedConfig");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "ChildConfig");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "Chargeables");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "Category");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "CancellationPolicy");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Transfer",
                table: "Cancellation");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Package",
                table: "Cancellation");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "Cancellation");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingResponseLog");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingOrder");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingCancelLog");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "BoardBasis");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Tour",
                table: "BestVisitTime");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "BeddingType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "BeddingRoomTypeMatrix");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Hotel",
                table: "BeddingRoomTypeAttribute");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "Amenities");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "HotelRate",
                table: "Allotment");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "Master",
                table: "Activity");

            migrationBuilder.CreateTable(
                name: "Tenants",
                schema: "Setting",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenants", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_Key",
                schema: "Setting",
                table: "Tenants",
                column: "Key",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tenants",
                schema: "Setting");

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "ZonePlace",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "Zone",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "VehicleType ",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "VehicleType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Users",
                table: "UserDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Booking",
                table: "UserDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Payment",
                table: "TransactionLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Users",
                table: "Transaction",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "Transaction",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "SurChargeType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "SurCharge",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "SubCategory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "StaticPrice",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "StaticDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "SICPrice",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Coupon",
                table: "ServiceRestriction",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Booking",
                table: "SelectedRoomDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Booking",
                table: "SelectedRoom",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Client",
                table: "SearchHistory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "RoomType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "RoomPhoto",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "RoomFacilities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "RoomAttribute",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "RoomAmenities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "RestrictionType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Restriction",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "RequestRoomPrice",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "Request",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "RatePlan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Rate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "Property",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "PriceRange",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "PricePerService",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "Price",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "PopularLandmark",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Tour",
                table: "PopularDestiation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "Place",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "PhotoCategory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "PaxRange",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Dynamic",
                table: "Page",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "MealType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "MealPlan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Booking",
                table: "MealPlan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "MasterPriceField",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "MarketRestriction",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Tour",
                table: "LocalWeather",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "Itinerary",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "InventoryConfiguration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Prologue",
                table: "InternalHotels",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "Inclusions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Setting",
                table: "HotelSupplierSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "HotelSubChain",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelStories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomNumber",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomFacilities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomAmenities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Setting",
                table: "HotelPaymentConfig",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelFacilities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelContactPerson",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelConfiguration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Setting",
                table: "HotelCommission",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "HotelChain",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelBeddingType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelBeddings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelAmenities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelAddress",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Users",
                table: "Hotel",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "Hotel",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Tour",
                table: "Guide",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "GroupName",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Setting",
                table: "Global",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Media",
                table: "FileMapping",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Media",
                table: "FileDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "Facilities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "ExtraBedConfig",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Setting",
                table: "ExternalHotelSurcharge",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "EBankCode",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "DetailZone ",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Booking",
                table: "DetailList",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "Detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Enquiries",
                table: "Detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Coupon",
                table: "Detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Booking",
                table: "Detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Blog",
                table: "Detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "Destination",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "DayToDayItinerary",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Forex",
                table: "CurrencyRate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Payment",
                table: "CregisPaymentRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Payment",
                table: "CregisPaymentLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "CountryWiseGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "ContactType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Client",
                table: "ContactPerson",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "ClientType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Users",
                table: "ClientGVCTokenAddress",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Coupon",
                table: "ClaimHistory ",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "ChildMealPlan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "ChildExtraBedConfig",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "ChildConfig",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Chargeables",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "Category",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "CancellationPolicy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Transfer",
                table: "Cancellation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Package",
                table: "Cancellation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Cancellation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingResponseLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingOrder",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingCancelLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "BoardBasis",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Tour",
                table: "BestVisitTime",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "BeddingType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "BeddingRoomTypeMatrix",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Hotel",
                table: "BeddingRoomTypeAttribute",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "Amenities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Allotment",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                schema: "Master",
                table: "Activity",
                type: "int",
                nullable: true);
        }
    }
}
