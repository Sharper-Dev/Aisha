using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using BotCore.Attributes;
using BotCore.Services;

namespace BotCore.Modules
{
    [SlashCommand("currency", "Get currency information.")]
    public class CurrencyModule(CurrencyService currencyService) : ApplicationCommandModule<ApplicationCommandContext>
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
                    Content = $"Você já reivindicou sua moeda diária nas últimas 24 horas.\nVocê poderá reivindicá-la novamente em {(lastDailyClaimed.AddHours(24) - now).ToString(@"hh\:mm\:ss")} horas."
                }));
                return;
            }
            
            var newBalance = await _currencyService.GiveDailyReward(Context.User.Id);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"Você reivindicou sua moeda diária! Você recebeu 1000 de moeda.\nSeu novo saldo é: {newBalance}."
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
                if (receiver.IsBot) throw new InvalidOperationException("You cannot send currency to a bot.");
                await _currencyService.SendCurrency(sender.Id, receiver.Id, amount);

                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"{senderName} enviou {amount} de moeda para {receiverName}!"
                }));
            }
            catch (Exception ex)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"Erro ao enviar moeda: {ex.Message}"
                }));
                return;
            }

            try
            {
                var dmChannel = await receiver.GetDMChannelAsync();
                await dmChannel.SendMessageAsync(new MessageProperties
                {
                    Content = $"Você recebeu {amount} de moeda de {senderName}."
                });
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Não foi possível enviar DM para {receiverName}.\n{ex.Message}");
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
                Content = $"{name} tem {currencyCount} de moeda!"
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
                Content = $"A moeda foi definida para {amount}!"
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
                Content = $"{amount} de moeda foram adicionadas."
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
                Content = $"{amount} de moeda foram removidas."
            }));
        }
        */
    }
}
