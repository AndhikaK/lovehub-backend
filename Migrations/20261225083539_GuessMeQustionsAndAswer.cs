using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lovehub_backend.Migrations;

/// <inheritdoc />
public partial class _20261225083539_GuessMeQustionsAndAswer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GuessMeQuestionsEntity",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Question = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GuessMeQuestionsEntity", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GuessMeAnswersEntity",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                Answer = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GuessMeAnswersEntity", x => x.Id);
                table.ForeignKey(
                    name: "FK_GuessMeAnswersEntity_GuessMeQuestionsEntity_QuestionId",
                    column: x => x.QuestionId,
                    principalTable: "GuessMeQuestionsEntity",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_GuessMeAnswersEntity_QuestionId",
            table: "GuessMeAnswersEntity",
            column: "QuestionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "GuessMeAnswersEntity");

        migrationBuilder.DropTable(
            name: "GuessMeQuestionsEntity");
    }
}
