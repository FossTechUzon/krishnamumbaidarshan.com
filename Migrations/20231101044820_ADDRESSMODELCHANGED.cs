using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class ADDRESSMODELCHANGED : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlternatePhone",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "Landmark",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "Locality",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "PinCode",
                table: "Addresses");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "Addresses",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Addresses",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "MainAddress",
                table: "Addresses",
                newName: "Email");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Addresses",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "Addresses",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Addresses",
                newName: "MainAddress");

            migrationBuilder.AddColumn<string>(
                name: "AlternatePhone",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Landmark",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locality",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PinCode",
                table: "Addresses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
