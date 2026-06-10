using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Components;

public class InvoiceHeaderComponent : IDocumentComponent
{
    public string Render(DocumentData data)
    {
        return $"INVOICE HEADER | Fiscal data: RO123456 | Invoice: {data.Title}";
    }
}
