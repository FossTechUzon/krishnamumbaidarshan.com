using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class Bideo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GalleryVideoId",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoSectionTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GalleryVideoId",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "VideoSectionTitle",
                table: "WebSettings");
        }
    }
}
