using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddThemeColorsToWebSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FooterBgColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FooterHeadingColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FooterTextColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeaderBgColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeaderHoverColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeaderTextColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNavColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PageBgColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PageTextColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryColor",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FooterBgColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "FooterHeadingColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "FooterTextColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "HeaderBgColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "HeaderHoverColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "HeaderTextColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "MobileNavColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "PageBgColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "PageTextColor",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "PrimaryColor",
                table: "WebSettings");
        }
    }
}
