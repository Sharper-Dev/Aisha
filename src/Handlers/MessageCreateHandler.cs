using Microsoft.Extensions.Logging;
using NetCord;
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
            var isReplyToBot = message.ReferencedMessage?.Author.Id == client.Cache.User?.Id;
            
            if (message.Content.Contains(thisBotMention) || isReplyToBot)
            {
                var channel = message.Channel ?? null;
                if (channel == null) return;
                await channel.TriggerTypingAsync();
                var filteredContent = message.Content.Replace(thisBotMention, "Purple Kirby");
                string repliedMessage = message.ReferencedMessage?.Content ?? "";

                string initialPrompt = "";
                if (repliedMessage != "")
                {
                    initialPrompt += $"USER REPLIED: {repliedMessage}\n\nWITH THE FOLLOWING CONTENT:\n\n";
                }
                initialPrompt += filteredContent;
                var prompt = await geminiService.GeneratePrompt(channel, message.Author, initialPrompt);
                await channel.SendMessageAsync(new MessageProperties
                {
                    Content = await geminiService.GenerateResponse(prompt),
                    MessageReference = MessageReferenceProperties.Reply(message.Id, false)
                });
            }
            return;
        }
    }
}