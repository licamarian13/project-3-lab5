using System.Text.Json;
using DocumentGenerator.Core.Models;

namespace DocumentGenerator.Core.Configuration;

public sealed class AppConfiguration
{
    private static readonly Lazy<AppConfiguration> LazyInstance = new(LoadConfiguration);

    public static AppConfiguration Instance => LazyInstance.Value;

    public string OutputDirectory { get; private set; } = "output";
    public DocumentFormat DefaultFormat { get; private set; } = DocumentFormat.PlainText;
    public string DefaultAuthor { get; private set; } = "System";

    private AppConfiguration()
    {
    }

    private static AppConfiguration LoadConfiguration()
    {
        var config = new AppConfiguration();
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        if (!File.Exists(path))
            path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");

        if (!File.Exists(path))
            return config;

        var json = File.ReadAllText(path);
        var dto = JsonSerializer.Deserialize<AppConfigurationDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (dto is null)
            return config;

        if (!string.IsNullOrWhiteSpace(dto.OutputDirectory))
            config.OutputDirectory = dto.OutputDirectory;

        if (!string.IsNullOrWhiteSpace(dto.DefaultAuthor))
            config.DefaultAuthor = dto.DefaultAuthor;

        if (Enum.TryParse<DocumentFormat>(dto.DefaultFormat, ignoreCase: true, out var format))
            config.DefaultFormat = format;

        return config;
    }

    private class AppConfigurationDto
    {
        public string? OutputDirectory { get; set; }
        public string? DefaultFormat { get; set; }
        public string? DefaultAuthor { get; set; }
    }
}
