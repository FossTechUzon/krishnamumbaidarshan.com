using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddGuideFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LanguagesSpoken",
                table: "Teams",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Rating",
                table: "Teams",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "ShortBio",
                table: "Teams",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialtyTours",
                table: "Teams",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ToursCount",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LanguagesSpoken",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "ShortBio",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "SpecialtyTours",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "ToursCount",
                table: "Teams");
        }
    }
}
