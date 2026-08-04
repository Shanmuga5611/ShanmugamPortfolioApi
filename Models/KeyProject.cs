namespace PortfolioApi.Models;

public class KeyProject
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string SubTitle { get; set; } = string.Empty;   // company / tech line
    public string Description { get; set; } = string.Empty;
    public string Highlights { get; set; } = string.Empty; // bullet points joined by "|"
    public int SortOrder { get; set; }
}
