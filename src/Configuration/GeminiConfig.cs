using System.Text.Json.Serialization;
using Google.GenAI;
using Google.GenAI.Types;

namespace BotCore.Configuration
{
    public sealed class GeminiConfig
    {
        [JsonPropertyName("Model")]
        public string Model { get; init; } = "gemini-3.5-flash-lite";

        [JsonPropertyName("Temperature")]
        public float Temperature { get; init; } = 0.7f;

        [JsonPropertyName("MessageContextSize")]
        public int MessageContextSize { get; init; } = 10;

        [JsonPropertyName("MaxOutputTokens")]
        public int MaxOutputTokens { get; init; } = 1024;

        [JsonPropertyName("SystemInstruction")]
        public List<string> SystemInstruction { get; init; } = [];

        public GenerateContentConfig GenerateConfig()
        {
            var parts = SystemInstruction
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => new Part{Text = line})
            .ToList();

            return new GenerateContentConfig
            {
                Temperature = Temperature,
                MaxOutputTokens = MaxOutputTokens,
                SystemInstruction = parts.Count > 0 ? new Content { Parts = parts } : null,
                HttpOptions = new HttpOptions
                {
                    RetryOptions = new HttpRetryOptions
                    {
                        Attempts = 3
                    }
                }
            };
            
        }
    }
}