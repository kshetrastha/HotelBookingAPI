using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class changes_externalSurcharge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsChild",
                schema: "Setting",
                table: "ExternalHotelSurcharge");

            migrationBuilder.AddColumn<Guid>(
                name: "SurchargeId",
                schema: "Setting",
                table: "ExternalHotelSurcharge",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SurchargeId",
                schema: "Setting",
                table: "ExternalHotelSurcharge");

            migrationBuilder.AddColumn<bool>(
                name: "IsChild",
                schema: "Setting",
                table: "ExternalHotelSurcharge",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
