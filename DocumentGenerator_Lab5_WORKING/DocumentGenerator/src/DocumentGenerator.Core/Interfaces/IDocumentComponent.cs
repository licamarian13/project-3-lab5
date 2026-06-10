using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Interfaces;

public interface IDocumentComponent
{
    string Render(DocumentData data);
}
