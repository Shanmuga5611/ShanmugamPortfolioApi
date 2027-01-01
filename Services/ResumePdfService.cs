using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PortfolioApi.Services;

public class ResumePdfService
{
    private const string Purple = "#A827B8";
    private const string DarkText = "#20234B";
    private const string MutedText = "#59617F";
    private readonly PortfolioDbContext _db;

    public ResumePdfService(PortfolioDbContext db)
    {
        _db = db;
    }

    public async Task<byte[]> GenerateAsync(CancellationToken cancellationToken = default)
    {
        var setting = await _db.PortfolioSettings.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == 1, cancellationToken);
        var experience = await _db.WorkExperiences.AsNoTracking()
            .OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);
        var summary = await _db.ProfessionalSummaries.AsNoTracking()
            .OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);
        var skills = await _db.TechnicalSkills.AsNoTracking()
            .OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);
        var projects = await _db.KeyProjects.AsNoTracking()
            .OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);

        var experienceTitle = setting?.ExperienceTitle ?? "3 Years 5 Months (TOTAL: 4 ROLES)";

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(38);
                page.MarginVertical(30);
                page.DefaultTextStyle(style => style.FontSize(9).FontColor(DarkText));

                page.Header().Column(header =>
                {
                    header.Item().AlignCenter().Text("SHANMUGANATHAN K")
                        .FontSize(21).Bold().FontColor(Purple);
                    header.Item().PaddingTop(5).AlignCenter().Text(
                            "shanmugak5611@gmail.com  |  +91 9791941687  |  Chennai, India")
                        .FontSize(9).FontColor(MutedText);
                    header.Item().PaddingTop(12).LineHorizontal(1.2f).LineColor(Purple);
                });

                page.Content().PaddingTop(10).Column(content =>
                {
                    content.Spacing(7);

                    AddSectionTitle(content, "CAREER OBJECTIVE");
                    content.Item().Text(
                        "Motivated .NET Developer seeking a challenging role to apply strong problem-solving skills and technical expertise, contribute effectively as part of a team, and support the growth and success of the organization. Worked as a Freelance Frontend Developer (2014-2022), building responsive web interfaces using HTML, Bootstrap, and JavaScript.")
                        .FontSize(9);

                    AddSectionTitle(content, $"WORK EXPERIENCE {experienceTitle}");
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.05f);
                            columns.RelativeColumn(0.72f);
                            columns.RelativeColumn(1.35f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCell).Text("Company");
                            header.Cell().Element(HeaderCell).Text("Duration");
                            header.Cell().Element(HeaderCell).Text("Role / Project");
                        });

                        foreach (var job in experience)
                        {
                            table.Cell().Element(BodyCell).Text(job.Company);
                            table.Cell().Element(BodyCell).Text(job.Duration);
                            table.Cell().Element(BodyCell).Text(job.Role);
                        }
                    });

                    AddSectionTitle(content, "PROFESSIONAL SUMMARY");
                    foreach (var item in summary)
                        AddBullet(content, item.Point);

                    AddSectionTitle(content, "TECHNICAL SKILLS");
                    foreach (var skill in skills)
                    {
                        content.Item().Row(row =>
                        {
                            row.ConstantItem(130).Text(skill.Category).SemiBold();
                            row.RelativeItem().Text(skill.Items);
                        });
                    }

                    AddSectionTitle(content, "KEY PROJECTS");
                    foreach (var project in projects)
                    {
                        content.Item().PaddingTop(2).Column(projectColumn =>
                        {
                            projectColumn.Item().Text(project.Title).SemiBold().FontColor(DarkText);
                            if (!string.IsNullOrWhiteSpace(project.SubTitle))
                                projectColumn.Item().Text(project.SubTitle).FontSize(8).FontColor(MutedText);
                            if (!string.IsNullOrWhiteSpace(project.Description))
                                projectColumn.Item().Text(project.Description);

                            foreach (var highlight in project.Highlights.Split('|', StringSplitOptions.RemoveEmptyEntries))
                                AddBullet(projectColumn, highlight.Trim());
                        });
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Shanmuganathan K  •  Page ").FontSize(8).FontColor(MutedText);
                    text.CurrentPageNumber().FontSize(8).FontColor(MutedText);
                    text.Span(" of ").FontSize(8).FontColor(MutedText);
                    text.TotalPages().FontSize(8).FontColor(MutedText);
                });
            });
        }).GeneratePdf();
    }

    private static void AddSectionTitle(ColumnDescriptor column, string title)
    {
        column.Item().PaddingTop(3).Text(title).FontSize(10).Bold().FontColor(Purple);
    }

    private static void AddBullet(ColumnDescriptor column, string text)
    {
        column.Item().Row(row =>
        {
            row.ConstantItem(10).Text("•").FontColor(Purple);
            row.RelativeItem().Text(text).FontSize(8.5f);
        });
    }

    private static IContainer HeaderCell(IContainer container) =>
        container.Background(Purple).PaddingVertical(5).PaddingHorizontal(4)
            .DefaultTextStyle(style => style.FontSize(8).Bold().FontColor(Colors.White));

    private static IContainer BodyCell(IContainer container) =>
        container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
            .PaddingVertical(5).PaddingHorizontal(4);
}
