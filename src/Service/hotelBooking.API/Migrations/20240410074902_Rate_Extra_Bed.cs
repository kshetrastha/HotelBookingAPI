using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Rate_Extra_Bed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExtraBedConfig",
                schema: "HotelRate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsIncluded = table.Column<bool>(type: "bit", nullable: false),
                    Charge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Markup = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsMarkupPercentage = table.Column<bool>(type: "bit", nullable: false),
                    MealTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraBedConfig", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtraBedConfig_MealType_MealTypeId",
                        column: x => x.MealTypeId,
                        principalSchema: "Master",
                        principalTable: "MealType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtraBedConfig_Rate_RateId",
                        column: x => x.RateId,
                        principalSchema: "HotelRate",
                        principalTable: "Rate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChildExtraBedConfig",
                schema: "HotelRate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Charge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Markup = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsMarkupPercentage = table.Column<bool>(type: "bit", nullable: false),
                    ExtraBedConfigId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChildConfigId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChildExtraBedConfig", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChildExtraBedConfig_ChildConfig_ChildConfigId",
                        column: x => x.ChildConfigId,
                        principalSchema: "Hotel",
                        principalTable: "ChildConfig",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChildExtraBedConfig_ExtraBedConfig_ExtraBedConfigId",
                        column: x => x.ExtraBedConfigId,
                        principalSchema: "HotelRate",
                        principalTable: "ExtraBedConfig",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChildExtraBedConfig_ChildConfigId",
                schema: "HotelRate",
                table: "ChildExtraBedConfig",
                column: "ChildConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_ChildExtraBedConfig_ExtraBedConfigId",
                schema: "HotelRate",
                table: "ChildExtraBedConfig",
                column: "ExtraBedConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraBedConfig_MealTypeId",
                schema: "HotelRate",
                table: "ExtraBedConfig",
                column: "MealTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraBedConfig_RateId",
                schema: "HotelRate",
                table: "ExtraBedConfig",
                column: "RateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChildExtraBedConfig",
                schema: "HotelRate");

            migrationBuilder.DropTable(
                name: "ExtraBedConfig",
                schema: "HotelRate");
        }
    }
}
