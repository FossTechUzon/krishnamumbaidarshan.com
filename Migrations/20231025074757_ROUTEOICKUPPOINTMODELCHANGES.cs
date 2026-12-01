using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class ROUTEOICKUPPOINTMODELCHANGES : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoutePickupPoints_TravelRoutes_TravelRouteId",
                table: "RoutePickupPoints");

            migrationBuilder.DropColumn(
                name: "RouteId",
                table: "RoutePickupPoints");

            migrationBuilder.AlterColumn<int>(
                name: "TravelRouteId",
                table: "RoutePickupPoints",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RoutePickupPoints_TravelRoutes_TravelRouteId",
                table: "RoutePickupPoints",
                column: "TravelRouteId",
                principalTable: "TravelRoutes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoutePickupPoints_TravelRoutes_TravelRouteId",
                table: "RoutePickupPoints");

            migrationBuilder.AlterColumn<int>(
                name: "TravelRouteId",
                table: "RoutePickupPoints",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "RouteId",
                table: "RoutePickupPoints",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_RoutePickupPoints_TravelRoutes_TravelRouteId",
                table: "RoutePickupPoints",
                column: "TravelRouteId",
                principalTable: "TravelRoutes",
                principalColumn: "Id");
        }
    }
}
