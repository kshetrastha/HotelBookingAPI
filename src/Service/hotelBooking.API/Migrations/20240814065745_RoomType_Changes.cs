using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class RoomType_Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsProvided",
                schema: "Hotel",
                table: "HotelRoomType");

            migrationBuilder.DropColumn(
                name: "IsShared",
                schema: "Hotel",
                table: "HotelBeddingType");

            migrationBuilder.DropColumn(
                name: "Occupancy",
                schema: "Hotel",
                table: "HotelBeddingType");

            migrationBuilder.AlterColumn<Guid>(
                name: "RoomTypeId",
                schema: "Hotel",
                table: "HotelRoomType",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "Hotel",
                table: "HotelRoomType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Hotel",
                table: "HotelRoomType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                schema: "Hotel",
                table: "HotelRoomType");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Hotel",
                table: "HotelRoomType");

            migrationBuilder.AlterColumn<Guid>(
                name: "RoomTypeId",
                schema: "Hotel",
                table: "HotelRoomType",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsProvided",
                schema: "Hotel",
                table: "HotelRoomType",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsShared",
                schema: "Hotel",
                table: "HotelBeddingType",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Occupancy",
                schema: "Hotel",
                table: "HotelBeddingType",
                type: "int",
                nullable: true);
        }
    }
}
