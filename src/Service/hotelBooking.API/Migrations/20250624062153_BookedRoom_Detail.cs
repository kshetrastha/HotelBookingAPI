using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class BookedRoom_Detail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserDetail_SelectedRoom_BookedRoomsId",
                schema: "Booking",
                table: "UserDetail");

            migrationBuilder.RenameColumn(
                name: "BookedRoomsId",
                schema: "Booking",
                table: "UserDetail",
                newName: "BookedRoomDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_UserDetail_BookedRoomsId",
                schema: "Booking",
                table: "UserDetail",
                newName: "IX_UserDetail_BookedRoomDetailId");

            migrationBuilder.CreateTable(
                name: "HotelRoomNumber",
                schema: "Hotel",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HotelRoomTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelRoomNumber", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HotelRoomNumber_HotelRoomType_HotelRoomTypeId",
                        column: x => x.HotelRoomTypeId,
                        principalSchema: "Hotel",
                        principalTable: "HotelRoomType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SelectedRoomDetail",
                schema: "Booking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BookedRoomsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelRoomNumberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelectedRoomDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SelectedRoomDetail_HotelRoomNumber_HotelRoomNumberId",
                        column: x => x.HotelRoomNumberId,
                        principalSchema: "Hotel",
                        principalTable: "HotelRoomNumber",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelectedRoomDetail_SelectedRoom_BookedRoomsId",
                        column: x => x.BookedRoomsId,
                        principalSchema: "Booking",
                        principalTable: "SelectedRoom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HotelRoomNumber_HotelRoomTypeId",
                schema: "Hotel",
                table: "HotelRoomNumber",
                column: "HotelRoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SelectedRoomDetail_BookedRoomsId",
                schema: "Booking",
                table: "SelectedRoomDetail",
                column: "BookedRoomsId");

            migrationBuilder.CreateIndex(
                name: "IX_SelectedRoomDetail_HotelRoomNumberId",
                schema: "Booking",
                table: "SelectedRoomDetail",
                column: "HotelRoomNumberId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserDetail_SelectedRoomDetail_BookedRoomDetailId",
                schema: "Booking",
                table: "UserDetail",
                column: "BookedRoomDetailId",
                principalSchema: "Booking",
                principalTable: "SelectedRoomDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserDetail_SelectedRoomDetail_BookedRoomDetailId",
                schema: "Booking",
                table: "UserDetail");

            migrationBuilder.DropTable(
                name: "SelectedRoomDetail",
                schema: "Booking");

            migrationBuilder.DropTable(
                name: "HotelRoomNumber",
                schema: "Hotel");

            migrationBuilder.RenameColumn(
                name: "BookedRoomDetailId",
                schema: "Booking",
                table: "UserDetail",
                newName: "BookedRoomsId");

            migrationBuilder.RenameIndex(
                name: "IX_UserDetail_BookedRoomDetailId",
                schema: "Booking",
                table: "UserDetail",
                newName: "IX_UserDetail_BookedRoomsId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserDetail_SelectedRoom_BookedRoomsId",
                schema: "Booking",
                table: "UserDetail",
                column: "BookedRoomsId",
                principalSchema: "Booking",
                principalTable: "SelectedRoom",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
