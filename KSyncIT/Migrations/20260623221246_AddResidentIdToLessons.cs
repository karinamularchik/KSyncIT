using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class AddResidentIdToLessons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_StudyGroups_StudyGroupId",
                table: "Lessons");

            migrationBuilder.AlterColumn<int>(
                name: "StudyGroupId",
                table: "Lessons",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ResidentId",
                table: "Lessons",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_ResidentId",
                table: "Lessons",
                column: "ResidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Residents_ResidentId",
                table: "Lessons",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_StudyGroups_StudyGroupId",
                table: "Lessons",
                column: "StudyGroupId",
                principalTable: "StudyGroups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Residents_ResidentId",
                table: "Lessons");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_StudyGroups_StudyGroupId",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_ResidentId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "ResidentId",
                table: "Lessons");

            migrationBuilder.AlterColumn<int>(
                name: "StudyGroupId",
                table: "Lessons",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_StudyGroups_StudyGroupId",
                table: "Lessons",
                column: "StudyGroupId",
                principalTable: "StudyGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
