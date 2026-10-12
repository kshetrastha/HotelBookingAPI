using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class FieldAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentCancellationId",
                schema: "HotelRate",
                table: "Cancellation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Priority",
                schema: "HotelRate",
                table: "Cancellation",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentCancellationId",
                schema: "HotelRate",
                table: "Cancellation");

            migrationBuilder.DropColumn(
                name: "Priority",
                schema: "HotelRate",
                table: "Cancellation");
        }
    }
}
