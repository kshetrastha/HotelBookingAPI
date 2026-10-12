using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Market_Restriction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarketRestriction",
                schema: "HotelRate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Surcharge = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsSurchargePercentage = table.Column<bool>(type: "bit", nullable: false),
                    GroupNameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RatePlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketRestriction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketRestriction_GroupName_GroupNameId",
                        column: x => x.GroupNameId,
                        principalSchema: "Hotel",
                        principalTable: "GroupName",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MarketRestriction_RatePlan_RatePlanId",
                        column: x => x.RatePlanId,
                        principalSchema: "HotelRate",
                        principalTable: "RatePlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketRestriction_GroupNameId",
                schema: "HotelRate",
                table: "MarketRestriction",
                column: "GroupNameId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketRestriction_RatePlanId",
                schema: "HotelRate",
                table: "MarketRestriction",
                column: "RatePlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarketRestriction",
                schema: "HotelRate");
        }
    }
}
