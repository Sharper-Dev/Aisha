using Microsoft.Extensions.Logging;
using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using BotCore.Attributes;
using BotCore.Services;

namespace BotCore.Modules
{
    [SlashCommand("currency", "Get currency information.")]
    public class CurrencyModule(CurrencyService currencyService, MessageLocalizationService messages, ILogger<CurrencyModule> logger) : ApplicationCommandModule<ApplicationCommandContext>
    {
        private readonly CurrencyService _currencyService = currencyService;

        [SubSlashCommand("daily", "Claim daily currency.")]
        public async Task GetDaily()
        {
            var claimResult = await _currencyService.ClaimDailyRewardAsync(Context.User.Id);
            
            if (claimResult.Status == DailyClaimStatus.AlreadyClaimed)
            {
                var lastDailyClaimed = claimResult.LastClaimed;
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.daily.already_claimed",
                        new Dictionary<string, object?> {
                            ["remainingTime"] = (lastDailyClaimed.AddHours(24) - DateTime.UtcNow).ToString(@"hh\:mm\:ss") })
                }));
                return;
            }
            if (claimResult.Status == DailyClaimStatus.BalanceLimitExceeded)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.error_balance_limit")
                }));
                return;
            }
            var newBalance = claimResult.Balance;
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.daily.success",
                    new Dictionary<string, object?> { ["amount"] = 1000, ["balance"] = newBalance })
            }));
        }
        
        [SubSlashCommand("send", "Sends currency to another user.")]
        public async Task SendCurrencyCommand(User receiver, int amount)
        {
            var sender = Context.User;
            var senderName = sender.GlobalName ?? sender.Username;
            var receiverName = receiver.GlobalName ?? receiver.Username;

            try
            {
                if (receiver.IsBot)
                {
                    await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                    {
                        Content = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.error_bot_receiver")
                    }));
                    return;
                }

                var result = await _currencyService.SendCurrency(sender.Id, receiver.Id, amount);
                if (result != CurrencyTransferResult.Success)
                {
                    await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                    {
                        Content = GetTransferErrorMessage(result)
                    }));
                    return;
                }

                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.success", new Dictionary<string, object?> { ["senderName"] = senderName, ["amount"] = amount, ["receiverName"] = receiverName })
                }));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Currency transfer failed unexpectedly from {SenderId} to {ReceiverId}.", sender.Id, receiver.Id);
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.error_generic")
                }));
                return;
            }

            try
            {
                var dmChannel = await receiver.GetDMChannelAsync();
                await dmChannel.SendMessageAsync(new MessageProperties
                {
                    Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.dm_received",
                        new Dictionary<string, object?>
                        {
                            ["amount"] = amount,
                            ["senderName"] = senderName
                        })
                });
            }
            catch(Exception ex)
            {
                logger.LogWarning(ex, $"Could not send DM to {receiverName}.");
            }
        }
        
        private string GetTransferErrorMessage(CurrencyTransferResult result)
        {
            var localizationKey = result switch
            {
                CurrencyTransferResult.InvalidAmount => "messages.currency.send.error_invalid_amount",
                CurrencyTransferResult.SameUser => "messages.currency.send.error_same_user",
                CurrencyTransferResult.InsufficientBalance => "messages.currency.send.error_insufficient_balance",
                CurrencyTransferResult.ReceiverBalanceLimitExceeded => "messages.currency.send.error_balance_limit",
                _ => "messages.currency.send.error_generic"
            };

            return messages.Get(Context.Interaction.UserLocale, localizationKey);
        }

        [SubSlashCommand("get", "Gets currency count of a user.")]
        public async Task GetCurrency(User? user = null)
        {
            user ??= Context.User;
            var name = user.GlobalName ?? user.Username;
            var currencyCount = await _currencyService.GetUserCurrency(user.Id);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.get.success", new Dictionary<string, object?> { ["name"] = name, ["amount"] = currencyCount })
            }));
        }
        /*
        [OwnerOnly]
        [SubSlashCommand("set", "[OWNER ONLY] Sets currency count of a user.")]
        public async Task SetCurrency(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            await _currencyService.SetUserCurrency(user.Id, amount);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = _messages.Format(Context.Interaction.UserLocale, "messages.currency.set", new Dictionary<string, object?> { ["amount"] = amount })
            }));
        }
        
        [OwnerOnly]
        [SubSlashCommand("add", "[OWNER ONLY] Adds currency to a user.")]
        public async Task AddCurrency(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            int currentCount = await _currencyService.GetUserCurrency(user.Id);
            await _currencyService.SetUserCurrency(user.Id, currentCount + amount);

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = _messages.Format(Context.Interaction.UserLocale, "messages.currency.add", new Dictionary<string, object?> { ["amount"] = amount })
            }));
        }

        [OwnerOnly]
        [SubSlashCommand("remove", "[OWNER ONLY] Removes currency from a user.")]
        public async Task RemoveCurrency(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            int currentCount = await _currencyService.GetUserCurrency(user.Id);
            await _currencyService.SetUserCurrency(user.Id, currentCount - amount);

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = _messages.Format(Context.Interaction.UserLocale, "messages.currency.remove", new Dictionary<string, object?> { ["amount"] = amount })
            }));
        }
        */
    }
}
