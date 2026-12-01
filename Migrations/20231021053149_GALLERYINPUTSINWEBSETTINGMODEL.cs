using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class GALLERYINPUTSINWEBSETTINGMODEL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "Products",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "Quote",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "QuoteSubTitle",
                table: "WebSettings");

            migrationBuilder.RenameColumn(
                name: "VendorSlider",
                table: "WebSettings",
                newName: "Gallery");

            migrationBuilder.RenameColumn(
                name: "QuoteTitle",
                table: "WebSettings",
                newName: "GalleryTitle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GalleryTitle",
                table: "WebSettings",
                newName: "QuoteTitle");

            migrationBuilder.RenameColumn(
                name: "Gallery",
                table: "WebSettings",
                newName: "VendorSlider");

            migrationBuilder.AddColumn<string>(
                name: "ProductTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Products",
                table: "WebSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Quote",
                table: "WebSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "QuoteSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
