using System.Text.Json;

namespace PurpleKirbyBot.Configuration
{
    public static class GeminiConfigLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public static GeminiConfig Load(string? basePath = null)
        {
            var rootPath = string.IsNullOrWhiteSpace(basePath)
                ? AppContext.BaseDirectory
                : basePath;

            var localPath = Path.Combine(rootPath, "gemini-config.json");
            var examplePath = Path.Combine(rootPath, "gemini-config.example.json");

            var targetPath = File.Exists(localPath) ? localPath : examplePath;

            if (!File.Exists(targetPath))
            {
                throw new FileNotFoundException(
                    $"No configuration file found in '{rootPath}'. " +
                    "Expected 'gemini-config.json' or 'gemini-config.example.json'.");
            }

            var json = File.ReadAllText(targetPath);

            var config = JsonSerializer.Deserialize<GeminiConfig>(json, JsonOptions)
                ?? throw new InvalidOperationException($"Failed to deserialize '{targetPath}'.");

            return config;
        }
    }
}