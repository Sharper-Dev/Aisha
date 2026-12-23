using BotCore.Database;
using BotCore.Models;
using Microsoft.EntityFrameworkCore;
using NetCord.Services.ApplicationCommands;
using NetCord.Rest;
using NetCord;

namespace BotCore.Services
{
    public class UserInfoService(BotDatabase _db)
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
            var currency = userInfo.Currency;
            var userAvatar = user.GetAvatarUrl() ?? user.DefaultAvatarUrl;
            var botAvatar = botUser.GetAvatarUrl() ?? botUser.DefaultAvatarUrl;
            
            return new EmbedProperties()
            {
                Title = $"Informações do usuário {user.Username}",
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
                        Name = "Nome Global:",
                        Value = user.GlobalName ?? "Não definido",
                    },
                    new()
                    {
                        Name = "Nome de usuário:",
                        Value = user.Username,
                    },
                    new()
                    {
                        Name = "Saldo de Estrelas:",
                        Value = $"{currency} estrelas",
                    },
                    new()
                    {
                        Name = "ID:",
                        Value = user.Id.ToString(),
                    },
                    new()
                    {
                        Name = "Conta criada em:",
                        Value = user.CreatedAt.ToString("f"),
                    },
                ],
            };
        }
    }
}