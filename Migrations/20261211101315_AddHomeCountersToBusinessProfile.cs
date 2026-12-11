using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeCountersToBusinessProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Counter1Subtitle",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter1Title",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter1Value",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter2Subtitle",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter2Title",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter2Value",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter3Subtitle",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter3Title",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter3Value",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter4Subtitle",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter4Title",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Counter4Value",
                table: "BusinessProfile",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Counter1Subtitle",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter1Title",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter1Value",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter2Subtitle",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter2Title",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter2Value",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter3Subtitle",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter3Title",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter3Value",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter4Subtitle",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter4Title",
                table: "BusinessProfile");

            migrationBuilder.DropColumn(
                name: "Counter4Value",
                table: "BusinessProfile");
        }
    }
}
