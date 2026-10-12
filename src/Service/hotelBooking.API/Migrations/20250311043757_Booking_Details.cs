using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Booking_Details : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nationality",
                schema: "Booking",
                table: "Detail");

            migrationBuilder.CreateTable(
                name: "ContactPersonDocument",
                schema: "Client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    IdNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FrontDocumentFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BackDocumentFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ContactPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPersonDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactPersonDocument_ContactPerson_ContactPersonId",
                        column: x => x.ContactPersonId,
                        principalSchema: "Client",
                        principalTable: "ContactPerson",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetailList",
                schema: "Booking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    PaymentRequest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentResponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionFrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailList", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetailList_Detail_BookingDetailId",
                        column: x => x.BookingDetailId,
                        principalSchema: "Booking",
                        principalTable: "Detail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContactPersonDocument_ContactPersonId",
                schema: "Client",
                table: "ContactPersonDocument",
                column: "ContactPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_DetailList_BookingDetailId",
                schema: "Booking",
                table: "DetailList",
                column: "BookingDetailId");

            migrationBuilder.Sql(@"INSERT INTO Booking.DetailList (Id,Amount, PaymentStatus, PaymentRequest, TransactionId, PaymentResponse,TransactionFrom,[Message],BookingDetailId,IsActive,IsDeleted,CreatedBy,CreatedDate) 
                SELECT NEWID(),t2.PaidAmount, t2.PaymentStatus, t2.PaymentRequest, t2.TransactionId, t2.PaymentResponse,t2.TransactionFrom,t2.[Message],t2.Id,t2.IsActive,t2.IsDeleted,t2.CreatedBy,t2.CreatedDate
                FROM Booking.Detail t2
                WHERE NOT EXISTS (
                    SELECT 1 FROM Booking.DetailList t1
                    WHERE t1.BookingDetailId = t2.Id)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactPersonDocument",
                schema: "Client");

            migrationBuilder.DropTable(
                name: "DetailList",
                schema: "Booking");

            migrationBuilder.AddColumn<int>(
                name: "Nationality",
                schema: "Booking",
                table: "Detail",
                type: "int",
                nullable: true);
        }
    }
}
