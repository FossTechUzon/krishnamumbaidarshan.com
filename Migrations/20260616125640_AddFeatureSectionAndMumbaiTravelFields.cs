using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class AddFeatureSectionAndMumbaiTravelFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FeatureSection",
                table: "WebSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "FeatureSectionSubTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeatureSectionTitle",
                table: "WebSettings",
                type: "nvarchar(max)",
                nullable: true);

            // Check and add MumbaiDarshanTravels columns only if they don't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'ActivitiesJson')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [ActivitiesJson] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'BestTimeToVisit')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [BestTimeToVisit] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'DetailedDescription')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [DetailedDescription] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'Duration')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [Duration] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'EntryFee')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [EntryFee] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'GalleryImages')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [GalleryImages] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'Highlights')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [Highlights] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'ItineraryJson')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [ItineraryJson] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'LocationName')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [LocationName] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'MapEmbedUrl')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [MapEmbedUrl] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'Rating')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [Rating] float NOT NULL DEFAULT 0.0;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'ReviewsCount')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [ReviewsCount] int NOT NULL DEFAULT 0;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'Timings')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [Timings] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'TravelerTips')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [TravelerTips] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[MumbaiDarshanTravels]') AND name = 'VideoUrl')
                    ALTER TABLE [MumbaiDarshanTravels] ADD [VideoUrl] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[FAQs]') AND name = 'Font')
                    ALTER TABLE [FAQs] ADD [Font] nvarchar(max) NULL;
                
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[FAQs]') AND name = 'Img')
                    ALTER TABLE [FAQs] ADD [Img] nvarchar(max) NULL;
            ");

            migrationBuilder.CreateTable(
                name: "FeatureSections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ButtonText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureSections", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeatureSections");

            migrationBuilder.DropColumn(
                name: "FeatureSection",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "FeatureSectionSubTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "FeatureSectionTitle",
                table: "WebSettings");

            migrationBuilder.DropColumn(
                name: "ActivitiesJson",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "BestTimeToVisit",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "DetailedDescription",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "EntryFee",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "GalleryImages",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "Highlights",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "ItineraryJson",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "LocationName",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "MapEmbedUrl",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "ReviewsCount",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "Timings",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "TravelerTips",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "VideoUrl",
                table: "MumbaiDarshanTravels");

            migrationBuilder.DropColumn(
                name: "Font",
                table: "FAQs");

            migrationBuilder.DropColumn(
                name: "Img",
                table: "FAQs");
        }
    }
}
