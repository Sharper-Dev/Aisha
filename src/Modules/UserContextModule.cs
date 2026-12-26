using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using BotCore.Services;

namespace BotCore.Modules
{
    public class UserContextModule(UserInfoService userInfoService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        [UserCommand("Get user info")]
        public async Task ContextUserInfo(User user)
        {
            var embed = await userInfoService.GetUserInfoEmbed(user, Context);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed],
                Flags = MessageFlags.Ephemeral
            }));
        }
        [UserCommand("Get user avatar")]
        public async Task ContextUserAvatar(User user)
        {
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{user.GetAvatarUrl()}",
                Flags = MessageFlags.Ephemeral
            }));
        }
        [UserCommand("Send currency")]
        public async Task ContextSendStars(User user)
        {
            if (user.IsBot)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"Não é permitido enviar moedas a bots.",
                    Flags = MessageFlags.Ephemeral
                }));
                return;
            }
            await RespondAsync(InteractionCallback.Modal(
                new ModalProperties($"send_currency:{user.Id}", $"Enviar moedas para {user.GlobalName ?? user.Username}")
                {
                    new LabelProperties("Amount", new TextInputProperties("amount", TextInputStyle.Short)
                        {
                            MinLength = 1,
                            MaxLength = 10,
                            Required = true,
                            Placeholder = "Ex: 50",
                        }),
                }
            ));
        }
        
    }
}