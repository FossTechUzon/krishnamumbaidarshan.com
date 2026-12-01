using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddMumbaiDarshanTravelIdToPlace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MumbaiDarshanTravelId",
                table: "Places",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MumbaiDarshanTravelId",
                table: "Places");
        }
    }
}
