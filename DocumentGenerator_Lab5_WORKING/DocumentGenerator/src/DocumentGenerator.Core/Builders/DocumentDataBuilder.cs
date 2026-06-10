using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Builders;

public class DocumentDataBuilder
{
    private readonly DocumentData _data = new()
    {
        Date = DateTime.UtcNow,
        PageFormat = "A4",
        Orientation = PageOrientation.Portrait
    };

    public DocumentDataBuilder WithTitle(string title)
    {
        _data.Title = title;
        return this;
    }

    public DocumentDataBuilder ByAuthor(string author)
    {
        _data.Author = author;
        return this;
    }

    public DocumentDataBuilder OnDate(DateTime date)
    {
        _data.Date = date;
        return this;
    }

    public DocumentDataBuilder WithSection(string section)
    {
        _data.Sections.Add(section);
        return this;
    }

    public DocumentDataBuilder WithPageFormat(string pageFormat)
    {
        _data.PageFormat = pageFormat;
        return this;
    }

    public DocumentDataBuilder InLandscape()
    {
        _data.Orientation = PageOrientation.Landscape;
        return this;
    }

    public DocumentDataBuilder InPortrait()
    {
        _data.Orientation = PageOrientation.Portrait;
        return this;
    }

    public DocumentDataBuilder WithFootnote(string footnote)
    {
        _data.Footnotes.Add(footnote);
        return this;
    }

    public DocumentData Build()
    {
        if (string.IsNullOrWhiteSpace(_data.Title))
            throw new InvalidOperationException("Document title is required.");

        if (string.IsNullOrWhiteSpace(_data.Author))
            throw new InvalidOperationException("Document author is required.");

        if (_data.Sections.Count == 0)
            throw new InvalidOperationException("At least one section is required.");

        return new DocumentData
        {
            Title = _data.Title,
            Author = _data.Author,
            Date = _data.Date,
            Sections = new List<string>(_data.Sections),
            PageFormat = _data.PageFormat,
            Orientation = _data.Orientation,
            Footnotes = new List<string>(_data.Footnotes)
        };
    }
}
