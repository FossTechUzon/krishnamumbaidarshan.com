using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddHolidayPackageExtraFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "HolidayPackages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "HolidayPackages",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "HolidayPackages",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "HolidayPackages",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subtitle",
                table: "HolidayPackages",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "HolidayPackages");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "HolidayPackages");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "HolidayPackages");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "HolidayPackages");

            migrationBuilder.DropColumn(
                name: "Subtitle",
                table: "HolidayPackages");
        }
    }
}
