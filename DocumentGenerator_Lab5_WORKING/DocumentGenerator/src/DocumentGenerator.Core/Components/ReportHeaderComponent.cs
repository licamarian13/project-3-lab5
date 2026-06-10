using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Components;

public class ReportHeaderComponent : IDocumentComponent
{
    public string Render(DocumentData data)
    {
        return $"REPORT HEADER | Logo: ACME | Report No: RPT-{data.Date:yyyyMMdd} | {data.Title}";
    }
}
