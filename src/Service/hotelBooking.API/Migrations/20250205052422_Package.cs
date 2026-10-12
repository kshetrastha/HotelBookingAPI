using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Package : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Package");

            migrationBuilder.CreateTable(
                name: "StaticDetail",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SaleStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SaleEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TravelStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TravelEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Days = table.Column<int>(type: "int", nullable: false),
                    Night = table.Column<int>(type: "int", nullable: false),
                    MinAdt = table.Column<int>(type: "int", nullable: false),
                    MaxAdt = table.Column<int>(type: "int", nullable: false),
                    MinChld = table.Column<int>(type: "int", nullable: false),
                    MaxChld = table.Column<int>(type: "int", nullable: false),
                    OperationDays = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Highlight = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImportantNote = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TermsAndCondition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Inclusion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exclustion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaticDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaticDetail_Country_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "Region",
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cancellation",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplyDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaysAfterBooking = table.Column<int>(type: "int", nullable: false),
                    DaysBeforeBooking = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AmountType = table.Column<int>(type: "int", nullable: false),
                    StaticDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cancellation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cancellation_StaticDetail_StaticDetailId",
                        column: x => x.StaticDetailId,
                        principalSchema: "Package",
                        principalTable: "StaticDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DayToDayItinerary",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Days = table.Column<int>(type: "int", nullable: false),
                    Info = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasLunch = table.Column<bool>(type: "bit", nullable: false),
                    HasBreakfast = table.Column<bool>(type: "bit", nullable: false),
                    HasDinner = table.Column<bool>(type: "bit", nullable: false),
                    StaticDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DayToDayItinerary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DayToDayItinerary_StaticDetail_StaticDetailId",
                        column: x => x.StaticDetailId,
                        principalSchema: "Package",
                        principalTable: "StaticDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Destination",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    StaticDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Destination", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Destination_City_CityId",
                        column: x => x.CityId,
                        principalSchema: "Region",
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Destination_StaticDetail_StaticDetailId",
                        column: x => x.StaticDetailId,
                        principalSchema: "Package",
                        principalTable: "StaticDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Itinerary",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StaticDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Itinerary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Itinerary_FileDetail_FileDetailId",
                        column: x => x.FileDetailId,
                        principalSchema: "Media",
                        principalTable: "FileDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Itinerary_StaticDetail_StaticDetailId",
                        column: x => x.StaticDetailId,
                        principalSchema: "Package",
                        principalTable: "StaticDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cancellation_StaticDetailId",
                schema: "Package",
                table: "Cancellation",
                column: "StaticDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_DayToDayItinerary_StaticDetailId",
                schema: "Package",
                table: "DayToDayItinerary",
                column: "StaticDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Destination_CityId",
                schema: "Package",
                table: "Destination",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Destination_StaticDetailId",
                schema: "Package",
                table: "Destination",
                column: "StaticDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Itinerary_FileDetailId",
                schema: "Package",
                table: "Itinerary",
                column: "FileDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Itinerary_StaticDetailId",
                schema: "Package",
                table: "Itinerary",
                column: "StaticDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticDetail_CountryId",
                schema: "Package",
                table: "StaticDetail",
                column: "CountryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cancellation",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "DayToDayItinerary",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "Destination",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "Itinerary",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "StaticDetail",
                schema: "Package");
        }
    }
}
