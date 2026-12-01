using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class SLIDERIMAGETITEL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OnImageSubtitle",
                table: "SliderImages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OnImageTitle",
                table: "SliderImages",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OnImageSubtitle",
                table: "SliderImages");

            migrationBuilder.DropColumn(
                name: "OnImageTitle",
                table: "SliderImages");
        }
    }
}
