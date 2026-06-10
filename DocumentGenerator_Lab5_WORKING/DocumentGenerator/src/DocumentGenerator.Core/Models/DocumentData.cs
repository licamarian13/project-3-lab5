namespace DocumentGenerator.Core.Models;

public class DocumentData
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public List<string> Sections { get; set; } = new();
    public string PageFormat { get; set; } = "A4";
    public PageOrientation Orientation { get; set; } = PageOrientation.Portrait;
    public List<string> Footnotes { get; set; } = new();
}
