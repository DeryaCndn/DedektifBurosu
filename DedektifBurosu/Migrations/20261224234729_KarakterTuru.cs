using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.Migrations
{
    /// <inheritdoc />
    public partial class KarakterTuru : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Characters",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "Characters");
        }
    }
}
