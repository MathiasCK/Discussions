using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Discussions.DAL.Migrations;

/// <inheritdoc />
public partial class _20261208201409_AddTwoFactor : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "TotpEnabledAt",
            table: "Users",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TotpSecret",
            table: "Users",
            type: "TEXT",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "RecoveryCodes",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                CodeHash = table.Column<string>(type: "TEXT", nullable: false),
                UsedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecoveryCodes", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RecoveryCodes");

        migrationBuilder.DropColumn(
            name: "TotpEnabledAt",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "TotpSecret",
            table: "Users");
    }
}
