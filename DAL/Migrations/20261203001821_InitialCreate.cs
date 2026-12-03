using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Discussions.DAL.Migrations;

/// <inheritdoc />
public partial class _20261203001821_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: false),
                Password = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Discussions",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Topic = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Body = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                AuthorId = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: true),
                Updated = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Discussions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Discussions_Users_AuthorId",
                    column: x => x.AuthorId,
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Comments",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                DiscussionId = table.Column<string>(type: "TEXT", nullable: true),
                Text = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                AuthorId = table.Column<string>(type: "TEXT", nullable: true),
                Created = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Comments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Comments_Discussions_DiscussionId",
                    column: x => x.DiscussionId,
                    principalTable: "Discussions",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Comments_Users_AuthorId",
                    column: x => x.AuthorId,
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Comments_AuthorId",
            table: "Comments",
            column: "AuthorId");

        migrationBuilder.CreateIndex(
            name: "IX_Comments_DiscussionId",
            table: "Comments",
            column: "DiscussionId");

        migrationBuilder.CreateIndex(
            name: "IX_Discussions_AuthorId",
            table: "Discussions",
            column: "AuthorId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Comments");

        migrationBuilder.DropTable(
            name: "Discussions");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
