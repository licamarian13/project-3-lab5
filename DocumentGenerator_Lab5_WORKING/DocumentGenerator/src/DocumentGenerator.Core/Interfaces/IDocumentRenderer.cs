using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Interfaces;

public interface IDocumentRenderer
{
    string Render(DocumentData data);
}
