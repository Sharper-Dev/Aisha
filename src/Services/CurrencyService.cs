using BotCore.Database;

namespace BotCore.Services
{
    public class CurrencyService(BotDatabase _db, UserInfoService _userInfoService)
    {
        public async Task SetUserCurrency(ulong userId, int currencyCount)
        {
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

        public async Task SendCurrency(ulong senderId, ulong receiverId, int amount)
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
            if (sender.Currency < amount)
            {
                throw new InvalidOperationException("Sender does not have enough currency.");
            }
            sender.Currency -= amount;
            receiver.Currency += amount;
            await _db.SaveChangesAsync();
        }

        public async Task<int> GetUserCurrency(ulong userId)
        {
            var userInfo = await _userInfoService.GetOrCreateUserInfoAsync(userId);

            return userInfo.Currency;
        }
    }
}