using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FossTech.Migrations
{
    /// <inheritdoc />
    public partial class NewMigarq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No-op: LanguagesSpoken, ShortBio, SpecialtyTours were never
            // successfully applied to the database. These properties are
            // commented out in Team.cs and should not be in the DB schema.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op: nothing was added in Up(), nothing to revert.
        }
    }
}
