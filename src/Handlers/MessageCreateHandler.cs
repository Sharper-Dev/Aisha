using Microsoft.Extensions.Logging;
using NetCord;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Rest;
using BotCore.Services;

namespace BotCore.Handlers
{
    public class MessageCreateHandler(GatewayClient client, GeminiService geminiService) : IMessageCreateGatewayHandler
    {
        public async ValueTask HandleAsync(Message message)
        {
            if (message.Author.IsBot) return;
            var botUser = client.Cache.User;
            if (botUser is null) return;
            
            string thisBotMention = "<@" + botUser.Id + ">";
            var isReplyToBot = message.ReferencedMessage?.Author.Id == botUser.Id;
            
            if (message.Content.Contains(thisBotMention) || isReplyToBot)
            {
                var channel = message.Channel;
                if (channel == null) return;
                
                await channel.TriggerTypingAsync();
                var filteredContent = message.Content.Replace(thisBotMention, botUser.GlobalName);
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