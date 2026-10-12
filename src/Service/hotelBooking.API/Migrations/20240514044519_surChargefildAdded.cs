using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class surChargefildAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccommodationPeriodType",
                schema: "Master",
                table: "SurChargeType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AccommodationType",
                schema: "Master",
                table: "SurChargeType",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccommodationPeriodType",
                schema: "Master",
                table: "SurChargeType");

            migrationBuilder.DropColumn(
                name: "AccommodationType",
                schema: "Master",
                table: "SurChargeType");
        }
    }
}
