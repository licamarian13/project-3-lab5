using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Rendering;

namespace DocumentGenerator.Core.Exporters;

public class HtmlDocumentExporter : DocumentExporter
{
    protected override IDocumentRenderer CreateRenderer()
    {
        return new HtmlDocumentRenderer();
    }
}
