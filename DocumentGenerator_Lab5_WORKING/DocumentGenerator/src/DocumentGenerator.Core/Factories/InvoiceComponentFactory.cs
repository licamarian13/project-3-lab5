using DocumentGenerator.Core.Components;
using DocumentGenerator.Core.Interfaces;

namespace DocumentGenerator.Core.Factories;

public class InvoiceComponentFactory : IDocumentComponentFactory
{
    public IDocumentComponent CreateHeader() => new InvoiceHeaderComponent();
    public IDocumentComponent CreateSection() => new InvoiceSectionComponent();
    public IDocumentComponent CreateFooter() => new InvoiceFooterComponent();
}
