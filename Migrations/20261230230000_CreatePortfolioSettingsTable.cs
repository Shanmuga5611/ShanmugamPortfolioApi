using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PortfolioApi.Data;

#nullable disable

namespace PortfolioApi.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("20261230230000_CreatePortfolioSettingsTable")]
public partial class CreatePortfolioSettingsTable : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.PortfolioSettings', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PortfolioSettings]
    (
        [Id] int NOT NULL,
        [ExperienceTitle] nvarchar(160) NOT NULL,
        CONSTRAINT [PK_PortfolioSettings] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM [dbo].[PortfolioSettings] WHERE [Id] = 1)
BEGIN
    INSERT INTO [dbo].[PortfolioSettings] ([Id], [ExperienceTitle])
    VALUES (1, N'3 Years 5 Months (TOTAL: 4 ROLES)');
END;");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.PortfolioSettings', N'U') IS NOT NULL
    DROP TABLE [dbo].[PortfolioSettings];");
    }
}
