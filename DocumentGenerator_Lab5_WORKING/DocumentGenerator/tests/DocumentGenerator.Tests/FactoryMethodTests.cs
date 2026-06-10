using DocumentGenerator.Core.Exporters;
using NUnit.Framework;

namespace DocumentGenerator.Tests;

public class FactoryMethodTests
{
    [Test]
    public void HtmlAndPlainTextExporters_ProduceDifferentOutput_ForSameData()
    {
        var data = TestDataFactory.CreateDocumentData();

        var html = new HtmlDocumentExporter().Export(data);
        var plainText = new PlainTextDocumentExporter().Export(data);

        Assert.Multiple(() =>
        {
            Assert.That(html, Does.Contain("<html>"));
            Assert.That(plainText, Does.Not.Contain("<html>"));
            Assert.That(html, Is.Not.EqualTo(plainText));
        });
    }
}
