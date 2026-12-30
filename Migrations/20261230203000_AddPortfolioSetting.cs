using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PortfolioApi.Data;

#nullable disable

namespace PortfolioApi.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("20261230203000_AddPortfolioSetting")]
public partial class AddPortfolioSetting : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PortfolioSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                ExperienceTitle = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_PortfolioSettings", x => x.Id));

        migrationBuilder.InsertData(
            table: "PortfolioSettings",
            columns: new[] { "Id", "ExperienceTitle" },
            values: new object[] { 1, "3 Years 5 Months (TOTAL: 4 ROLES)" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "PortfolioSettings");
    }
}
