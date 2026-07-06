using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAttendanceForTrialLessons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Residents_ResidentId",
                table: "Attendances");

            migrationBuilder.AlterColumn<int>(
                name: "ResidentId",
                table: "Attendances",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "TrialClientId",
                table: "Attendances",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_TrialClientId",
                table: "Attendances",
                column: "TrialClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Residents_ResidentId",
                table: "Attendances",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_TrialClients_TrialClientId",
                table: "Attendances",
                column: "TrialClientId",
                principalTable: "TrialClients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Residents_ResidentId",
                table: "Attendances");

            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_TrialClients_TrialClientId",
                table: "Attendances");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_TrialClientId",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "TrialClientId",
                table: "Attendances");

            migrationBuilder.AlterColumn<int>(
                name: "ResidentId",
                table: "Attendances",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Residents_ResidentId",
                table: "Attendances",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
