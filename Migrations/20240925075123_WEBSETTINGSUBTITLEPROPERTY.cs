using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class WEBSETTINGSUBTITLEPROPERTY : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AboutSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BlogSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategorySubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAQsSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GallerySubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeamSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TestimonialSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AboutSubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "BlogSubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "CategorySubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "FAQsSubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "GallerySubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "ProductSubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "TeamSubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "TestimonialSubTitle",
                table: "WebSettings");
        }
    }
}
