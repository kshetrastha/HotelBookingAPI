using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class schemaFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "ExternalHotelSurcharge",
                schema: "Settings",
                newName: "ExternalHotelSurcharge",
                newSchema: "Setting");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Settings");

            migrationBuilder.RenameTable(
                name: "ExternalHotelSurcharge",
                schema: "Setting",
                newName: "ExternalHotelSurcharge",
                newSchema: "Settings");
        }
    }
}
