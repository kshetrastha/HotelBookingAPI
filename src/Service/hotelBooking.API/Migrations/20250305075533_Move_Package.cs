using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Move_Package : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM [Package].[RequestRoomPrice]");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestRoomPrice_Booking_PackageBookingId",
                schema: "Package",
                table: "RequestRoomPrice");

            migrationBuilder.DropTable(
                name: "ContactPerson",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "Booking",
                schema: "Package");

            migrationBuilder.RenameColumn(
                name: "PackageBookingId",
                schema: "Package",
                table: "RequestRoomPrice",
                newName: "BookingDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_RequestRoomPrice_PackageBookingId",
                schema: "Package",
                table: "RequestRoomPrice",
                newName: "IX_RequestRoomPrice_BookingDetailId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CheckOutDate",
                schema: "Booking",
                table: "Detail",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "date");

            migrationBuilder.AddColumn<int>(
                name: "Service",
                schema: "Booking",
                table: "Detail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceId",
                schema: "Booking",
                table: "Detail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestRoomPrice_Detail_BookingDetailId",
                schema: "Package",
                table: "RequestRoomPrice",
                column: "BookingDetailId",
                principalSchema: "Booking",
                principalTable: "Detail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(@"UPDATE t1
                SET t1.ServiceId = t2.HotelId
                FROM Booking.Detail t1
                INNER JOIN Booking.SelectedRoom t2
                ON t1.Id = t2.BookingDetailId
                WHERE [Service]=1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestRoomPrice_Detail_BookingDetailId",
                schema: "Package",
                table: "RequestRoomPrice");

            migrationBuilder.DropColumn(
                name: "Service",
                schema: "Booking",
                table: "Detail");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                schema: "Booking",
                table: "Detail");

            migrationBuilder.RenameColumn(
                name: "BookingDetailId",
                schema: "Package",
                table: "RequestRoomPrice",
                newName: "PackageBookingId");

            migrationBuilder.RenameIndex(
                name: "IX_RequestRoomPrice_BookingDetailId",
                schema: "Package",
                table: "RequestRoomPrice",
                newName: "IX_RequestRoomPrice_PackageBookingId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CheckOutDate",
                schema: "Booking",
                table: "Detail",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Booking",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StaticDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Adult = table.Column<int>(type: "int", nullable: false),
                    BookingNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BookingStatus = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "date", nullable: false),
                    Child = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nationality = table.Column<int>(type: "int", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentRequest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentResponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    Room = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransactionFrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                    PackageBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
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

            migrationBuilder.AddForeignKey(
                name: "FK_RequestRoomPrice_Booking_PackageBookingId",
                schema: "Package",
                table: "RequestRoomPrice",
                column: "PackageBookingId",
                principalSchema: "Package",
                principalTable: "Booking",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
