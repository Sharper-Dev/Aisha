using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    public class UserContextModule(UserInfoService userInfoService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        [UserCommand("Get information about a user.")]
        public async Task ContextUserInfo(User user)
        {
            var embed = await userInfoService.GetUserInfoEmbed(user, Context);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed],
                Flags = MessageFlags.Ephemeral
            }));
        }

        [UserCommand("Get the avatar of a user.")]
        public async Task ContextUserAvatar(User user)
        {
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{user.GetAvatarUrl()}",
                Flags = MessageFlags.Ephemeral
            }));
        }
    }
}