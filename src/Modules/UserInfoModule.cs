using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    [SlashCommand("user", "Get information about a user.")]
    public class UserInfoModule(UserInfoService userInfoService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        [SubSlashCommand("info", "Get information about a user.")]
        public async Task SlashUserInfo(User? user = null)
        {
            user ??= Context.User;
            
            var embed = await userInfoService.GetUserInfoEmbed(user, Context);

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed]
            }));
        }
        
        [SubSlashCommand("avatar", "Get the avatar of a user.")]
        public async Task SlashUserAvatar(User? user = null)
        {
            user ??= Context.User;
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{user.GetAvatarUrl()}"
            }));
        }
    }
}
