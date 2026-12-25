using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.Migrations
{
    /// <inheritdoc />
    public partial class SupheliKosullari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SuspectConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CharacterId = table.Column<int>(type: "int", nullable: false),
                    RequiredQuestionId = table.Column<int>(type: "int", nullable: true),
                    RequiredEvidenceId = table.Column<int>(type: "int", nullable: true),
                    GroupOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuspectConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuspectConditions_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SuspectConditions_DialogueQuestions_RequiredQuestionId",
                        column: x => x.RequiredQuestionId,
                        principalTable: "DialogueQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SuspectConditions_Evidences_RequiredEvidenceId",
                        column: x => x.RequiredEvidenceId,
                        principalTable: "Evidences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SuspectConditions_CharacterId",
                table: "SuspectConditions",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_SuspectConditions_RequiredEvidenceId",
                table: "SuspectConditions",
                column: "RequiredEvidenceId");

            migrationBuilder.CreateIndex(
                name: "IX_SuspectConditions_RequiredQuestionId",
                table: "SuspectConditions",
                column: "RequiredQuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SuspectConditions");
        }
    }
}
