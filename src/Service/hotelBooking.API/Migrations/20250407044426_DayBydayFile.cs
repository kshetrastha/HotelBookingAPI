using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class DayBydayFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "FileDetailId",
                schema: "Package",
                table: "DayToDayItinerary",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DayToDayItinerary_FileDetailId",
                schema: "Package",
                table: "DayToDayItinerary",
                column: "FileDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_DayToDayItinerary_FileDetail_FileDetailId",
                schema: "Package",
                table: "DayToDayItinerary",
                column: "FileDetailId",
                principalSchema: "Media",
                principalTable: "FileDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DayToDayItinerary_FileDetail_FileDetailId",
                schema: "Package",
                table: "DayToDayItinerary");

            migrationBuilder.DropIndex(
                name: "IX_DayToDayItinerary_FileDetailId",
                schema: "Package",
                table: "DayToDayItinerary");

            migrationBuilder.DropColumn(
                name: "FileDetailId",
                schema: "Package",
                table: "DayToDayItinerary");
        }
    }
}
