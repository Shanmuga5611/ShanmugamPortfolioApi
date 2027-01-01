using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly PortfolioDbContext _db;
    private readonly ResumePdfService _resumePdf;

    public PortfolioController(PortfolioDbContext db, ResumePdfService resumePdf)
    {
        _db = db;
        _resumePdf = resumePdf;
    }

    // GET api/portfolio  -> everything in one call (used by React home page)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = new
        {
            experienceTitle = await _db.PortfolioSettings
                .Where(x => x.Id == 1)
                .Select(x => x.ExperienceTitle)
                .FirstOrDefaultAsync() ?? "3 Years 5 Months (TOTAL: 4 ROLES)",
            summary = await _db.ProfessionalSummaries.OrderBy(x => x.SortOrder).ToListAsync(),
            experience = await _db.WorkExperiences.OrderBy(x => x.SortOrder).ToListAsync(),
            skills = await _db.TechnicalSkills.OrderBy(x => x.SortOrder).ToListAsync(),
            projects = await _db.KeyProjects.OrderBy(x => x.SortOrder)
                .Select(p => new
                {
                    p.Id,
                    p.Title,
                    p.SubTitle,
                    p.Description,
                    Highlights = p.Highlights.Split('|', StringSplitOptions.RemoveEmptyEntries)
                }).ToListAsync()
        };

        return Ok(result);
    }

    [HttpGet("experience")]
    public async Task<IActionResult> GetExperience() =>
        Ok(await _db.WorkExperiences.OrderBy(x => x.SortOrder).ToListAsync());

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary() =>
        Ok(await _db.ProfessionalSummaries.OrderBy(x => x.SortOrder).ToListAsync());

    [HttpGet("skills")]
    public async Task<IActionResult> GetSkills() =>
        Ok(await _db.TechnicalSkills.OrderBy(x => x.SortOrder).ToListAsync());

    [HttpGet("projects")]
    public async Task<IActionResult> GetProjects() =>
        Ok(await _db.KeyProjects.OrderBy(x => x.SortOrder).ToListAsync());

    // GET api/portfolio/resume -> builds the PDF live from current DB content (no static file)
    [HttpGet("resume")]
    public async Task<IActionResult> DownloadResume()
    {
        var pdfBytes = await _resumePdf.GenerateAsync();
        return File(pdfBytes, "application/pdf", "Shanmuganathan_K_Resume.pdf");
    }
}
