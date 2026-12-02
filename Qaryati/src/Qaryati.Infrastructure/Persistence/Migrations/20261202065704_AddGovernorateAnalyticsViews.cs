using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qaryati.Infrastructure.Persistence.Migrations
{
    public partial class AddGovernorateAnalyticsViews : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE MATERIALIZED VIEW governorate_analytics AS
                WITH ranked_population AS (
                    SELECT "VillageId", "Population",
                        ROW_NUMBER() OVER (PARTITION BY "VillageId" ORDER BY "ReferenceYear" DESC, "Id" DESC) AS rn
                    FROM "PopulationRecords"
                ),
                village_areas AS (
                    SELECT "VillageId", MAX("Area") AS area
                    FROM "VillageLocations"
                    WHERE "Area" > 0 AND "Area" < 'Infinity'::double precision
                    GROUP BY "VillageId"
                ),
                village_facilities AS (
                    SELECT "VillageId", COUNT(*) AS facility_count
                    FROM "PublicFacilities"
                    GROUP BY "VillageId"
                ),
                village_sources AS (
                    SELECT "VillageId", "SourceId" FROM "PopulationRecords" WHERE "SourceId" IS NOT NULL
                    UNION
                    SELECT "VillageId", "SourceId" FROM "VillageNames" WHERE "SourceId" IS NOT NULL
                    UNION
                    SELECT "VillageId", "SourceId" FROM "HistoricalEvents" WHERE "SourceId" IS NOT NULL
                ),
                source_statistics AS (
                    SELECT v."Governorate",
                        COUNT(DISTINCT s."VillageId") AS villages_with_sources,
                        COUNT(DISTINCT s."SourceId") AS total_sources
                    FROM "Villages" v
                    JOIN village_sources s ON s."VillageId" = v."Id"
                    GROUP BY v."Governorate"
                )
                SELECT
                    v."Governorate" AS "Governorate",
                    COUNT(*)::integer AS "TotalVillages",
                    COALESCE(SUM(p."Population"), 0)::bigint AS "TotalPopulation",
                    COUNT(p."Population")::integer AS "VillagesWithPopulation",
                    SUM(a.area) AS "TotalArea",
                    (SUM(p."Population") FILTER (WHERE a.area IS NOT NULL))::double precision / NULLIF(SUM(a.area) FILTER (WHERE p."Population" IS NOT NULL), 0) AS "PopulationDensity",
                    (COUNT(*) FILTER (WHERE p."Population" IS NOT NULL AND a.area IS NOT NULL))::integer AS "VillagesWithDensityData",
                    COALESCE(SUM(f.facility_count), 0)::integer AS "TotalFacilities",
                    COALESCE(s.villages_with_sources, 0)::integer AS "VillagesWithSources",
                    COALESCE(s.total_sources, 0)::integer AS "TotalSources",
                    (COALESCE(s.villages_with_sources, 0) * 100.0 / COUNT(*))::double precision AS "SourceCoveragePercentage",
                    CURRENT_TIMESTAMP AS "GeneratedAtUtc"
                FROM "Villages" v
                LEFT JOIN ranked_population p ON p."VillageId" = v."Id" AND p.rn = 1
                LEFT JOIN village_areas a ON a."VillageId" = v."Id"
                LEFT JOIN village_facilities f ON f."VillageId" = v."Id"
                LEFT JOIN source_statistics s ON s."Governorate" = v."Governorate"
                GROUP BY v."Governorate", s.villages_with_sources, s.total_sources;
                """);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX ix_governorate_analytics ON governorate_analytics ("Governorate");
                """);

            migrationBuilder.Sql("""
                CREATE MATERIALIZED VIEW governorate_facility_distribution AS
                SELECT
                    v."Governorate" AS "Governorate",
                    f."Type" AS "Type",
                    COUNT(*)::integer AS "Count",
                    (COUNT(*) * 100.0 / SUM(COUNT(*)) OVER (PARTITION BY v."Governorate"))::double precision AS "Percentage"
                FROM "PublicFacilities" f
                JOIN "Villages" v ON v."Id" = f."VillageId"
                GROUP BY v."Governorate", f."Type";
                """);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX ix_governorate_facility_distribution ON governorate_facility_distribution ("Governorate", "Type");
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP MATERIALIZED VIEW IF EXISTS governorate_facility_distribution;");
            migrationBuilder.Sql("DROP MATERIALIZED VIEW IF EXISTS governorate_analytics;");
        }
    }
}
