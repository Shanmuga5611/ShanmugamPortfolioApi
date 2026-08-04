namespace PortfolioApi.Models;

public class TechnicalSkill
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;   // e.g. "Programming Languages"
    public string Items { get; set; } = string.Empty;       // e.g. "C#, VB.NET, JavaScript"
    public int SortOrder { get; set; }
}
