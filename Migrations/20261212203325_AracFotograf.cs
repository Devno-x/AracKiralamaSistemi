using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AracKiralamaSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AracFotograf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Resim",
                table: "Araclar",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Resim",
                table: "Araclar");
        }
    }
}
