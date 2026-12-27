using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using BotCore.Services;

namespace BotCore.Modules
{
    public class UserContextModule(UserInfoService userInfoService, MessageLocalizationService messages) : ApplicationCommandModule<ApplicationCommandContext>
    {
        [UserCommand("user info")]
        public async Task ContextUserInfo(User user)
        {
            var embed = await userInfoService.GetUserInfoEmbed(user, Context);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed],
                Flags = MessageFlags.Ephemeral
            }));
        }
        [UserCommand("user avatar")]
        public async Task ContextUserAvatar(User user)
        {
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{user.GetAvatarUrl()}",
                Flags = MessageFlags.Ephemeral
            }));
        }
        [UserCommand("currency send")]
        public async Task ContextSendCurrency(User user)
        {
            if (user.IsBot)
            {
                var message = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.error_bot_receiver");
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = message,
                    Flags = MessageFlags.Ephemeral
                }));
                return;
            }
            var modalTitle = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.modal_title",
                new Dictionary<string, object?>
                {
                    ["receiverName"] = user.GlobalName ?? user.Username
                });
            var modalLabel = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.modal_amount_label");
            await RespondAsync(InteractionCallback.Modal(
                
                new ModalProperties($"send_currency:{user.Id}", modalTitle)
                {
                    new LabelProperties(modalLabel, new TextInputProperties("amount", TextInputStyle.Short)
                        {
                            MinLength = 1,
                            MaxLength = 10,
                            Required = true,
                            Placeholder = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.modal_amount_placeholder"),
                        }),
                }
            ));
        }
        
    }
}