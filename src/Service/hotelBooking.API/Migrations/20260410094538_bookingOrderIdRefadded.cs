using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class bookingOrderIdRefadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BookingOrderId",
                schema: "Prologue",
                table: "BookingResponseLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookingRef",
                schema: "Prologue",
                table: "BookingOrder",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingOrderId",
                schema: "Prologue",
                table: "BookingResponseLog");

            migrationBuilder.DropColumn(
                name: "BookingRef",
                schema: "Prologue",
                table: "BookingOrder");
        }
    }
}
