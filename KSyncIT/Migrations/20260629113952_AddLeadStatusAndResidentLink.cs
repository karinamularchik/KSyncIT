using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class AddLeadStatusAndResidentLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResidentId",
                table: "TrialClients",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "TrialClients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TrialClients_ResidentId",
                table: "TrialClients",
                column: "ResidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrialClients_Residents_ResidentId",
                table: "TrialClients",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrialClients_Residents_ResidentId",
                table: "TrialClients");

            migrationBuilder.DropIndex(
                name: "IX_TrialClients_ResidentId",
                table: "TrialClients");

            migrationBuilder.DropColumn(
                name: "ResidentId",
                table: "TrialClients");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TrialClients");
        }
    }
}
