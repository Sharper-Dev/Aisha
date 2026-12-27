using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using BotCore.Services;
using BotCore.Database;
using Microsoft.EntityFrameworkCore;

namespace BotCore.Modules
{
    [SlashCommand("bot", "About bot commands.")]
    public class BotInfoModule(MessageLocalizationService messages, BotDatabase db) : ApplicationCommandModule<ApplicationCommandContext>
    {
        private static string FormatDbSize(long bytesSize)
        {
            if (bytesSize < 1024) return $"{bytesSize} B";
            if (bytesSize < 1024 * 1024) return $"{bytesSize / 1024.0:F2} KB";
            if (bytesSize < 1024L * 1024 * 1024) return $"{bytesSize / (1024.0 * 1024.0):F2} MB";

            return $"{bytesSize / (1024.0 * 1024.0 * 1024.0):F2} GB";
        }
        
        [SubSlashCommand("info", "Get information about the bot.")]
        public async Task SlashBotInfo()
        {
            var botUser = Context.Client.Cache.User ?? await Context.Client.Rest.GetCurrentUserAsync();
            var botAvatar = botUser.GetAvatarUrl() ?? botUser.DefaultAvatarUrl;
            var dataSource = db.Database.GetDbConnection().DataSource;
            var dbSize = dataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase) ? "N/A" :
            File.Exists(dataSource) ? FormatDbSize(new FileInfo(Path.GetFullPath(dataSource)).Length) : "N/A";

            var embed = new EmbedProperties()
            {
                Title = messages.Get(Context.Interaction.UserLocale, "messages.bot_info.title"),
                Timestamp = DateTimeOffset.UtcNow,
                Color = new(0xB036FF),
                Footer = new()
                {
                    Text = botUser.GlobalName ?? botUser.Username,
                    IconUrl = botAvatar.ToString() ?? botAvatar.ToString(),
                },
                Thumbnail = botAvatar.ToString(),
                Fields =
                [
                    new()
                    {
                        Name = messages.Get(Context.Interaction.UserLocale, "messages.bot_info.name_field"),
                        Value = botUser.Username,
                    },
                    new()
                    {
                        Name = messages.Get(Context.Interaction.UserLocale, "messages.bot_info.id_field"),
                        Value = botUser.Id.ToString(),
                    },
                    new()
                    {
                        Name = messages.Get(Context.Interaction.UserLocale, "messages.bot_info.creator_field"),
                        Value = "<@!982801570259419178>",
                    },
                    new()
                    {
                        Name = messages.Get(Context.Interaction.UserLocale, "messages.bot_info.db_size_field"),
                        Value = dbSize
                    },
                ]
            };

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed]
            }));
        }

        
        [SubSlashCommand("status", "Get the status of the bot.")]
        public async Task SlashBotStatus()
        {
            var botUser = Context.Client.Cache.User ?? await Context.Client.Rest.GetCurrentUserAsync();
            var botAvatar = botUser.GetAvatarUrl() ?? botUser.DefaultAvatarUrl;

            var embed = new EmbedProperties()
            {
                Title = messages.Get(Context.Interaction.UserLocale, "messages.bot_status.title"),
                Timestamp = DateTimeOffset.UtcNow,
                Color = new(0xB036FF),
                Footer = new()
                {
                    Text = botUser.GlobalName ?? botUser.Username,
                    IconUrl = botAvatar.ToString() ?? botAvatar.ToString(),
                },
                Thumbnail = botAvatar.ToString(),
                Fields =
                [
                    new()
                    {
                        Name = messages.Get(Context.Interaction.UserLocale, "messages.bot_status.uptime_field"),
                        Value = $"{(DateTime.UtcNow - System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\:hh\:mm\:ss")}",
                    },
                    new()
                    {
                        Name = messages.Get(Context.Interaction.UserLocale, "messages.bot_status.status_field"),
                        Value = "Online",
                    },
                ]
            };

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed]
            }));
        }
    }
}