using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioSmart.Migrations
{
    /// <inheritdoc />
    public partial class ImagenLibro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenUrl",
                table: "Libros",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenUrl",
                table: "Libros");
        }
    }
}
