using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Remove_Mapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactPersonDocument_ContactPerson_ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactPersonDocument_UserDetail_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropIndex(
                name: "IX_ContactPersonDocument_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropIndex(
                name: "IX_ContactPersonDocument_ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropColumn(
                name: "BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropColumn(
                name: "ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactPersonDocument_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument",
                column: "BookingUserDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactPersonDocument_ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument",
                column: "ContactPersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactPersonDocument_ContactPerson_ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument",
                column: "ContactPersonId",
                principalSchema: "Client",
                principalTable: "ContactPerson",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactPersonDocument_UserDetail_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument",
                column: "BookingUserDetailId",
                principalSchema: "Booking",
                principalTable: "UserDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
