using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.Migrations
{
    /// <inheritdoc />
    public partial class GorunurlukKosullari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VisibilityConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TargetType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: false),
                    RequiredQuestionId = table.Column<int>(type: "int", nullable: false),
                    GroupOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisibilityConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisibilityConditions_DialogueQuestions_RequiredQuestionId",
                        column: x => x.RequiredQuestionId,
                        principalTable: "DialogueQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VisibilityConditions_RequiredQuestionId",
                table: "VisibilityConditions",
                column: "RequiredQuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VisibilityConditions");
        }
    }
}
