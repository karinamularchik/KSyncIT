using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTrialClientIdFromLesson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_TrialClients_TrialClientId",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_TrialClientId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "TrialClientId",
                table: "Lessons");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TrialClientId",
                table: "Lessons",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_TrialClientId",
                table: "Lessons",
                column: "TrialClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_TrialClients_TrialClientId",
                table: "Lessons",
                column: "TrialClientId",
                principalTable: "TrialClients",
                principalColumn: "Id");
        }
    }
}
