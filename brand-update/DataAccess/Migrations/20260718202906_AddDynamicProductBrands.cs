using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Enes_eTicaret.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddDynamicProductBrands : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UrunMarkaId",
                table: "Urunler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Markalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GorselUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    Sira = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Markalar", x => x.Id);
                });

            migrationBuilder.Sql(
                """
                ;WITH ExistingBrands AS
                (
                    SELECT LTRIM(RTRIM([Marka])) AS [Ad], MIN([Id]) AS [SourceId]
                    FROM [Urunler]
                    WHERE [Marka] IS NOT NULL AND LTRIM(RTRIM([Marka])) <> N''
                    GROUP BY LTRIM(RTRIM([Marka]))
                )
                INSERT INTO [Markalar] ([Ad], [Slug], [IsActive], [IsFeatured], [Sira], [CreatedAt], [IsDeleted])
                SELECT [Ad], CONCAT(N'marka-', [SourceId]), CAST(1 AS bit), CAST(1 AS bit),
                       ROW_NUMBER() OVER (ORDER BY [Ad]), SYSUTCDATETIME(), CAST(0 AS bit)
                FROM ExistingBrands;

                UPDATE urun
                SET urun.[UrunMarkaId] = marka.[Id]
                FROM [Urunler] AS urun
                INNER JOIN [Markalar] AS marka
                    ON marka.[Ad] = LTRIM(RTRIM(urun.[Marka]));
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_UrunMarkaId",
                table: "Urunler",
                column: "UrunMarkaId");

            migrationBuilder.CreateIndex(
                name: "IX_Markalar_Slug",
                table: "Markalar",
                column: "Slug",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Urunler_Markalar_UrunMarkaId",
                table: "Urunler",
                column: "UrunMarkaId",
                principalTable: "Markalar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Urunler_Markalar_UrunMarkaId",
                table: "Urunler");

            migrationBuilder.DropTable(
                name: "Markalar");

            migrationBuilder.DropIndex(
                name: "IX_Urunler_UrunMarkaId",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "UrunMarkaId",
                table: "Urunler");
        }
    }
}
