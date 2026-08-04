using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortfolioApi.Migrations
{
    /// <inheritdoc />
    public partial class intialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KeyProjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Highlights = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeyProjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfessionalSummaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Point = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalSummaries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TechnicalSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Items = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalSkills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkExperiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkExperiences", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "KeyProjects",
                columns: new[] { "Id", "Description", "Highlights", "SortOrder", "SubTitle", "Title" },
                values: new object[,]
                {
                    { 1, "Tech: ASP.NET, Oracle SQL (Toad), jQuery, AJAX", "Migrated legacy VB (GRAPES) modules to ASP.NET MVC across Advertisement, Finance, Materials, Circulation, HR|Identified and resolved logical gaps, validation issues, missing functionalities|Fixed production bugs and ensured timely deployment|Coordinated team by assigning tasks, reviewing code, managing workflow|Generated reports using Crystal Reports and RDLC", 1, "Refulgencenic Pvt Ltd / Kumudham Publication Pvt Ltd - .NET Full-Stack Developer - Team Size: 3", "ERP Applications (Advertisement, Material, Circulation, HR, Finance)" },
                    { 2, "No-code dynamic forms with task assignment, monitoring, and leave application features.", "Implemented features based on project requirements, built dynamic forms with various field types|Designed and maintained reusable code for both front-end and back-end data flow", 2, "Dynamic form builder with task assignment and role-based project management", "Work Over - Dynamic Form & Task Management System" },
                    { 3, "Seamless online shopping experience for customized awards and trophies.", "Product showcase with detailed descriptions and prices|Customization via dynamic form options (text areas, drop-downs)|Built CRUD system for product listings and monthly sales reporting", 3, "E-commerce platform for the awards and trophies industry", "Trophy Deals & Help Desk (E-commerce Platform)" }
                });

            migrationBuilder.InsertData(
                table: "ProfessionalSummaries",
                columns: new[] { "Id", "Point", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Developed customized, data-centric web applications using ASP.NET MVC, C#, VB, HTML, jQuery, JavaScript, MS SQL, and Oracle SQL.", 1 },
                    { 2, "Strong knowledge of Object-Oriented Programming (OOPs) concepts.", 2 },
                    { 3, "Hands-on experience with ASP.NET Core MVC, Web API, ASP.NET MVC Framework, ASP.NET Web Forms, C#, VB.NET, and SQL Server / PostgreSQL / Oracle SQL.", 3 },
                    { 4, "Skilled in JavaScript, jQuery, AJAX, and Bootstrap.", 4 },
                    { 5, "Able to work independently and collaboratively with minimal supervision.", 5 },
                    { 6, "Effective in team communication, collaborative working, and mentoring.", 6 }
                });

            migrationBuilder.InsertData(
                table: "TechnicalSkills",
                columns: new[] { "Id", "Category", "Items", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Programming Languages", "C#, VB.NET, JavaScript, jQuery, AJAX, Web API", 1 },
                    { 2, "Web Technologies", "HTML, CSS, JavaScript, Bootstrap", 2 },
                    { 3, "Databases", "MS SQL Server, PostgreSQL, Oracle SQL", 3 },
                    { 4, "Frameworks", "ASP.NET Core, ASP.NET MVC Core, Web API, ASP.NET Web Forms", 4 },
                    { 5, "Tools / IDE", "Visual Studio 2013, 2019, 2022; Toad; Crystal Reports; RDLC", 5 }
                });

            migrationBuilder.InsertData(
                table: "WorkExperiences",
                columns: new[] { "Id", "Company", "Duration", "Role", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Kumudham Publication Pvt Ltd", "May 2026 - Present", "Jr. .NET Developer - ERP (Advt, Material, Circulation, HR, Finance), VB.NET Desktop, Web API", 1 },
                    { 2, "Refulgencenic Pvt Ltd", "Dec 2024 - Apr 2026", "Software Developer - ERP Applications, VB.NET Desktop App", 2 },
                    { 3, "DSM Soft Pvt Ltd", "Jun 2024 - Nov 2024", "Software Developer - Milky Way", 3 },
                    { 4, "DESSS Applying Technologies Pvt Ltd", "Apr 2023 - Apr 2024", "Software Developer - Work Over, Help Desk & Trophy Deals", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KeyProjects");

            migrationBuilder.DropTable(
                name: "ProfessionalSummaries");

            migrationBuilder.DropTable(
                name: "TechnicalSkills");

            migrationBuilder.DropTable(
                name: "WorkExperiences");
        }
    }
}
