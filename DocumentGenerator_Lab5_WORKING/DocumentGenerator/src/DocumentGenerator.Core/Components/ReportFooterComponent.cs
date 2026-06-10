using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Components;

public class ReportFooterComponent : IDocumentComponent
{
    public string Render(DocumentData data)
    {
        return $"REPORT FOOTER | Signature: {data.Author}";
    }
}
