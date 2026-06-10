using DocumentGenerator.Core.Exporters;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Services;

public class DocumentExportService
{
    private readonly DocumentExporter _exporter;

    public DocumentExportService(DocumentExporter exporter)
    {
        _exporter = exporter;
    }

    public string Export(DocumentData data)
    {
        return _exporter.Export(data);
    }
}
