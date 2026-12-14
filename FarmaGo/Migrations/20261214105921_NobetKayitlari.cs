using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmaGo.Migrations
{
    /// <inheritdoc />
    public partial class NobetKayitlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NobetKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bitis = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NobetKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NobetKayitlari_Eczaneler_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczaneler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NobetKayitlari_EczaneId",
                table: "NobetKayitlari",
                column: "EczaneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NobetKayitlari");
        }
    }
}
