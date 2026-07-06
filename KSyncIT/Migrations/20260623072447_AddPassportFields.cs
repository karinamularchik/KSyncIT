using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KSyncIT.Migrations
{
    /// <inheritdoc />
    public partial class AddPassportFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PassportIssuedBy",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PassportIssuedDate",
                table: "Residents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PassportSeries",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationAddress",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PassportIssuedBy",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "PassportIssuedDate",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "PassportSeries",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "RegistrationAddress",
                table: "Residents");
        }
    }
}
