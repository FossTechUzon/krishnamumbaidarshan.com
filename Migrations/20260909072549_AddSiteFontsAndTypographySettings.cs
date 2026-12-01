using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddSiteFontsAndTypographySettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BodyFont",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ButtonFont",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomFontName",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FooterFont",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeadingFont",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NavFont",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VideoFile",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "SiteFonts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsCustom = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteFonts", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SiteFonts",
                columns: new[] { "Name", "IsCustom", "CreatedAt" },
                values: new object[,]
                {
                    { "Montserrat", false, DateTime.UtcNow },
                    { "Playfair Display", false, DateTime.UtcNow },
                    { "Poppins", false, DateTime.UtcNow },
                    { "Outfit", false, DateTime.UtcNow },
                    { "Oswald", false, DateTime.UtcNow },
                    { "Inter", false, DateTime.UtcNow },
                    { "Roboto", false, DateTime.UtcNow },
                    { "Open Sans", false, DateTime.UtcNow },
                    { "Lato", false, DateTime.UtcNow },
                    { "Raleway", false, DateTime.UtcNow },
                    { "Cinzel", false, DateTime.UtcNow },
                    { "Bebas Neue", false, DateTime.UtcNow }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteFonts");

            migrationBuilder.DropColumn(
                name: "BodyFont",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "ButtonFont",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "CustomFontName",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "FooterFont",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "HeadingFont",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "NavFont",
                table: "WebSettings");

            migrationBuilder.AlterColumn<string>(
                name: "VideoFile",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
