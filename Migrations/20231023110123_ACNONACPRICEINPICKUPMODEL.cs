using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class ACNONACPRICEINPICKUPMODEL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Price",
                table: "PickupPoints",
                newName: "NonAcPrice");

            migrationBuilder.AddColumn<double>(
                name: "AcPrice",
                table: "PickupPoints",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcPrice",
                table: "PickupPoints");

            migrationBuilder.RenameColumn(
                name: "NonAcPrice",
                table: "PickupPoints",
                newName: "Price");
        }
    }
}
