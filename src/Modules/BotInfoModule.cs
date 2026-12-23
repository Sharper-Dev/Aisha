using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using Microsoft.Data.Sqlite;

namespace BotCore.Modules
{
    [SlashCommand("bot", "About bot commands.")]
    public class BotInfoModule : ApplicationCommandModule<ApplicationCommandContext>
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

            var builder = new SqliteConnectionStringBuilder("Data Source=BotDb.db");
            var pathDb = Path.GetFullPath(builder.DataSource);
            var fileInfo = new FileInfo(pathDb);

            var embed = new EmbedProperties()
            {
                Title = $"Informações do Bot",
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
                        Name = "Nome do Bot:",
                        Value = botUser.Username,
                    },
                    new()
                    {
                        Name = "ID do Bot:",
                        Value = botUser.Id.ToString(),
                    },
                    new()
                    {
                        Name = "Criador do Bot:",
                        Value = "<@!982801570259419178>",
                    },
                    new()
                    {
                        Name = "Tamanho do Banco de Dados:",
                        Value = FormatDbSize(fileInfo.Length)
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
                Title = $"Status do Bot",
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
                        Name = "Uptime:",
                        Value = $"{(DateTime.UtcNow - System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\:hh\:mm\:ss")}",
                    },
                    new()
                    {
                        Name = "Status:",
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