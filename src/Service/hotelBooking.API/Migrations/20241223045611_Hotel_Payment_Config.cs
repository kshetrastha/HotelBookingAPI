using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Hotel_Payment_Config : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HotelPaymentConfig",
                schema: "Setting",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountType = table.Column<int>(type: "int", nullable: false),
                    EBankCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelPaymentConfig", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HotelPaymentConfig_EBankCode_EBankCodeId",
                        column: x => x.EBankCodeId,
                        principalSchema: "Master",
                        principalTable: "EBankCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HotelPaymentConfig_HotelDetails_HotelDetailsId",
                        column: x => x.HotelDetailsId,
                        principalSchema: "Hotel",
                        principalTable: "HotelDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HotelPaymentConfig_EBankCodeId",
                schema: "Setting",
                table: "HotelPaymentConfig",
                column: "EBankCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_HotelPaymentConfig_HotelDetailsId",
                schema: "Setting",
                table: "HotelPaymentConfig",
                column: "HotelDetailsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HotelPaymentConfig",
                schema: "Setting");
        }
    }
}
