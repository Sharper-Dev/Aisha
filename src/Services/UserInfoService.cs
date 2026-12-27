using BotCore.Database;
using BotCore.Models;
using Microsoft.EntityFrameworkCore;
using NetCord.Services.ApplicationCommands;
using NetCord.Rest;
using NetCord;

namespace BotCore.Services
{
    public class UserInfoService(BotDatabase _db, MessageLocalizationService messages)
    {
        public async Task<UserInfo> GetOrCreateUserInfoAsync(ulong userId)
        {
            var userInfo = await _db.UserInfos.FindAsync(userId);
            if (userInfo == null)
            {
                userInfo = new UserInfo
                {
                    Id = userId,
                    Currency = 0,
                    LastDailyClaimed = DateTime.UnixEpoch
                };
                _db.UserInfos.Add(userInfo);
                try
                {
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    _db.Entry(userInfo).State = EntityState.Detached;
                    return await _db.UserInfos.FindAsync(userId) ?? throw new InvalidOperationException("Failed to create or retrieve user info.");
                }
            }
            return userInfo;
        }

        public async Task<EmbedProperties> GetUserInfoEmbed(User user, ApplicationCommandContext context)
        {
            var botUser = context.Client.Cache.User ?? await context.Client.Rest.GetCurrentUserAsync();
            var userInfo = await GetOrCreateUserInfoAsync(user.Id);
            var userAvatar = user.GetAvatarUrl() ?? user.DefaultAvatarUrl;
            var botAvatar = botUser.GetAvatarUrl() ?? botUser.DefaultAvatarUrl;

            var title = messages.Format(context.Interaction.UserLocale, "messages.user_info.title",
                new Dictionary<string, object?>
                {
                    ["username"] = user.Username
                });
            var balance = messages.Format(context.Interaction.UserLocale, "messages.user_info.balance_value",
                new Dictionary<string, object?>
                {
                    ["amount"] = userInfo.Currency
                });
            
            return new EmbedProperties()
            {
                Title = title,
                Timestamp = DateTimeOffset.UtcNow,
                Color = new(0xB036FF),
                Footer = new()
                {
                    Text = botUser.GlobalName ?? botUser.Username,
                    IconUrl = botAvatar.ToString() ?? botAvatar.ToString(),
                },
                Thumbnail = userAvatar.ToString(),
                Fields =
                [
                    new()
                    {
                        Name = messages.Get(context.Interaction.UserLocale, "messages.user_info.global_name_field"),
                        Value = user.GlobalName ?? messages.Get(context.Interaction.UserLocale, "messages.user_info.global_name_undefined"),
                    },
                    new()
                    {
                        Name = messages.Get(context.Interaction.UserLocale, "messages.user_info.username_field"),
                        Value = user.Username,
                    },
                    new()
                    {
                        Name = messages.Get(context.Interaction.UserLocale, "messages.user_info.balance_field"),
                        Value = balance,
                    },
                    new()
                    {
                        Name = messages.Get(context.Interaction.UserLocale, "messages.user_info.id_field"),
                        Value = user.Id.ToString(),
                    },
                    new()
                    {
                        Name = messages.Get(context.Interaction.UserLocale, "messages.user_info.created_at_field"),
                        Value = user.CreatedAt.ToString("f"),
                    },
                ],
            };
        }
    }
}