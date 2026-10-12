using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Front_Desk_Reservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Adult",
                schema: "Booking",
                table: "SelectedRoom",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "CNB",
                schema: "Booking",
                table: "SelectedRoom",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CWB",
                schema: "Booking",
                table: "SelectedRoom",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Child",
                schema: "Booking",
                table: "SelectedRoom",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Infant",
                schema: "Booking",
                table: "SelectedRoom",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TargetId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "TargetType",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MealPlan",
                schema: "Booking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MealTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSelected = table.Column<bool>(type: "bit", nullable: false),
                    BookedRoomsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                        name: "FK_MealPlan_SelectedRoom_BookedRoomsId",
                        column: x => x.BookedRoomsId,
                        principalSchema: "Booking",
                        principalTable: "SelectedRoom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserDetail",
                schema: "Booking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BookedRoomsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDetail_SelectedRoom_BookedRoomsId",
                        column: x => x.BookedRoomsId,
                        principalSchema: "Booking",
                        principalTable: "SelectedRoom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContactPersonDocument_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument",
                column: "BookingUserDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlan_BookedRoomsId",
                schema: "Booking",
                table: "MealPlan",
                column: "BookedRoomsId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlan_MealTypeId",
                schema: "Booking",
                table: "MealPlan",
                column: "MealTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDetail_BookedRoomsId",
                schema: "Booking",
                table: "UserDetail",
                column: "BookedRoomsId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactPersonDocument_UserDetail_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument",
                column: "BookingUserDetailId",
                principalSchema: "Booking",
                principalTable: "UserDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactPersonDocument_UserDetail_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropTable(
                name: "MealPlan",
                schema: "Booking");

            migrationBuilder.DropTable(
                name: "UserDetail",
                schema: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_ContactPersonDocument_BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropColumn(
                name: "Adult",
                schema: "Booking",
                table: "SelectedRoom");

            migrationBuilder.DropColumn(
                name: "CNB",
                schema: "Booking",
                table: "SelectedRoom");

            migrationBuilder.DropColumn(
                name: "CWB",
                schema: "Booking",
                table: "SelectedRoom");

            migrationBuilder.DropColumn(
                name: "Child",
                schema: "Booking",
                table: "SelectedRoom");

            migrationBuilder.DropColumn(
                name: "Infant",
                schema: "Booking",
                table: "SelectedRoom");

            migrationBuilder.DropColumn(
                name: "BookingUserDetailId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropColumn(
                name: "TargetId",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.DropColumn(
                name: "TargetType",
                schema: "Client",
                table: "ContactPersonDocument");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
