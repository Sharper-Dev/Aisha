using BotCore.Database;
using Microsoft.EntityFrameworkCore;
using NetCord.Gateway;

namespace BotCore.Services
{
    public class CurrencyService(BotDatabase _db, UserInfoService _userInfoService)
    {
        public async Task SetUserCurrency(ulong userId, int currencyCount)
        {
            if (currencyCount < 0) throw new ArgumentOutOfRangeException(nameof(currencyCount), "Currency cannot be negative.");

            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);
            userInfo.Currency = currencyCount;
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
            userInfo.Currency += 1000;
            userInfo.LastDailyClaimed = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return userInfo.Currency;
        }

        public async Task<CurrencyTransferResult> SendCurrency(ulong senderId, ulong receiverId, int amount)
        {
            if (amount <= 0)
                return CurrencyTransferResult.InvalidAmount;

            if (senderId == receiverId)
                return CurrencyTransferResult.SameUser;

            await using var transaction = await _db.Database.BeginTransactionAsync();

            await _userInfoService.GetOrCreateUserInfoAsync(senderId);
            await _userInfoService.GetOrCreateUserInfoAsync(receiverId);

            var debited = await _db.UserInfos
                .Where(user => user.Id == senderId && user.Currency >= amount)
                .ExecuteUpdateAsync(updates =>
                    updates.SetProperty(user => user.Currency, user => user.Currency - amount));

            if (debited != 1)
                return CurrencyTransferResult.InsufficientBalance;

            var credited = await _db.UserInfos
                .Where(user => user.Id == receiverId && user.Currency <= int.MaxValue - amount)
                .ExecuteUpdateAsync(updates =>
                    updates.SetProperty(user => user.Currency, user => user.Currency + amount));

            if (credited != 1)
                return CurrencyTransferResult.ReceiverBalanceLimitExceeded;

            await transaction.CommitAsync();
            return CurrencyTransferResult.Success;
        }

        public async Task<int> GetUserCurrency(ulong userId)
        {
            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);

            return userInfo.Currency;
        }
    }
}