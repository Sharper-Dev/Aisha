using System.Text.Json;

namespace BotCore.Services
{
    public sealed class MessageLocalizationService
    {
        private readonly Dictionary<string, JsonElement> _roots = new(StringComparer.OrdinalIgnoreCase);

        public MessageLocalizationService(string directory)
        {   
            if (!Directory.Exists(directory)) return;
            
            foreach (var file in Directory.GetFiles(directory, "*.json"))
            {
                var locale = Path.GetFileNameWithoutExtension(file);
                using var stream = File.OpenRead(file);
                using var doc = JsonDocument.Parse(stream);
                _roots[locale] = doc.RootElement.Clone();
            }
        }
        
        public string Get(string? locale, string path, string fallbackLocale = "en-US")
        {
            foreach (var candidate in Candidates(locale, fallbackLocale))
            {
                if (_roots.TryGetValue(candidate, out var root) && TryGetString(root, path, out var value))
                    return value;
            }
            return path;
        }

        public string Format(string? locale, string path, IReadOnlyDictionary<string, object?> tokens, string fallbackLocale = "en-US")
        {
            var template = Get(locale, path, fallbackLocale);
            foreach (var (key, val) in tokens)
                template = template.Replace($"{{{key}}}", val?.ToString() ?? string.Empty, StringComparison.Ordinal);

            return template;
        }

        private static IEnumerable<string> Candidates(string? locale, string fallback)
        {
            if (!string.IsNullOrWhiteSpace(locale))
            {
                yield return locale;
                var dash = locale.IndexOf('-');
                if (dash > 0)
                    yield return locale[..dash];
            }
            yield return fallback;
        }

        private static bool TryGetString(JsonElement root, string path, out string value)
        {
            var current = root;
            foreach (var part in path.Split('.', StringSplitOptions.RemoveEmptyEntries))
            {
                if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(part, out current))
                {
                    value = string.Empty;
                    return false;
                }
            }

            if (current.ValueKind == JsonValueKind.String && current.GetString() is { } s)
            {
                value = s;
                return true;
            }

            value = string.Empty;
            return false;
        }
    }
}
