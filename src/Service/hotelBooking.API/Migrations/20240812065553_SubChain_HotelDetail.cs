using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class SubChain_HotelDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "HotelSubChainId",
                schema: "Hotel",
                table: "HotelDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HotelDetails_HotelSubChainId",
                schema: "Hotel",
                table: "HotelDetails",
                column: "HotelSubChainId");

            migrationBuilder.AddForeignKey(
                name: "FK_HotelDetails_HotelSubChain_HotelSubChainId",
                schema: "Hotel",
                table: "HotelDetails",
                column: "HotelSubChainId",
                principalSchema: "Master",
                principalTable: "HotelSubChain",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelDetails_HotelSubChain_HotelSubChainId",
                schema: "Hotel",
                table: "HotelDetails");

            migrationBuilder.DropIndex(
                name: "IX_HotelDetails_HotelSubChainId",
                schema: "Hotel",
                table: "HotelDetails");

            migrationBuilder.DropColumn(
                name: "HotelSubChainId",
                schema: "Hotel",
                table: "HotelDetails");
        }
    }
}
