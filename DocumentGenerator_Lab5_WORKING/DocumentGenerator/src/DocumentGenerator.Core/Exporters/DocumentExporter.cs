using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Exporters;

public abstract class DocumentExporter
{
    protected abstract IDocumentRenderer CreateRenderer();

    public string Export(DocumentData data)
    {
        var renderer = CreateRenderer();
        return renderer.Render(data);
    }
}
