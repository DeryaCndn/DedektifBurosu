using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.Migrations
{
    /// <inheritdoc />
    public partial class AllowRepeatedQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UsedQuestions_PlayerProgressId_DialogueQuestionId",
                table: "UsedQuestions");

            migrationBuilder.CreateIndex(
                name: "IX_UsedQuestions_PlayerProgressId",
                table: "UsedQuestions",
                column: "PlayerProgressId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UsedQuestions_PlayerProgressId",
                table: "UsedQuestions");

            migrationBuilder.CreateIndex(
                name: "IX_UsedQuestions_PlayerProgressId_DialogueQuestionId",
                table: "UsedQuestions",
                columns: new[] { "PlayerProgressId", "DialogueQuestionId" },
                unique: true);
        }
    }
}
