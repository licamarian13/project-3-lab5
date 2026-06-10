using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Components;

public class InvoiceFooterComponent : IDocumentComponent
{
    public string Render(DocumentData data)
    {
        var total = data.Sections.Select((_, index) => 100 * (index + 1)).Sum();
        return $"INVOICE FOOTER | Total: {total} RON";
    }
}
