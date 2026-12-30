using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IkeaWeb.Migrations;

/// <inheritdoc />
public partial class _20261227154501_AddBanners : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Banners",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ButtonText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LinkUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                StartsAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                EndsAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Banners", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Banners_Code",
            table: "Banners",
            column: "Code",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Banners");
    }
}
