namespace DocumentGenerator.Core.Models;

public class DocumentTemplate
{
    public string DefaultTitle { get; set; } = string.Empty;
    public List<string> PredefinedSections { get; set; } = new();
    public FormattingOptions Formatting { get; set; } = new();

    public DocumentTemplate DeepClone()
    {
        return new DocumentTemplate
        {
            DefaultTitle = DefaultTitle,
            PredefinedSections = new List<string>(PredefinedSections),
            Formatting = Formatting.Clone()
        };
    }
}
