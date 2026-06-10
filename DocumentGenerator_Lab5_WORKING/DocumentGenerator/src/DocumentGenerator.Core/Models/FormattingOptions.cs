namespace DocumentGenerator.Core.Models;

public class FormattingOptions
{
    public string PageFormat { get; set; } = "A4";
    public PageOrientation Orientation { get; set; } = PageOrientation.Portrait;
    public string FontName { get; set; } = "Calibri";
    public int MarginMillimeters { get; set; } = 20;

    public FormattingOptions Clone()
    {
        return new FormattingOptions
        {
            PageFormat = PageFormat,
            Orientation = Orientation,
            FontName = FontName,
            MarginMillimeters = MarginMillimeters
        };
    }
}
