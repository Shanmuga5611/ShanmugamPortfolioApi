using Microsoft.EntityFrameworkCore;
using PortfolioApi.Models;

namespace PortfolioApi.Data;

public class PortfolioDbContext : DbContext
{
    public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options) : base(options) { }

    public DbSet<WorkExperience> WorkExperiences => Set<WorkExperience>();
    public DbSet<ProfessionalSummary> ProfessionalSummaries => Set<ProfessionalSummary>();
    public DbSet<TechnicalSkill> TechnicalSkills => Set<TechnicalSkill>();
    public DbSet<KeyProject> KeyProjects => Set<KeyProject>();
    public DbSet<PortfolioSetting> PortfolioSettings => Set<PortfolioSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PortfolioSetting>()
            .Property(x => x.Id)
            .ValueGeneratedNever();
        modelBuilder.Entity<PortfolioSetting>()
            .Property(x => x.ExperienceTitle)
            .HasMaxLength(160);
        modelBuilder.Entity<PortfolioSetting>().HasData(
            new PortfolioSetting { Id = 1, ExperienceTitle = "3 Years 5 Months (TOTAL: 4 ROLES)" }
        );

        // ---------- Work Experience (Total: 3 years) ----------
        modelBuilder.Entity<WorkExperience>().HasData(
            new WorkExperience { Id = 1, Company = "Kumudham Publication Pvt Ltd", Duration = "May 2026 - Present", Role = "Jr. .NET Developer - ERP (Advt, Material, Circulation, HR, Finance), VB.NET Desktop, Web API", SortOrder = 1 },
            new WorkExperience { Id = 2, Company = "Refulgencenic Pvt Ltd", Duration = "Dec 2024 - Apr 2026", Role = "Software Developer - ERP Applications, VB.NET Desktop App", SortOrder = 2 },
            new WorkExperience { Id = 3, Company = "DSM Soft Pvt Ltd", Duration = "Jun 2024 - Nov 2024", Role = "Software Developer - Milky Way", SortOrder = 3 },
            new WorkExperience { Id = 4, Company = "DESSS Applying Technologies Pvt Ltd", Duration = "Apr 2023 - Apr 2024", Role = "Software Developer - Work Over, Help Desk & Trophy Deals", SortOrder = 4 }
        );

        // ---------- Professional Summary ----------
        modelBuilder.Entity<ProfessionalSummary>().HasData(
            new ProfessionalSummary { Id = 1, Point = "Developed customized, data-centric web applications using ASP.NET MVC, C#, VB, HTML, jQuery, JavaScript, MS SQL, and Oracle SQL.", SortOrder = 1 },
            new ProfessionalSummary { Id = 2, Point = "Strong knowledge of Object-Oriented Programming (OOPs) concepts.", SortOrder = 2 },
            new ProfessionalSummary { Id = 3, Point = "Hands-on experience with ASP.NET Core MVC, Web API, ASP.NET MVC Framework, ASP.NET Web Forms, C#, VB.NET, and SQL Server / PostgreSQL / Oracle SQL.", SortOrder = 3 },
            new ProfessionalSummary { Id = 4, Point = "Skilled in JavaScript, jQuery, AJAX, and Bootstrap.", SortOrder = 4 },
            new ProfessionalSummary { Id = 5, Point = "Able to work independently and collaboratively with minimal supervision.", SortOrder = 5 },
            new ProfessionalSummary { Id = 6, Point = "Effective in team communication, collaborative working, and mentoring.", SortOrder = 6 }
        );

        // ---------- Technical Skills ----------
        modelBuilder.Entity<TechnicalSkill>().HasData(
            new TechnicalSkill { Id = 1, Category = "Programming Languages", Items = "C#, VB.NET, JavaScript, jQuery, AJAX, Web API", SortOrder = 1 },
            new TechnicalSkill { Id = 2, Category = "Web Technologies", Items = "HTML, CSS, JavaScript, Bootstrap", SortOrder = 2 },
            new TechnicalSkill { Id = 3, Category = "Databases", Items = "MS SQL Server, PostgreSQL, Oracle SQL", SortOrder = 3 },
            new TechnicalSkill { Id = 4, Category = "Frameworks", Items = "ASP.NET Core, ASP.NET MVC Core, Web API, ASP.NET Web Forms", SortOrder = 4 },
            new TechnicalSkill { Id = 5, Category = "Tools / IDE", Items = "Visual Studio 2013, 2019, 2022; Toad; Crystal Reports; RDLC", SortOrder = 5 }
        );

        // ---------- Key Projects ----------
        modelBuilder.Entity<KeyProject>().HasData(
            new KeyProject
            {
                Id = 1,
                Title = "ERP Applications (Advertisement, Material, Circulation, HR, Finance)",
                SubTitle = "Refulgencenic Pvt Ltd / Kumudham Publication Pvt Ltd - .NET Full-Stack Developer - Team Size: 3",
                Description = "Tech: ASP.NET, Oracle SQL (Toad), jQuery, AJAX",
                Highlights = "Migrated legacy VB (GRAPES) modules to ASP.NET MVC across Advertisement, Finance, Materials, Circulation, HR|Identified and resolved logical gaps, validation issues, missing functionalities|Fixed production bugs and ensured timely deployment|Coordinated team by assigning tasks, reviewing code, managing workflow|Generated reports using Crystal Reports and RDLC",
                SortOrder = 1
            },
            new KeyProject
            {
                Id = 2,
                Title = "Work Over - Dynamic Form & Task Management System",
                SubTitle = "Dynamic form builder with task assignment and role-based project management",
                Description = "No-code dynamic forms with task assignment, monitoring, and leave application features.",
                Highlights = "Implemented features based on project requirements, built dynamic forms with various field types|Designed and maintained reusable code for both front-end and back-end data flow",
                SortOrder = 2
            },
            new KeyProject
            {
                Id = 3,
                Title = "Trophy Deals & Help Desk (E-commerce Platform)",
                SubTitle = "E-commerce platform for the awards and trophies industry",
                Description = "Seamless online shopping experience for customized awards and trophies.",
                Highlights = "Product showcase with detailed descriptions and prices|Customization via dynamic form options (text areas, drop-downs)|Built CRUD system for product listings and monthly sales reporting",
                SortOrder = 3
            }
        );
    }
}
