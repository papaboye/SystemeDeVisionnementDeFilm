using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemeDeVisionnementDeFilm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Ajoutscolonnes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "anneeSortie",
                table: "Films",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "anneeSortie",
                table: "Films");
        }
    }
}
