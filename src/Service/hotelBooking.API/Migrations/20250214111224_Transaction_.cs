using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Transaction_ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Detail_BookingDetailId",
                schema: "Hotel",
                table: "Transaction");
            
            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Detail_BookingDetailId",
                schema: "Users",
                table: "Transaction");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_BookingDetailId",
                schema: "Users",
                table: "Transaction");

            migrationBuilder.DropIndex(
                name: "IX_Itinerary_StaticDetailId",
                schema: "Package",
                table: "Itinerary");

            migrationBuilder.DropColumn(
                name: "BookingDetailId",
                schema: "Users",
                table: "Transaction");

            migrationBuilder.AddColumn<int>(
                name: "TransactionFor",
                schema: "Users",
                table: "Transaction",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Booking",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nationality = table.Column<int>(type: "int", nullable: true),
                    CheckInDate = table.Column<DateTime>(type: "date", nullable: false),
                    BookingNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Room = table.Column<int>(type: "int", nullable: false),
                    Adult = table.Column<int>(type: "int", nullable: false),
                    Child = table.Column<int>(type: "int", nullable: false),
                    BookingStatus = table.Column<int>(type: "int", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    StaticDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentRequest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentResponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionFrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Booking", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Booking_StaticDetail_StaticDetailId",
                        column: x => x.StaticDetailId,
                        principalSchema: "Package",
                        principalTable: "StaticDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContactPerson",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPerson", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactPerson_Booking_PackageBookingId",
                        column: x => x.PackageBookingId,
                        principalSchema: "Package",
                        principalTable: "Booking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequestRoomPrice",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomWithPrice = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PackageBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestRoomPrice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestRoomPrice_Booking_PackageBookingId",
                        column: x => x.PackageBookingId,
                        principalSchema: "Package",
                        principalTable: "Booking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Itinerary_StaticDetailId",
                schema: "Package",
                table: "Itinerary",
                column: "StaticDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Booking_StaticDetailId",
                schema: "Package",
                table: "Booking",
                column: "StaticDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactPerson_PackageBookingId",
                schema: "Package",
                table: "ContactPerson",
                column: "PackageBookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequestRoomPrice_PackageBookingId",
                schema: "Package",
                table: "RequestRoomPrice",
                column: "PackageBookingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactPerson",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "RequestRoomPrice",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "Booking",
                schema: "Package");

            migrationBuilder.DropIndex(
                name: "IX_Itinerary_StaticDetailId",
                schema: "Package",
                table: "Itinerary");

            migrationBuilder.DropColumn(
                name: "TransactionFor",
                schema: "Users",
                table: "Transaction");

            migrationBuilder.AddColumn<Guid>(
                name: "BookingDetailId",
                schema: "Users",
                table: "Transaction",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_BookingDetailId",
                schema: "Users",
                table: "Transaction",
                column: "BookingDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Itinerary_StaticDetailId",
                schema: "Package",
                table: "Itinerary",
                column: "StaticDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Detail_BookingDetailId",
                schema: "Users",
                table: "Transaction",
                column: "BookingDetailId",
                principalSchema: "Booking",
                principalTable: "Detail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
