using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class TransferBookingDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PerChild1",
                schema: "Transfer",
                table: "Request");

            migrationBuilder.RenameColumn(
                name: "PerChild2",
                schema: "Transfer",
                table: "Request",
                newName: "PerChild");

            migrationBuilder.AddColumn<Guid>(
                name: "PriceTypeId",
                schema: "Transfer",
                table: "Request",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "PricingType",
                schema: "Transfer",
                table: "Request",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleCount",
                schema: "Transfer",
                table: "Request",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VehicleTypeId",
                schema: "Transfer",
                table: "Request",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriceTypeId",
                schema: "Transfer",
                table: "Request");

            migrationBuilder.DropColumn(
                name: "PricingType",
                schema: "Transfer",
                table: "Request");

            migrationBuilder.DropColumn(
                name: "VehicleCount",
                schema: "Transfer",
                table: "Request");

            migrationBuilder.DropColumn(
                name: "VehicleTypeId",
                schema: "Transfer",
                table: "Request");

            migrationBuilder.RenameColumn(
                name: "PerChild",
                schema: "Transfer",
                table: "Request",
                newName: "PerChild2");

            migrationBuilder.AddColumn<double>(
                name: "PerChild1",
                schema: "Transfer",
                table: "Request",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
