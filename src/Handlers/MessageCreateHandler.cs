using Microsoft.Extensions.Logging;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Rest;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Handlers
{
    public class MessageCreateHandler(GatewayClient client, GeminiService geminiService) : IMessageCreateGatewayHandler
    {
        public async ValueTask HandleAsync(Message message)
        {
            if (message.Author.IsBot) return;

            string thisBotMention = "<@" + client.Cache.User?.Id + ">";
            if (message.Content.Contains(thisBotMention))
            {
                var channel = message.Channel ?? null;
                if (channel == null) return;
                await channel.TriggerTypingAsync();
                var prompt = await geminiService.GeneratePrompt(channel, message.Author, message.Content);
                await channel.SendMessageAsync(await geminiService.GenerateResponse(prompt));
            }
            return;
        }
    }
}