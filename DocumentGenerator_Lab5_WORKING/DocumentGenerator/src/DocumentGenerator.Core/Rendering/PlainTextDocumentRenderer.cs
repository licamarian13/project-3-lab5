using System.Text;
using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Rendering;

public class PlainTextDocumentRenderer : IDocumentRenderer
{
    public string Render(DocumentData data)
    {
        var sb = new StringBuilder();
        sb.AppendLine(data.Title.ToUpperInvariant());
        sb.AppendLine($"Author: {data.Author}");
        sb.AppendLine($"Date: {data.Date:yyyy-MM-dd}");
        sb.AppendLine($"Format: {data.PageFormat} / {data.Orientation}");
        sb.AppendLine(new string('-', 40));

        foreach (var section in data.Sections)
        {
            sb.AppendLine(section);
            sb.AppendLine();
        }

        if (data.Footnotes.Count > 0)
        {
            sb.AppendLine("Footnotes:");
            foreach (var footnote in data.Footnotes)
                sb.AppendLine($"- {footnote}");
        }

        return sb.ToString();
    }
}
