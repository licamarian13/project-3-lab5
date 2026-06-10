using DocumentGenerator.Core.Models;
using DocumentGenerator.Core.Prototype;
using NUnit.Framework;

namespace DocumentGenerator.Tests;

public class PrototypeTests
{
    [Test]
    public void TwoClonesFromSamePrototype_AreIndependentObjects()
    {
        var registry = CreateRegistry();

        var firstClone = registry.GetClone("report");
        var secondClone = registry.GetClone("report");

        firstClone.PredefinedSections.Add("New section");
        firstClone.Formatting.FontName = "Arial";
        firstClone.Formatting.MarginMillimeters = 5;

        Assert.Multiple(() =>
        {
            Assert.That(secondClone.PredefinedSections, Does.Not.Contain("New section"));
            Assert.That(secondClone.Formatting.FontName, Is.EqualTo("Calibri"));
            Assert.That(secondClone.Formatting.MarginMillimeters, Is.EqualTo(20));
            Assert.That(firstClone, Is.Not.SameAs(secondClone));
            Assert.That(firstClone.PredefinedSections, Is.Not.SameAs(secondClone.PredefinedSections));
            Assert.That(firstClone.Formatting, Is.Not.SameAs(secondClone.Formatting));
        });
    }

    [Test]
    public void ModifyingClone_DoesNotAffectOriginalPrototypeStoredInRegistry()
    {
        var registry = CreateRegistry();

        var clone = registry.GetClone("report");
        clone.PredefinedSections.Clear();
        clone.Formatting.FontName = "Times New Roman";

        var freshClone = registry.GetClone("report");

        Assert.Multiple(() =>
        {
            Assert.That(freshClone.PredefinedSections, Has.Count.EqualTo(2));
            Assert.That(freshClone.Formatting.FontName, Is.EqualTo("Calibri"));
        });
    }

    private static TemplateRegistry CreateRegistry()
    {
        var registry = new TemplateRegistry();
        registry.Register("report", new DocumentTemplate
        {
            DefaultTitle = "Default Report",
            PredefinedSections = new List<string> { "Summary", "Details" },
            Formatting = new FormattingOptions
            {
                PageFormat = "A4",
                Orientation = PageOrientation.Portrait,
                FontName = "Calibri",
                MarginMillimeters = 20
            }
        });
        return registry;
    }
}
