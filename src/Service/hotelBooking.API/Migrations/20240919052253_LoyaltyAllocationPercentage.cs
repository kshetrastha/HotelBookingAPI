using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class LoyaltyAllocationPercentage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "LoyaltyPoint",
                schema: "Users",
                table: "UserDetail",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "LoyaltyAllocation",
                schema: "Users",
                table: "Transaction",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TransactionFrom",
                schema: "Booking",
                table: "Detail",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoyaltyAllocation",
                schema: "Users",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "TransactionFrom",
                schema: "Booking",
                table: "Detail");

            migrationBuilder.AlterColumn<int>(
                name: "LoyaltyPoint",
                schema: "Users",
                table: "UserDetail",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
