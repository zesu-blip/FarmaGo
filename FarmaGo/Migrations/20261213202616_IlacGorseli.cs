using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmaGo.Migrations
{
    /// <inheritdoc />
    public partial class IlacGorseli : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GorselYolu",
                table: "Ilaclar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GorselYolu",
                table: "Ilaclar");
        }
    }
}
