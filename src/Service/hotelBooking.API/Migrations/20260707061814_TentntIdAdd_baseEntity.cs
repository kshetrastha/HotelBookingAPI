using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class TentntIdAdd_baseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "ZonePlace",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "Zone",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "VehicleType ",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "VehicleType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Users",
                table: "UserDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Booking",
                table: "UserDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Prologue",
                table: "TravelAffiliateHotels",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Payment",
                table: "TransactionLog",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Users",
                table: "Transaction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "Transaction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "SurChargeType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "SurCharge",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "SubCategory",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "StaticPrice",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "StaticDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "SICPrice",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Coupon",
                table: "ServiceRestriction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Booking",
                table: "SelectedRoomDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Booking",
                table: "SelectedRoom",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Client",
                table: "SearchHistory",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "RoomType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "RoomPhoto",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "RoomFacilities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "RoomAttribute",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "RoomAmenities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "RestrictionType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Restriction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "RequestRoomPrice",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "Request",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "RatePlan",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Rate",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "Property",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "PriceRange",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "PricePerService",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "Price",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "PopularLandmark",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Tour",
                table: "PopularDestiation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "Place",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "PhotoCategory",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "PaxRange",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Dynamic",
                table: "Page",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "MealType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "MealPlan",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Booking",
                table: "MealPlan",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "MasterPriceField",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "MarketRestriction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Tour",
                table: "LocalWeather",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "Itinerary",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "InventoryConfiguration",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Prologue",
                table: "InternalHotels",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "Inclusions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Setting",
                table: "HotelSupplierSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "HotelSubChain",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelStories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomNumber",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomFacilities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelRoomAmenities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Setting",
                table: "HotelPaymentConfig",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelFacilities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelContactPerson",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelConfiguration",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Setting",
                table: "HotelCommission",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "HotelChain",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelBeddingType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelBeddings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelAmenities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "HotelAddress",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Users",
                table: "Hotel",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "Hotel",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Tour",
                table: "Guide",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "GroupName",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Setting",
                table: "Global",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Media",
                table: "FileMapping",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Media",
                table: "FileDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "Facilities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "ExtraBedConfig",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Setting",
                table: "ExternalHotelSurcharge",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "EBankCode",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "DetailZone ",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Booking",
                table: "DetailList",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "Detail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Enquiries",
                table: "Detail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Coupon",
                table: "Detail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Booking",
                table: "Detail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Blog",
                table: "Detail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "Destination",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "DayToDayItinerary",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Forex",
                table: "CurrencyRate",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Payment",
                table: "CregisPaymentRequest",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Payment",
                table: "CregisPaymentLog",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "CountryWiseGroup",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "ContactType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Client",
                table: "ContactPerson",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "ClientType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Users",
                table: "ClientGVCTokenAddress",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Coupon",
                table: "ClaimHistory ",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "ChildMealPlan",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "ChildExtraBedConfig",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "ChildConfig",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Chargeables",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "Category",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "CancellationPolicy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Transfer",
                table: "Cancellation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Package",
                table: "Cancellation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Cancellation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingResponseLog",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingOrder",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Prologue",
                table: "BookingCancelLog",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "BoardBasis",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Tour",
                table: "BestVisitTime",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "BeddingType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "BeddingRoomTypeMatrix",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Hotel",
                table: "BeddingRoomTypeAttribute",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "Amenities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "HotelRate",
                table: "Allotment",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "Master",
                table: "Activity",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
