using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Restriction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SharedAllotment",
                schema: "HotelRate",
                table: "Allotment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Restriction",
                schema: "HotelRate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    SelectedDays = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DaysBeforeArrival = table.Column<int>(type: "int", nullable: false),
                    DaysWithinArrival = table.Column<int>(type: "int", nullable: false),
                    MinNight = table.Column<int>(type: "int", nullable: false),
                    MinRoom = table.Column<int>(type: "int", nullable: false),
                    MaxRoom = table.Column<int>(type: "int", nullable: false),
                    MinAdult = table.Column<int>(type: "int", nullable: false),
                    MinChild = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restriction", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Restriction",
                schema: "HotelRate");

            migrationBuilder.DropColumn(
                name: "SharedAllotment",
                schema: "HotelRate",
                table: "Allotment");
        }
    }
}
