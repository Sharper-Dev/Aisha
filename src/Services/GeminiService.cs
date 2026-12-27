using Microsoft.Extensions.Logging;
using Google.GenAI;
using NetCord;
using NetCord.Rest;
using BotCore.Configuration;

namespace BotCore.Services
{
    public class GeminiService(Client client, GeminiConfig config, ILogger<GeminiService> logger)
    {
        public async Task<string> GenerateResponse(string prompt)
        {
            int attempts = 0;
            while (attempts < 3)
            {
                try
                {
                    var response = await client.Models.GenerateContentAsync(
                        model: config.Model,
                        contents: prompt,
                        config: config.GenerateConfig()
                    );
                    var candidate = response.Candidates?.FirstOrDefault();
                    var finishReason = candidate?.FinishReason;

                    var partsText = candidate?.Content?.Parts?
                        .Where(p => !string.IsNullOrWhiteSpace(p.Text))
                        .Select(p => p.Text);

                    var text = partsText is null ? null : string.Concat(partsText);
                    return text ?? "null";
                }
                catch (Exception e)
                {
                    attempts++;
                    logger.LogWarning(e, "Error generating Gemini content on attempt {Attempt}: {Message}", attempts, e.Message);
                    await Task.Delay(1000);
                }
            }
            return "null";
        }

        public async Task<string> GeneratePrompt(TextChannel channel, User author, string prompt)
        {
            var pagination = new PaginationProperties<ulong>()
            { 
                BatchSize = config.MessageContextSize
            };

            var previousMessages = new List<RestMessage>();
            await foreach (var msg in channel.GetMessagesAsync(pagination))
            {
                previousMessages.Add(msg);
                if (previousMessages.Count >= config.MessageContextSize) break;
            }
            previousMessages.Reverse();
            var historyLines = previousMessages
                .Where(m => !string.IsNullOrWhiteSpace(m.Content))
                .Select(m =>
                {
                    var guildUser = m.Author as GuildUser;
                    var nickname = guildUser?.Nickname;
            
                    var displayName = !string.IsNullOrWhiteSpace(nickname)
                        ? nickname
                        : m.Author.GlobalName;
            
                    var authorLabel = !string.IsNullOrWhiteSpace(displayName) &&
                                      !string.Equals(displayName, m.Author.Username, StringComparison.OrdinalIgnoreCase)
                        ? $"{displayName} ({m.Author.Username})"
                        : m.Author.Username;
            
                    return $"{authorLabel}: {m.Content}";
                });
            string context = string.Join("\n", historyLines);
            var finalPrompt =
                "CHANNEL MESSAGES CONTEXT:\n" + context + "\n\n" +
                "END CONTEXT\n\n" +
                "USER GLOBAL NAME: " + author.GlobalName + "\n" +
                "USERNAME: " + author.Username + "\n\n" +
                "USER PROMPT:\n" + prompt;
            return finalPrompt;
        }
    }
}