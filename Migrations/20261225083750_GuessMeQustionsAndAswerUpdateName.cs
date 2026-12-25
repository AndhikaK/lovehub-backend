using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lovehub_backend.Migrations;

/// <inheritdoc />
public partial class _20261225083750_GuessMeQustionsAndAswerUpdateName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_GuessMeAnswersEntity_GuessMeQuestionsEntity_QuestionId",
            table: "GuessMeAnswersEntity");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GuessMeQuestionsEntity",
            table: "GuessMeQuestionsEntity");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GuessMeAnswersEntity",
            table: "GuessMeAnswersEntity");

        migrationBuilder.RenameTable(
            name: "GuessMeQuestionsEntity",
            newName: "GuessMeQuestions");

        migrationBuilder.RenameTable(
            name: "GuessMeAnswersEntity",
            newName: "GuessMeAnswers");

        migrationBuilder.RenameIndex(
            name: "IX_GuessMeAnswersEntity_QuestionId",
            table: "GuessMeAnswers",
            newName: "IX_GuessMeAnswers_QuestionId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GuessMeQuestions",
            table: "GuessMeQuestions",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GuessMeAnswers",
            table: "GuessMeAnswers",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_GuessMeAnswers_GuessMeQuestions_QuestionId",
            table: "GuessMeAnswers",
            column: "QuestionId",
            principalTable: "GuessMeQuestions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_GuessMeAnswers_GuessMeQuestions_QuestionId",
            table: "GuessMeAnswers");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GuessMeQuestions",
            table: "GuessMeQuestions");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GuessMeAnswers",
            table: "GuessMeAnswers");

        migrationBuilder.RenameTable(
            name: "GuessMeQuestions",
            newName: "GuessMeQuestionsEntity");

        migrationBuilder.RenameTable(
            name: "GuessMeAnswers",
            newName: "GuessMeAnswersEntity");

        migrationBuilder.RenameIndex(
            name: "IX_GuessMeAnswers_QuestionId",
            table: "GuessMeAnswersEntity",
            newName: "IX_GuessMeAnswersEntity_QuestionId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GuessMeQuestionsEntity",
            table: "GuessMeQuestionsEntity",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GuessMeAnswersEntity",
            table: "GuessMeAnswersEntity",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_GuessMeAnswersEntity_GuessMeQuestionsEntity_QuestionId",
            table: "GuessMeAnswersEntity",
            column: "QuestionId",
            principalTable: "GuessMeQuestionsEntity",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
