using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class FEATURESANDSTEPSINPUTSINWEBSETTINGMODEL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Packages");

            migrationBuilder.RenameColumn(
                name: "PackagesTitle",
                table: "WebSettings",
                newName: "StepsTitle");

            migrationBuilder.RenameColumn(
                name: "Packages",
                table: "WebSettings",
                newName: "Steps");

            migrationBuilder.AddColumn<string>(
                name: "FeatureSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeatureTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Features",
                table: "WebSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "StepsSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FeatureSubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "FeatureTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "Features",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "StepsSubTitle",
                table: "WebSettings");

            migrationBuilder.RenameColumn(
                name: "StepsTitle",
                table: "WebSettings",
                newName: "PackagesTitle");

            migrationBuilder.RenameColumn(
                name: "Steps",
                table: "WebSettings",
                newName: "Packages");

            migrationBuilder.CreateTable(
                name: "Packages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    URL = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Packages", x => x.Id);
                });
        }
    }
}
