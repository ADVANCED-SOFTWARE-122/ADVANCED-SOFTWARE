using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qaryati.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHistoricalEventSource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "HistoricalEvents",
                type: "character varying(3000)",
                maxLength: 3000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "SourceId",
                table: "HistoricalEvents",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalEvents_SourceId",
                table: "HistoricalEvents",
                column: "SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_HistoricalEvents_InformationSources_SourceId",
                table: "HistoricalEvents",
                column: "SourceId",
                principalTable: "InformationSources",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoricalEvents_InformationSources_SourceId",
                table: "HistoricalEvents");

            migrationBuilder.DropIndex(
                name: "IX_HistoricalEvents_SourceId",
                table: "HistoricalEvents");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "HistoricalEvents");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "HistoricalEvents",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(3000)",
                oldMaxLength: 3000);
        }
    }
}
