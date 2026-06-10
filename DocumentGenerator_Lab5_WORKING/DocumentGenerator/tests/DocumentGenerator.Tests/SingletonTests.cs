using DocumentGenerator.Core.Configuration;
using NUnit.Framework;

namespace DocumentGenerator.Tests;

public class SingletonTests
{
    [Test]
    public void Instance_ReturnsSameObject_EachTime()
    {
        var first = AppConfiguration.Instance;
        var second = AppConfiguration.Instance;

        Assert.That(first, Is.SameAs(second));
    }
}
