using DocumentGenerator.Core.Factories;
using DocumentGenerator.Core.Services;
using NUnit.Framework;

namespace DocumentGenerator.Tests;

public class AbstractFactoryTests
{
    [Test]
    public void DocumentAssembler_UsesReportHeader_ForReportFactory_AndInvoiceHeader_ForInvoiceFactory()
    {
        var data = TestDataFactory.CreateDocumentData();

        var reportDocument = new DocumentAssembler(new ReportComponentFactory()).Assemble(data);
        var invoiceDocument = new DocumentAssembler(new InvoiceComponentFactory()).Assemble(data);

        Assert.Multiple(() =>
        {
            Assert.That(reportDocument, Does.Contain("REPORT HEADER"));
            Assert.That(invoiceDocument, Does.Contain("INVOICE HEADER"));
            Assert.That(reportDocument, Does.Not.Contain("INVOICE HEADER"));
            Assert.That(invoiceDocument, Does.Not.Contain("REPORT HEADER"));
        });
    }
}
