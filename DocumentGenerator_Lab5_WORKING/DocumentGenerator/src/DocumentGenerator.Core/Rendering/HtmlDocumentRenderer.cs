using System.Net;
using System.Text;
using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Rendering;

public class HtmlDocumentRenderer : IDocumentRenderer
{
    public string Render(DocumentData data)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<html>");
        sb.AppendLine("<body>");
        sb.AppendLine($"<h1>{WebUtility.HtmlEncode(data.Title)}</h1>");
        sb.AppendLine($"<p><strong>Author:</strong> {WebUtility.HtmlEncode(data.Author)}</p>");
        sb.AppendLine($"<p><strong>Date:</strong> {data.Date:yyyy-MM-dd}</p>");
        sb.AppendLine($"<p><strong>Format:</strong> {WebUtility.HtmlEncode(data.PageFormat)} / {data.Orientation}</p>");

        foreach (var section in data.Sections)
        {
            sb.AppendLine($"<section><p>{WebUtility.HtmlEncode(section)}</p></section>");
        }

        if (data.Footnotes.Count > 0)
        {
            sb.AppendLine("<footer>");
            foreach (var footnote in data.Footnotes)
                sb.AppendLine($"<small>{WebUtility.HtmlEncode(footnote)}</small><br />");
            sb.AppendLine("</footer>");
        }

        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }
}
