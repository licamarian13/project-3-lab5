using DocumentGenerator.Core.Builders;
using NUnit.Framework;

namespace DocumentGenerator.Tests;

public class BuilderTests
{
    [Test]
    public void Build_ThrowsInvalidOperationException_WhenTitleIsMissing()
    {
        var builder = new DocumentDataBuilder()
            .ByAuthor("Test Author")
            .WithSection("Content");

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Test]
    public void Build_ThrowsInvalidOperationException_WhenAuthorIsMissing()
    {
        var builder = new DocumentDataBuilder()
            .WithTitle("Title")
            .WithSection("Content");

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Test]
    public void Build_ThrowsInvalidOperationException_WhenSectionsAreMissing()
    {
        var builder = new DocumentDataBuilder()
            .WithTitle("Title")
            .ByAuthor("Author");

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }
}
