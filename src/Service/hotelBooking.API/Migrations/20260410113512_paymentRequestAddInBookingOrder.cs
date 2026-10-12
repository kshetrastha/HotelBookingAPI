using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class paymentRequestAddInBookingOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactPersonJson",
                schema: "Prologue",
                table: "BookingOrder",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentRequest",
                schema: "Prologue",
                table: "BookingOrder",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentResponse",
                schema: "Prologue",
                table: "BookingOrder",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactPersonJson",
                schema: "Prologue",
                table: "BookingOrder");

            migrationBuilder.DropColumn(
                name: "PaymentRequest",
                schema: "Prologue",
                table: "BookingOrder");

            migrationBuilder.DropColumn(
                name: "PaymentResponse",
                schema: "Prologue",
                table: "BookingOrder");
        }
    }
}
