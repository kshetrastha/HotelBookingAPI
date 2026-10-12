using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Restriction_Update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "HotelRoomTypeId",
                schema: "HotelRate",
                table: "Restriction",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RatePlanId",
                schema: "HotelRate",
                table: "Restriction",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Restriction_HotelRoomTypeId",
                schema: "HotelRate",
                table: "Restriction",
                column: "HotelRoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Restriction_RatePlanId",
                schema: "HotelRate",
                table: "Restriction",
                column: "RatePlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Restriction_HotelRoomType_HotelRoomTypeId",
                schema: "HotelRate",
                table: "Restriction",
                column: "HotelRoomTypeId",
                principalSchema: "Hotel",
                principalTable: "HotelRoomType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Restriction_RatePlan_RatePlanId",
                schema: "HotelRate",
                table: "Restriction",
                column: "RatePlanId",
                principalSchema: "HotelRate",
                principalTable: "RatePlan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Restriction_HotelRoomType_HotelRoomTypeId",
                schema: "HotelRate",
                table: "Restriction");

            migrationBuilder.DropForeignKey(
                name: "FK_Restriction_RatePlan_RatePlanId",
                schema: "HotelRate",
                table: "Restriction");

            migrationBuilder.DropIndex(
                name: "IX_Restriction_HotelRoomTypeId",
                schema: "HotelRate",
                table: "Restriction");

            migrationBuilder.DropIndex(
                name: "IX_Restriction_RatePlanId",
                schema: "HotelRate",
                table: "Restriction");

            migrationBuilder.DropColumn(
                name: "HotelRoomTypeId",
                schema: "HotelRate",
                table: "Restriction");

            migrationBuilder.DropColumn(
                name: "RatePlanId",
                schema: "HotelRate",
                table: "Restriction");
        }
    }
}
