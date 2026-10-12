using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class transactionid_add_bookingOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TransactionFrom",
                schema: "Prologue",
                table: "BookingOrder",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                schema: "Prologue",
                table: "BookingOrder",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransactionFrom",
                schema: "Prologue",
                table: "BookingOrder");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                schema: "Prologue",
                table: "BookingOrder");
        }
    }
}
