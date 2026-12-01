using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class PICKUPPOINTMODELs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "PickupPoints",
                newName: "Location");

            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "PickupPoints",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Area",
                table: "PickupPoints");

            migrationBuilder.RenameColumn(
                name: "Location",
                table: "PickupPoints",
                newName: "Name");
        }
    }
}
