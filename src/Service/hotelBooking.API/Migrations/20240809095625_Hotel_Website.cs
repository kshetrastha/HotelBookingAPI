using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Hotel_Website : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Website",
                schema: "Hotel",
                table: "HotelDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalExtraBed",
                schema: "Hotel",
                table: "HotelConfiguration",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Website",
                schema: "Hotel",
                table: "HotelDetails");

            migrationBuilder.DropColumn(
                name: "TotalExtraBed",
                schema: "Hotel",
                table: "HotelConfiguration");
        }
    }
}
