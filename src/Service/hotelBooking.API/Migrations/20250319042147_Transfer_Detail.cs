using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Transfer_Detail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Detail",
                schema: "Transfer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SaleStartDate = table.Column<DateTime>(type: "date", nullable: false),
                    SaleEndDate = table.Column<DateTime>(type: "date", nullable: false),
                    TravelStart = table.Column<DateTime>(type: "date", nullable: false),
                    TravelEnd = table.Column<DateTime>(type: "date", nullable: false),
                    OperationFrom = table.Column<TimeSpan>(type: "time", nullable: false),
                    OperationTo = table.Column<TimeSpan>(type: "time", nullable: false),
                    CutOffDuration = table.Column<int>(type: "int", nullable: false),
                    DurationType = table.Column<int>(type: "int", nullable: false),
                    MinAdt = table.Column<int>(type: "int", nullable: false),
                    MaxAdt = table.Column<int>(type: "int", nullable: false),
                    MinChld = table.Column<int>(type: "int", nullable: false),
                    MaxChld = table.Column<int>(type: "int", nullable: false),
                    OperationDays = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Highlight = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportantNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TermsAndCondition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inclusion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Exclusion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductSubCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CityFromId = table.Column<int>(type: "int", nullable: false),
                    CityToId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Detail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Detail_Category_ProductCategoryId",
                        column: x => x.ProductCategoryId,
                        principalSchema: "Master",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detail_City_CityFromId",
                        column: x => x.CityFromId,
                        principalSchema: "Region",
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detail_City_CityToId",
                        column: x => x.CityToId,
                        principalSchema: "Region",
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detail_SubCategory_ProductSubCategoryId",
                        column: x => x.ProductSubCategoryId,
                        principalSchema: "Master",
                        principalTable: "SubCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransferDetailZone",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsFromZone = table.Column<bool>(type: "bit", nullable: false),
                    TransferDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransferZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferDetailZone", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferDetailZone_Detail_TransferDetailId",
                        column: x => x.TransferDetailId,
                        principalSchema: "Transfer",
                        principalTable: "Detail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferDetailZone_Zone_TransferZoneId",
                        column: x => x.TransferZoneId,
                        principalSchema: "Transfer",
                        principalTable: "Zone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransferVehicleType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransferDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferVehicleType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferVehicleType_Detail_TransferDetailId",
                        column: x => x.TransferDetailId,
                        principalSchema: "Transfer",
                        principalTable: "Detail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferVehicleType_VehicleType_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalSchema: "Master",
                        principalTable: "VehicleType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Detail_CityFromId",
                schema: "Transfer",
                table: "Detail",
                column: "CityFromId");

            migrationBuilder.CreateIndex(
                name: "IX_Detail_CityToId",
                schema: "Transfer",
                table: "Detail",
                column: "CityToId");

            migrationBuilder.CreateIndex(
                name: "IX_Detail_ProductCategoryId",
                schema: "Transfer",
                table: "Detail",
                column: "ProductCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Detail_ProductSubCategoryId",
                schema: "Transfer",
                table: "Detail",
                column: "ProductSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferDetailZone_TransferDetailId",
                table: "TransferDetailZone",
                column: "TransferDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferDetailZone_TransferZoneId",
                table: "TransferDetailZone",
                column: "TransferZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferVehicleType_TransferDetailId",
                table: "TransferVehicleType",
                column: "TransferDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferVehicleType_VehicleTypeId",
                table: "TransferVehicleType",
                column: "VehicleTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransferDetailZone");

            migrationBuilder.DropTable(
                name: "TransferVehicleType");

            migrationBuilder.DropTable(
                name: "Detail",
                schema: "Transfer");
        }
    }
}
