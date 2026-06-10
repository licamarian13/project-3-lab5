using System.Text;
using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Components;

public class InvoiceSectionComponent : IDocumentComponent
{
    public string Render(DocumentData data)
    {
        var sb = new StringBuilder();
        sb.AppendLine("INVOICE LINES");
        for (var i = 0; i < data.Sections.Count; i++)
            sb.AppendLine($"Line {i + 1}: {data.Sections[i]} - {100 * (i + 1)} RON");
        return sb.ToString();
    }
}
