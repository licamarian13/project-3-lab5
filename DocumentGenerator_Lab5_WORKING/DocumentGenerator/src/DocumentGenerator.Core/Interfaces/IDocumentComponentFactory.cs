namespace DocumentGenerator.Core.Interfaces;

public interface IDocumentComponentFactory
{
    IDocumentComponent CreateHeader();
    IDocumentComponent CreateSection();
    IDocumentComponent CreateFooter();
}
