using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Schemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransferDetailZone_Detail_TransferDetailId",
                table: "TransferDetailZone");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferDetailZone_Zone_TransferZoneId",
                table: "TransferDetailZone");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferVehicleType_Detail_TransferDetailId",
                table: "TransferVehicleType");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferVehicleType_VehicleType_VehicleTypeId",
                table: "TransferVehicleType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransferVehicleType",
                table: "TransferVehicleType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransferDetailZone",
                table: "TransferDetailZone");

            migrationBuilder.RenameTable(
                name: "TransferVehicleType",
                newName: "VehicleType ",
                newSchema: "Transfer");

            migrationBuilder.RenameTable(
                name: "TransferDetailZone",
                newName: "DetailZone ",
                newSchema: "Transfer");

            migrationBuilder.RenameIndex(
                name: "IX_TransferVehicleType_VehicleTypeId",
                schema: "Transfer",
                table: "VehicleType ",
                newName: "IX_VehicleType _VehicleTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_TransferVehicleType_TransferDetailId",
                schema: "Transfer",
                table: "VehicleType ",
                newName: "IX_VehicleType _TransferDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_TransferDetailZone_TransferZoneId",
                schema: "Transfer",
                table: "DetailZone ",
                newName: "IX_DetailZone _TransferZoneId");

            migrationBuilder.RenameIndex(
                name: "IX_TransferDetailZone_TransferDetailId",
                schema: "Transfer",
                table: "DetailZone ",
                newName: "IX_DetailZone _TransferDetailId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VehicleType ",
                schema: "Transfer",
                table: "VehicleType ",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DetailZone ",
                schema: "Transfer",
                table: "DetailZone ",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DetailZone _Detail_TransferDetailId",
                schema: "Transfer",
                table: "DetailZone ",
                column: "TransferDetailId",
                principalSchema: "Transfer",
                principalTable: "Detail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetailZone _Zone_TransferZoneId",
                schema: "Transfer",
                table: "DetailZone ",
                column: "TransferZoneId",
                principalSchema: "Transfer",
                principalTable: "Zone",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleType _Detail_TransferDetailId",
                schema: "Transfer",
                table: "VehicleType ",
                column: "TransferDetailId",
                principalSchema: "Transfer",
                principalTable: "Detail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleType _VehicleType_VehicleTypeId",
                schema: "Transfer",
                table: "VehicleType ",
                column: "VehicleTypeId",
                principalSchema: "Master",
                principalTable: "VehicleType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetailZone _Detail_TransferDetailId",
                schema: "Transfer",
                table: "DetailZone ");

            migrationBuilder.DropForeignKey(
                name: "FK_DetailZone _Zone_TransferZoneId",
                schema: "Transfer",
                table: "DetailZone ");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleType _Detail_TransferDetailId",
                schema: "Transfer",
                table: "VehicleType ");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleType _VehicleType_VehicleTypeId",
                schema: "Transfer",
                table: "VehicleType ");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VehicleType ",
                schema: "Transfer",
                table: "VehicleType ");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DetailZone ",
                schema: "Transfer",
                table: "DetailZone ");

            migrationBuilder.RenameTable(
                name: "VehicleType ",
                schema: "Transfer",
                newName: "TransferVehicleType");

            migrationBuilder.RenameTable(
                name: "DetailZone ",
                schema: "Transfer",
                newName: "TransferDetailZone");

            migrationBuilder.RenameIndex(
                name: "IX_VehicleType _VehicleTypeId",
                table: "TransferVehicleType",
                newName: "IX_TransferVehicleType_VehicleTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_VehicleType _TransferDetailId",
                table: "TransferVehicleType",
                newName: "IX_TransferVehicleType_TransferDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_DetailZone _TransferZoneId",
                table: "TransferDetailZone",
                newName: "IX_TransferDetailZone_TransferZoneId");

            migrationBuilder.RenameIndex(
                name: "IX_DetailZone _TransferDetailId",
                table: "TransferDetailZone",
                newName: "IX_TransferDetailZone_TransferDetailId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransferVehicleType",
                table: "TransferVehicleType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransferDetailZone",
                table: "TransferDetailZone",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TransferDetailZone_Detail_TransferDetailId",
                table: "TransferDetailZone",
                column: "TransferDetailId",
                principalSchema: "Transfer",
                principalTable: "Detail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferDetailZone_Zone_TransferZoneId",
                table: "TransferDetailZone",
                column: "TransferZoneId",
                principalSchema: "Transfer",
                principalTable: "Zone",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferVehicleType_Detail_TransferDetailId",
                table: "TransferVehicleType",
                column: "TransferDetailId",
                principalSchema: "Transfer",
                principalTable: "Detail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferVehicleType_VehicleType_VehicleTypeId",
                table: "TransferVehicleType",
                column: "VehicleTypeId",
                principalSchema: "Master",
                principalTable: "VehicleType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
