using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class City_AddressLine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelAddress_City_CityId",
                schema: "Hotel",
                table: "HotelAddress");

            migrationBuilder.DropIndex(
                name: "IX_HotelAddress_CityId",
                schema: "Hotel",
                table: "HotelAddress");

            migrationBuilder.DropColumn(
                name: "CityId",
                schema: "Hotel",
                table: "HotelAddress");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine1",
                schema: "Hotel",
                table: "HotelAddress",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine2",
                schema: "Hotel",
                table: "HotelAddress",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "Hotel",
                table: "HotelAddress",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressLine1",
                schema: "Hotel",
                table: "HotelAddress");

            migrationBuilder.DropColumn(
                name: "AddressLine2",
                schema: "Hotel",
                table: "HotelAddress");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "Hotel",
                table: "HotelAddress");

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                schema: "Hotel",
                table: "HotelAddress",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_HotelAddress_CityId",
                schema: "Hotel",
                table: "HotelAddress",
                column: "CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_HotelAddress_City_CityId",
                schema: "Hotel",
                table: "HotelAddress",
                column: "CityId",
                principalSchema: "Region",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
