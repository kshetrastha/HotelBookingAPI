using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Transfer_Price : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Price",
                schema: "Transfer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SaleStartDate = table.Column<DateTime>(type: "date", nullable: false),
                    SaleEndDate = table.Column<DateTime>(type: "date", nullable: false),
                    TravelStart = table.Column<DateTime>(type: "date", nullable: false),
                    TravelEnd = table.Column<DateTime>(type: "date", nullable: false),
                    TransferDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Price", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Price_Detail_TransferDetailId",
                        column: x => x.TransferDetailId,
                        principalSchema: "Transfer",
                        principalTable: "Detail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PricePerService",
                schema: "Transfer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsForPackageAndQuotation = table.Column<bool>(type: "bit", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SellingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransferVehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransferDetailPriceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricePerService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricePerService_Price_TransferDetailPriceId",
                        column: x => x.TransferDetailPriceId,
                        principalSchema: "Transfer",
                        principalTable: "Price",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PricePerService_VehicleType _TransferVehicleTypeId",
                        column: x => x.TransferVehicleTypeId,
                        principalSchema: "Transfer",
                        principalTable: "VehicleType ",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PriceRange",
                schema: "Transfer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsForPackageAndQuotation = table.Column<bool>(type: "bit", nullable: false),
                    MinRange = table.Column<int>(type: "int", nullable: false),
                    MaxRange = table.Column<int>(type: "int", nullable: false),
                    CostPerAdult = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CostPerChild1 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CostPerChild2 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SellingPerAdult = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SellingPerChild1 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SellingPerChild2 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransferVehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransferDetailPriceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceRange", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceRange_Price_TransferDetailPriceId",
                        column: x => x.TransferDetailPriceId,
                        principalSchema: "Transfer",
                        principalTable: "Price",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceRange_VehicleType _TransferVehicleTypeId",
                        column: x => x.TransferVehicleTypeId,
                        principalSchema: "Transfer",
                        principalTable: "VehicleType ",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SICPrice",
                schema: "Transfer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsForPackageAndQuotation = table.Column<bool>(type: "bit", nullable: false),
                    CostPerAdult = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CostPerChild = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SellingPerAdult = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SellingPerChild = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Breakeven = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransferVehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransferDetailPriceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SICPrice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SICPrice_Price_TransferDetailPriceId",
                        column: x => x.TransferDetailPriceId,
                        principalSchema: "Transfer",
                        principalTable: "Price",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SICPrice_VehicleType _TransferVehicleTypeId",
                        column: x => x.TransferVehicleTypeId,
                        principalSchema: "Transfer",
                        principalTable: "VehicleType ",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Price_TransferDetailId",
                schema: "Transfer",
                table: "Price",
                column: "TransferDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_PricePerService_TransferDetailPriceId",
                schema: "Transfer",
                table: "PricePerService",
                column: "TransferDetailPriceId");

            migrationBuilder.CreateIndex(
                name: "IX_PricePerService_TransferVehicleTypeId",
                schema: "Transfer",
                table: "PricePerService",
                column: "TransferVehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRange_TransferDetailPriceId",
                schema: "Transfer",
                table: "PriceRange",
                column: "TransferDetailPriceId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRange_TransferVehicleTypeId",
                schema: "Transfer",
                table: "PriceRange",
                column: "TransferVehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SICPrice_TransferDetailPriceId",
                schema: "Transfer",
                table: "SICPrice",
                column: "TransferDetailPriceId");

            migrationBuilder.CreateIndex(
                name: "IX_SICPrice_TransferVehicleTypeId",
                schema: "Transfer",
                table: "SICPrice",
                column: "TransferVehicleTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PricePerService",
                schema: "Transfer");

            migrationBuilder.DropTable(
                name: "PriceRange",
                schema: "Transfer");

            migrationBuilder.DropTable(
                name: "SICPrice",
                schema: "Transfer");

            migrationBuilder.DropTable(
                name: "Price",
                schema: "Transfer");
        }
    }
}
