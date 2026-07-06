using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class AddTrialClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TrialClientId",
                table: "Lessons",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TrialClients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChildFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LessonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrialClients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrialClients_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_TrialClientId",
                table: "Lessons",
                column: "TrialClientId");

            migrationBuilder.CreateIndex(
                name: "IX_TrialClients_LessonId",
                table: "TrialClients",
                column: "LessonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_TrialClients_TrialClientId",
                table: "Lessons",
                column: "TrialClientId",
                principalTable: "TrialClients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_TrialClients_TrialClientId",
                table: "Lessons");

            migrationBuilder.DropTable(
                name: "TrialClients");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_TrialClientId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "TrialClientId",
                table: "Lessons");
        }
    }
}
