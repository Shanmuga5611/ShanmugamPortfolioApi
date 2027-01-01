using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly PortfolioDbContext _db;

    public PortfolioController(PortfolioDbContext db)
    {
        _db = db;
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

    // GET api/portfolio/resume -> streams the static resume PDF for download
    [HttpGet("resume")]
    public IActionResult DownloadResume()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resume", "Shanmuganathan_K_Resume.pdf");
        if (!System.IO.File.Exists(path))
            return NotFound("Resume file not found on server.");

        var stream = System.IO.File.OpenRead(path);
        return File(stream, "application/pdf", "Shanmuganathan_K_Resume.pdf");
    }
}
