using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qaryati.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureVillageRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VillageRelationships_VillageId",
                table: "VillageRelationships");

            migrationBuilder.CreateIndex(
                name: "IX_VillageRelationships_VillageId_RelatedVillageId_Type",
                table: "VillageRelationships",
                columns: new[] { "VillageId", "RelatedVillageId", "Type" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VillageRelationships_VillageId_RelatedVillageId_Type",
                table: "VillageRelationships");

            migrationBuilder.CreateIndex(
                name: "IX_VillageRelationships_VillageId",
                table: "VillageRelationships",
                column: "VillageId");
        }
    }
}
