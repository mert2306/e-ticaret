using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Enes_eTicaret.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialProductBrands : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                INSERT INTO [Markalar] ([Ad], [Slug], [GorselUrl], [IsActive], [IsFeatured], [Sira], [CreatedAt], [IsDeleted])
                SELECT seed.[Ad], seed.[Slug], seed.[GorselUrl], CAST(1 AS bit), CAST(1 AS bit), seed.[Sira], SYSUTCDATETIME(), CAST(0 AS bit)
                FROM (VALUES
                    (N'Goulds',     N'goulds',     N'/enes-theme/images/site/499afc00a78b6c0d.png', 1),
                    (N'Xylem',      N'xylem',      N'/enes-theme/images/site/afe039e6a72cfa76.png', 2),
                    (N'Flygt',      N'flygt',      N'/enes-theme/images/site/cb40c1c7bc6fa76d.png', 3),
                    (N'Ebara',      N'ebara',      N'/enes-theme/images/site/528c73171cf07f31.png', 4),
                    (N'Sumak',      N'sumak',      N'/enes-theme/images/site/e88a61ce569dfa5b.png', 5),
                    (N'İmpo',       N'impo',       N'/enes-theme/images/site/bc6741fb251a188e.png', 6),
                    (N'City Pumps', N'city-pumps', N'/enes-theme/images/site/1013ca6fa1378b05.png', 7),
                    (N'Etna',       N'etna',       N'/enes-theme/images/site/7325cc53dc4506ef.png', 8)
                ) AS seed([Ad], [Slug], [GorselUrl], [Sira])
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM [Markalar] AS existing
                    WHERE existing.[Ad] = seed.[Ad] OR existing.[Slug] = seed.[Slug]
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DELETE marka
                FROM [Markalar] AS marka
                WHERE marka.[Slug] IN (N'goulds', N'xylem', N'flygt', N'ebara', N'sumak', N'impo', N'city-pumps', N'etna')
                  AND NOT EXISTS (SELECT 1 FROM [Urunler] AS urun WHERE urun.[UrunMarkaId] = marka.[Id]);
                """);
        }
    }
}
