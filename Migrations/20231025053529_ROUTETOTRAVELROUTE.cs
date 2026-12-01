using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class ROUTETOTRAVELROUTE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoutePickupPoints_Routes_RouteId",
                table: "RoutePickupPoints");

            migrationBuilder.DropTable(
                name: "Routes");

            migrationBuilder.DropIndex(
                name: "IX_RoutePickupPoints_RouteId",
                table: "RoutePickupPoints");

            migrationBuilder.AddColumn<int>(
                name: "TravelRouteId",
                table: "RoutePickupPoints",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TravelRoutes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoofPickupPoint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TravelRoutes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoutePickupPoints_TravelRouteId",
                table: "RoutePickupPoints",
                column: "TravelRouteId");

            migrationBuilder.AddForeignKey(
                name: "FK_RoutePickupPoints_TravelRoutes_TravelRouteId",
                table: "RoutePickupPoints",
                column: "TravelRouteId",
                principalTable: "TravelRoutes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoutePickupPoints_TravelRoutes_TravelRouteId",
                table: "RoutePickupPoints");

            migrationBuilder.DropTable(
                name: "TravelRoutes");

            migrationBuilder.DropIndex(
                name: "IX_RoutePickupPoints_TravelRouteId",
                table: "RoutePickupPoints");

            migrationBuilder.DropColumn(
                name: "TravelRouteId",
                table: "RoutePickupPoints");

            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoofPickupPoint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoutePickupPoints_RouteId",
                table: "RoutePickupPoints",
                column: "RouteId");

            migrationBuilder.AddForeignKey(
                name: "FK_RoutePickupPoints_Routes_RouteId",
                table: "RoutePickupPoints",
                column: "RouteId",
                principalTable: "Routes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
