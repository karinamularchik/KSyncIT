using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class AddDetailedResidentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IBAN",
                table: "Residents");

            migrationBuilder.RenameColumn(
                name: "TrialDate",
                table: "Residents",
                newName: "BirthDate");

            migrationBuilder.RenameColumn(
                name: "IdentificationNumber",
                table: "Residents",
                newName: "PersonType");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonType",
                table: "Residents",
                newName: "IdentificationNumber");

            migrationBuilder.RenameColumn(
                name: "BirthDate",
                table: "Residents",
                newName: "TrialDate");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "IBAN",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
