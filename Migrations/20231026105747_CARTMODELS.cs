using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class CARTMODELS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_AspNetUsers_UserId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Products_ProductId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Variants_VariantId",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_ProductId",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_VariantId",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "VariantId",
                table: "Carts");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Carts",
                newName: "ApplicationUserId");

            migrationBuilder.RenameColumn(
                name: "Qty",
                table: "Carts",
                newName: "TravelRouteId");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "Carts",
                newName: "SelectedLunchId");

            migrationBuilder.RenameIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                newName: "IX_Carts_ApplicationUserId");

            migrationBuilder.AddColumn<string>(
                name: "Ip",
                table: "Carts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAcBus",
                table: "Carts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsBreakfastIncluded",
                table: "Carts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfPassengers",
                table: "Carts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PickupPointId",
                table: "Carts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "TotalPrice",
                table: "Carts",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "TravelDate",
                table: "Carts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Carts_TravelRouteId",
                table: "Carts",
                column: "TravelRouteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_AspNetUsers_ApplicationUserId",
                table: "Carts",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_TravelRoutes_TravelRouteId",
                table: "Carts",
                column: "TravelRouteId",
                principalTable: "TravelRoutes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_AspNetUsers_ApplicationUserId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_TravelRoutes_TravelRouteId",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_TravelRouteId",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "Ip",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "IsAcBus",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "IsBreakfastIncluded",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "NumberOfPassengers",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "PickupPointId",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "TravelDate",
                table: "Carts");

            migrationBuilder.RenameColumn(
                name: "TravelRouteId",
                table: "Carts",
                newName: "Qty");

            migrationBuilder.RenameColumn(
                name: "SelectedLunchId",
                table: "Carts",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserId",
                table: "Carts",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Carts_ApplicationUserId",
                table: "Carts",
                newName: "IX_Carts_UserId");

            migrationBuilder.AddColumn<int>(
                name: "VariantId",
                table: "Carts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_ProductId",
                table: "Carts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_VariantId",
                table: "Carts",
                column: "VariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_AspNetUsers_UserId",
                table: "Carts",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Products_ProductId",
                table: "Carts",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Variants_VariantId",
                table: "Carts",
                column: "VariantId",
                principalTable: "Variants",
                principalColumn: "Id");
        }
    }
}
