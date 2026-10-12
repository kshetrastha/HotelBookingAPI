using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Package_Price : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MasterPriceField",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterPriceField", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaticPrice",
                schema: "Package",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Markup = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsMarkupPercentage = table.Column<bool>(type: "bit", nullable: false),
                    Selling = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StaticDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MasterPriceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaticPrice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaticPrice_MasterPriceField_MasterPriceId",
                        column: x => x.MasterPriceId,
                        principalSchema: "Package",
                        principalTable: "MasterPriceField",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StaticPrice_StaticDetail_StaticDetailId",
                        column: x => x.StaticDetailId,
                        principalSchema: "Package",
                        principalTable: "StaticDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StaticPrice_MasterPriceId",
                schema: "Package",
                table: "StaticPrice",
                column: "MasterPriceId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticPrice_StaticDetailId",
                schema: "Package",
                table: "StaticPrice",
                column: "StaticDetailId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StaticPrice",
                schema: "Package");

            migrationBuilder.DropTable(
                name: "MasterPriceField",
                schema: "Package");
        }
    }
}
