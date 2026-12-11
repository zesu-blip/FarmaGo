using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmaGo.Migrations
{
    /// <inheritdoc />
    public partial class ReceteAlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EczaciNotu",
                table: "Receteler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EczaneId",
                table: "Receteler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrijinalDosyaAdi",
                table: "Receteler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Receteler_EczaneId",
                table: "Receteler",
                column: "EczaneId");

            migrationBuilder.AddForeignKey(
                name: "FK_Receteler_Eczaneler_EczaneId",
                table: "Receteler",
                column: "EczaneId",
                principalTable: "Eczaneler",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Receteler_Eczaneler_EczaneId",
                table: "Receteler");

            migrationBuilder.DropIndex(
                name: "IX_Receteler_EczaneId",
                table: "Receteler");

            migrationBuilder.DropColumn(
                name: "EczaciNotu",
                table: "Receteler");

            migrationBuilder.DropColumn(
                name: "EczaneId",
                table: "Receteler");

            migrationBuilder.DropColumn(
                name: "OrijinalDosyaAdi",
                table: "Receteler");
        }
    }
}
