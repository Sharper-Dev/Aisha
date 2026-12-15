using Microsoft.EntityFrameworkCore;
using PurpleKirbyBot.Database;
using PurpleKirbyBot.Models;

namespace PurpleKirbyBot.Services
{
    public class CurrencyService(BotDatabase _db, UserInfoService _userInfoService)
    {
        public async Task SetUserStars(ulong userId, int starsCount)
        {
            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);
            userInfo.Stars = starsCount;
            await _db.SaveChangesAsync();
        }

        public async Task<bool> CheckDaily(ulong userId)
        {
            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);
            var now = DateTime.UtcNow;

            return (now - userInfo.LastDailyClaimed).TotalHours >= 24;
        }

        public async Task<DateTime> GetLastDailyClaimed(ulong userId)
        {
            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);
            return userInfo.LastDailyClaimed;
        }

        public async Task<int> GiveDailyReward(ulong userId)
        {
            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);
            userInfo.Stars += 1000;
            userInfo.LastDailyClaimed = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return userInfo.Stars;
        }

        public async Task SendStars(ulong senderId, ulong receiverId, int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            }
            if (senderId == receiverId)
            {
                throw new InvalidOperationException("Sender and receiver cannot be the same user.");
            }
            
            var sender = await _userInfoService.GetOrCreateUserInfoAsync(senderId);
            var receiver = await _userInfoService.GetOrCreateUserInfoAsync(receiverId);
            if (sender.Stars < amount)
            {
                throw new InvalidOperationException("Sender does not have enough stars.");
            }
            sender.Stars -= amount;
            receiver.Stars += amount;
            await _db.SaveChangesAsync();
        }

        public async Task<int> GetUserStars(ulong userId)
        {
            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);

            return userInfo.Stars;
        }
    }
}