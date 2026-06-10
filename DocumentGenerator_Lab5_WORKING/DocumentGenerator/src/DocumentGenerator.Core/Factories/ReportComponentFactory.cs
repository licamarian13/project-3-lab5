using DocumentGenerator.Core.Components;
using DocumentGenerator.Core.Interfaces;

namespace DocumentGenerator.Core.Factories;

public class ReportComponentFactory : IDocumentComponentFactory
{
    public IDocumentComponent CreateHeader() => new ReportHeaderComponent();
    public IDocumentComponent CreateSection() => new ReportSectionComponent();
    public IDocumentComponent CreateFooter() => new ReportFooterComponent();
}
