using Google.GenAI;

namespace PurpleKirbyBot.Services
{
    public class GeminiService(Client client)
    {
        public async Task<string> GenerateResponse(string prompt)
        {
            try
            {
                var response = await client.Models.GenerateContentAsync(
                    model: "gemini-3.5-flash-lite",
                    contents: prompt
                );
                return response.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text ?? "Erro.";

            }
            catch (Exception e)
            {
                return $"Erro: {e.Message}";
            }
        }
    }
}