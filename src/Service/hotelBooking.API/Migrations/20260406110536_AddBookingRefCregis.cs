using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingRefCregis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BookingRef",
                schema: "Payment",
                table: "CregisPaymentRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookingRef",
                schema: "Payment",
                table: "CregisPaymentLog",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingRef",
                schema: "Payment",
                table: "CregisPaymentRequest");

            migrationBuilder.DropColumn(
                name: "BookingRef",
                schema: "Payment",
                table: "CregisPaymentLog");
        }
    }
}
