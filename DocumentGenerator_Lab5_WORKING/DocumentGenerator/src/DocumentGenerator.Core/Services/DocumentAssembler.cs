using System.Text;
using DocumentGenerator.Core.Interfaces;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Services;

public class DocumentAssembler
{
    private readonly IDocumentComponentFactory _factory;

    public DocumentAssembler(IDocumentComponentFactory factory)
    {
        _factory = factory;
    }

    public string Assemble(DocumentData data)
    {
        var header = _factory.CreateHeader();
        var section = _factory.CreateSection();
        var footer = _factory.CreateFooter();

        var sb = new StringBuilder();
        sb.AppendLine(header.Render(data));
        sb.AppendLine(section.Render(data));
        sb.AppendLine(footer.Render(data));
        return sb.ToString();
    }
}
