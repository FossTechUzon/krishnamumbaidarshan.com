using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class CreateHaltingPointsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HaltingPoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MainImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MultipleImages = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortsUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MetaKeyword = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    MetaDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    MumbaiDarshanTravelId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HaltingPoints", x => x.Id);
                });

            // Migrate existing halting points data from Places table
            migrationBuilder.Sql(@"
                INSERT INTO HaltingPoints (Name, Slug, ShortDescription, Description, MainImage, MultipleImages, VideoUrl, ShortsUrl, MetaKeyword, MetaDescription, SortOrder, MumbaiDarshanTravelId, CreatedAt, LastModified)
                SELECT Name, Slug, ShortDescription, Description, MainImage, MultipleImages, VideoUrl, ShortsUrl, MetaKeyword, MetaDescription, SortOrder, MumbaiDarshanTravelId, CreatedAt, LastModified
                FROM Places
                WHERE Name IN (
                    'Gateway of India',
                    'Taj Mahal Hotel',
                    'Coastal Darshan',
                    'CSMVS Museum',
                    'Marine Drive — Nariman Point',
                    'Mahalaxmi Temple',
                    'Indian Film Museum',
                    'Siddhivinayak Temple',
                    'Band Stand',
                    'Bandra-Worli Sea Link',
                    'Bollywood Museum'
                )
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HaltingPoints");
        }
    }
}
