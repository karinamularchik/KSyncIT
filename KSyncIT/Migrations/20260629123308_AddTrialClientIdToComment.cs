using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class AddTrialClientIdToComment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResidentComments_Residents_ResidentId",
                table: "ResidentComments");

            migrationBuilder.AlterColumn<int>(
                name: "ResidentId",
                table: "ResidentComments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "TrialClientId",
                table: "ResidentComments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResidentComments_TrialClientId",
                table: "ResidentComments",
                column: "TrialClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_ResidentComments_Residents_ResidentId",
                table: "ResidentComments",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ResidentComments_TrialClients_TrialClientId",
                table: "ResidentComments",
                column: "TrialClientId",
                principalTable: "TrialClients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResidentComments_Residents_ResidentId",
                table: "ResidentComments");

            migrationBuilder.DropForeignKey(
                name: "FK_ResidentComments_TrialClients_TrialClientId",
                table: "ResidentComments");

            migrationBuilder.DropIndex(
                name: "IX_ResidentComments_TrialClientId",
                table: "ResidentComments");

            migrationBuilder.DropColumn(
                name: "TrialClientId",
                table: "ResidentComments");

            migrationBuilder.AlterColumn<int>(
                name: "ResidentId",
                table: "ResidentComments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ResidentComments_Residents_ResidentId",
                table: "ResidentComments",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
