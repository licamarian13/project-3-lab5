using System.Text;
using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Components;

public class ReportSectionComponent : IDocumentComponent
{
    public string Render(DocumentData data)
    {
        var sb = new StringBuilder();
        sb.AppendLine("REPORT DATA TABLE");
        sb.AppendLine("| No | Content |");
        for (var i = 0; i < data.Sections.Count; i++)
            sb.AppendLine($"| {i + 1} | {data.Sections[i]} |");
        return sb.ToString();
    }
}
