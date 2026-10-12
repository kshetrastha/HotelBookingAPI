using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class InternalHotelsInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InternalHotels",
                schema: "Prologue",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TpHotelId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HotelSupplierSettingsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelBedId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalHotels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternalHotels_HotelSupplierSettings_HotelSupplierSettingsId",
                        column: x => x.HotelSupplierSettingsId,
                        principalSchema: "Setting",
                        principalTable: "HotelSupplierSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InternalHotels_HotelSupplierSettingsId",
                schema: "Prologue",
                table: "InternalHotels",
                column: "HotelSupplierSettingsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InternalHotels",
                schema: "Prologue");
        }
    }
}
