using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    public class AiModule(GeminiService geminiService) : ApplicationCommandModule<ApplicationCommandContext>
    { 
        [SlashCommand("ai", "Saiba sobre a IA")]
        public async Task AiCommand()
        {
            var callback = InteractionCallback.DeferredMessage();
            await RespondAsync(callback);
            var finalPrompt = await geminiService.GeneratePrompt(Context.Channel, Context.User, "User wants to know how your AI works.");
            var response = await geminiService.GenerateResponse(finalPrompt);
            await ModifyResponseAsync(message => message.Content = response);
        }
    }
}