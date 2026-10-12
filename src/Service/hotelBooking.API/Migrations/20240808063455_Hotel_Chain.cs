using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Hotel_Chain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelDetails_HotelDetails_ParentHotelId",
                schema: "Hotel",
                table: "HotelDetails");

            migrationBuilder.RenameColumn(
                name: "ParentHotelId",
                schema: "Hotel",
                table: "HotelDetails",
                newName: "HotelChainId");

            migrationBuilder.RenameIndex(
                name: "IX_HotelDetails_ParentHotelId",
                schema: "Hotel",
                table: "HotelDetails",
                newName: "IX_HotelDetails_HotelChainId");

            migrationBuilder.CreateTable(
                name: "HotelChain",
                schema: "Master",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelChain", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_HotelDetails_HotelChain_HotelChainId",
                schema: "Hotel",
                table: "HotelDetails",
                column: "HotelChainId",
                principalSchema: "Master",
                principalTable: "HotelChain",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelDetails_HotelChain_HotelChainId",
                schema: "Hotel",
                table: "HotelDetails");

            migrationBuilder.DropTable(
                name: "HotelChain",
                schema: "Master");

            migrationBuilder.RenameColumn(
                name: "HotelChainId",
                schema: "Hotel",
                table: "HotelDetails",
                newName: "ParentHotelId");

            migrationBuilder.RenameIndex(
                name: "IX_HotelDetails_HotelChainId",
                schema: "Hotel",
                table: "HotelDetails",
                newName: "IX_HotelDetails_ParentHotelId");

            migrationBuilder.AddForeignKey(
                name: "FK_HotelDetails_HotelDetails_ParentHotelId",
                schema: "Hotel",
                table: "HotelDetails",
                column: "ParentHotelId",
                principalSchema: "Hotel",
                principalTable: "HotelDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
