using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class State_Cities_Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_City_Country_CountryId",
                schema: "Region",
                table: "City");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                schema: "Region",
                table: "City",
                newName: "StateId");

            migrationBuilder.RenameIndex(
                name: "IX_City_CountryId",
                schema: "Region",
                table: "City",
                newName: "IX_City_StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_City_State_StateId",
                schema: "Region",
                table: "City",
                column: "StateId",
                principalSchema: "Region",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_City_State_StateId",
                schema: "Region",
                table: "City");

            migrationBuilder.RenameColumn(
                name: "StateId",
                schema: "Region",
                table: "City",
                newName: "CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_City_StateId",
                schema: "Region",
                table: "City",
                newName: "IX_City_CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_City_Country_CountryId",
                schema: "Region",
                table: "City",
                column: "CountryId",
                principalSchema: "Region",
                principalTable: "Country",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
