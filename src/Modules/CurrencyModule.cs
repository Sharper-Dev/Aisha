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
            var now = DateTime.UtcNow;
            var lastDailyClaimed = await _currencyService.GetLastDailyClaimed(Context.User.Id);

            if (!await _currencyService.CheckDaily(Context.User.Id))
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.daily.already_claimed",
                        new Dictionary<string, object?> {
                            ["remainingTime"] = (lastDailyClaimed.AddHours(24) - now).ToString(@"hh\:mm\:ss") })
                }));
                return;
            }
            
            var newBalance = await _currencyService.GiveDailyReward(Context.User.Id);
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
                if (receiver.IsBot) throw new InvalidOperationException(messages.Get(Context.Interaction.UserLocale, "messages.currency.send.error_bot_receiver"));
                await _currencyService.SendCurrency(sender.Id, receiver.Id, amount);

                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.success", new Dictionary<string, object?> { ["sender"] = senderName, ["amount"] = amount, ["receiver"] = receiverName })
                }));
            }
            catch (Exception ex)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.error_prefix", new Dictionary<string, object?> { ["errorMessage"] = ex.Message })
                }));
                return;
            }

            try
            {
                var dmChannel = await receiver.GetDMChannelAsync();
                await dmChannel.SendMessageAsync(new MessageProperties
                {
                    Content = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.dm_received", new Dictionary<string, object?> { ["amount"] = amount, ["sender"] = senderName })
                });
            }
            catch(Exception ex)
            {
                logger.LogWarning(ex, "Could not send DM to {ReceiverName}.", receiverName);
            }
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
