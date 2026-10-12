using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Meal_Type : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MealPlan",
                schema: "HotelRate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsIncluded = table.Column<bool>(type: "bit", nullable: false),
                    Pax = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_MealPlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MealPlan_MealType_MealTypeId",
                        column: x => x.MealTypeId,
                        principalSchema: "Master",
                        principalTable: "MealType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MealPlan_Rate_RateId",
                        column: x => x.RateId,
                        principalSchema: "HotelRate",
                        principalTable: "Rate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChildMealPlan",
                schema: "HotelRate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Charge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Markup = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsMarkupPercentage = table.Column<bool>(type: "bit", nullable: false),
                    MealPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_ChildMealPlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChildMealPlan_ChildConfig_ChildConfigId",
                        column: x => x.ChildConfigId,
                        principalSchema: "Hotel",
                        principalTable: "ChildConfig",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChildMealPlan_MealPlan_MealPlanId",
                        column: x => x.MealPlanId,
                        principalSchema: "HotelRate",
                        principalTable: "MealPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChildMealPlan_ChildConfigId",
                schema: "HotelRate",
                table: "ChildMealPlan",
                column: "ChildConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_ChildMealPlan_MealPlanId",
                schema: "HotelRate",
                table: "ChildMealPlan",
                column: "MealPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlan_MealTypeId",
                schema: "HotelRate",
                table: "MealPlan",
                column: "MealTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlan_RateId",
                schema: "HotelRate",
                table: "MealPlan",
                column: "RateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChildMealPlan",
                schema: "HotelRate");

            migrationBuilder.DropTable(
                name: "MealPlan",
                schema: "HotelRate");
        }
    }
}
