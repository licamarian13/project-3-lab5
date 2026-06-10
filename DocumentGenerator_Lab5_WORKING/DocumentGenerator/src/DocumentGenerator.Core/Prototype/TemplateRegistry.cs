using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Prototype;

public class TemplateRegistry
{
    private readonly Dictionary<string, DocumentTemplate> _templates = new(StringComparer.OrdinalIgnoreCase);

    public void Register(string key, DocumentTemplate prototype)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Template key is required.", nameof(key));

        _templates[key] = prototype.DeepClone();
    }

    public DocumentTemplate GetClone(string key)
    {
        if (!_templates.TryGetValue(key, out var prototype))
            throw new KeyNotFoundException($"Template '{key}' was not found.");

        return prototype.DeepClone();
    }
}
