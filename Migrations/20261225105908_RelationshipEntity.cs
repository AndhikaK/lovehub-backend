using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lovehub_backend.Migrations;

/// <inheritdoc />
public partial class _20261225105908_RelationshipEntity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "InvitationCode",
            table: "Users",
            type: "character varying(8)",
            maxLength: 8,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "relationships",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                PartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_relationships", x => x.Id);
                table.ForeignKey(
                    name: "FK_relationships_Users_PartnerId",
                    column: x => x.PartnerId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_relationships_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Users_InvitationCode",
            table: "Users",
            column: "InvitationCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_relationships_PartnerId",
            table: "relationships",
            column: "PartnerId");

        migrationBuilder.CreateIndex(
            name: "IX_relationships_UserId",
            table: "relationships",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "relationships");

        migrationBuilder.DropIndex(
            name: "IX_Users_InvitationCode",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "InvitationCode",
            table: "Users");
    }
}
