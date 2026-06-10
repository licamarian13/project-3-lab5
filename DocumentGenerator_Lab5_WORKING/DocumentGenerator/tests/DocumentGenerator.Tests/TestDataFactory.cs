using DocumentGenerator.Core.Builders;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Tests;

internal static class TestDataFactory
{
    public static DocumentData CreateDocumentData()
    {
        return new DocumentDataBuilder()
            .WithTitle("Quarterly Results")
            .ByAuthor("Test Author")
            .WithSection("Revenue increased by 12%")
            .WithSection("Operational costs decreased")
            .WithFootnote("Confidential")
            .Build();
    }
}
