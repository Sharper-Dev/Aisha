using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    public class UserContextModule(UserInfoService userInfoService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        [UserCommand("Get information about a user.")]
        public async Task UiUserInfo(User user)
        {
            var embed = await userInfoService.GetUserInfoEmbed(user, Context);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed],
                Flags = MessageFlags.Ephemeral
            }));
        }
    }
}