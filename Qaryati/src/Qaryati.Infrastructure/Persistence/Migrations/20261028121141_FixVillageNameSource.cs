using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qaryati.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixVillageNameSource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VillageNames_InformationSources_InformationSourceId",
                table: "VillageNames");

            migrationBuilder.RenameColumn(
                name: "InformationSourceId",
                table: "VillageNames",
                newName: "SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_VillageNames_InformationSourceId",
                table: "VillageNames",
                newName: "IX_VillageNames_SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_VillageNames_InformationSources_SourceId",
                table: "VillageNames",
                column: "SourceId",
                principalTable: "InformationSources",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VillageNames_InformationSources_SourceId",
                table: "VillageNames");

            migrationBuilder.RenameColumn(
                name: "SourceId",
                table: "VillageNames",
                newName: "InformationSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_VillageNames_SourceId",
                table: "VillageNames",
                newName: "IX_VillageNames_InformationSourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_VillageNames_InformationSources_InformationSourceId",
                table: "VillageNames",
                column: "InformationSourceId",
                principalTable: "InformationSources",
                principalColumn: "Id");
        }
    }
}
