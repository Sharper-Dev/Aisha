using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Configuration;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    public class AiModule(GeminiService geminiService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        
        [SlashCommand("ai", "Converse com a IA")]
        public async Task AiCommand(string prompt)
        {
            var callback = InteractionCallback.DeferredMessage();
            await RespondAsync(callback);
            var finalPrompt = await geminiService.GeneratePrompt(Context.Channel, Context.User, prompt);
            var response = await geminiService.GenerateResponse(finalPrompt);
            await ModifyResponseAsync(message => message.Content = response);
        }
    }
}