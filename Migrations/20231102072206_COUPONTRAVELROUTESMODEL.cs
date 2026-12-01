using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class COUPONTRAVELROUTESMODEL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CouponTravelRoutes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CouponId = table.Column<int>(type: "int", nullable: false),
                    TravelRouteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CouponTravelRoutes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CouponTravelRoutes_Coupons_CouponId",
                        column: x => x.CouponId,
                        principalTable: "Coupons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CouponTravelRoutes_TravelRoutes_TravelRouteId",
                        column: x => x.TravelRouteId,
                        principalTable: "TravelRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CouponTravelRoutes_CouponId",
                table: "CouponTravelRoutes",
                column: "CouponId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponTravelRoutes_TravelRouteId",
                table: "CouponTravelRoutes",
                column: "TravelRouteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CouponTravelRoutes");
        }
    }
}
