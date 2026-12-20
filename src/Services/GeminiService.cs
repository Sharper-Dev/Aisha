using Google.GenAI;
using Google.GenAI.Types;
using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Configuration;

namespace PurpleKirbyBot.Services
{
    public class GeminiService(Client client, GeminiConfig config)
    {
        public async Task<string> GenerateResponse(string prompt)
        {
            try
            {
                var response = await client.Models.GenerateContentAsync(
                    model: config.Model,
                    contents: prompt,
                    config: config.GenerateConfig()
                );
                return response.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text ?? "Erro.";

            }
            catch (Exception e)
            {
                return $"Erro: {e.Message}";
            }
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
            var historyLines = previousMessages.Where(m => !string.IsNullOrWhiteSpace(m.Content))
            .Select(m => $"{m.Author.Username}: {m.Content}");
            string context = string.Join("\n", historyLines);
            var finalPrompt =
                "CHANNEL MESSAGES CONTEXT:\n" + context + "\n\n" +
                "END CONTEXT\n\n" +
                "USER GLOBAL NAME: " + author.GlobalName + "\n" +
                "USERNAME: " + author.Username + "\n\n" +
                "USER PROMPT:\n" + prompt;
            
            Console.WriteLine(finalPrompt);
            return finalPrompt;
        }
    }
}