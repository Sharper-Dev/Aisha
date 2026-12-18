using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    public class AiModule(GeminiService geminiService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        [SlashCommand("ai", "Pergunte para IA")]
        public async Task Ask(string question)
        {
            var callback = InteractionCallback.DeferredMessage();
            await RespondAsync(callback);
            
            var response = await geminiService.GenerateResponse(question);
            await ModifyResponseAsync(message => message.Content = response);
        }
    }
}