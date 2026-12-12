using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddAboutUsOverlayFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClosingQuote",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscoverLabel",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PillSubTitle",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PillTitle",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PolaroidCaption",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmallImage",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClosingQuote",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "DiscoverLabel",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "PillSubTitle",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "PillTitle",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "PolaroidCaption",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "SmallImage",
                table: "AboutUs");
        }
    }
}
