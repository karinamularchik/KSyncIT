using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class AddNewResidentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResidentId",
                table: "Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Residents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Discount",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentName",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ResidentId",
                table: "Transactions",
                column: "ResidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Residents_ResidentId",
                table: "Transactions",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Residents_ResidentId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_ResidentId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ResidentId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "Age",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "Discount",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "ParentName",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Residents");
        }
    }
}
