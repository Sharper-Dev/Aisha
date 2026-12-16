using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using PurpleKirbyBot.Attributes;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    [SlashCommand("stars", "Get stars information.")]
    public class CurrencyModule(CurrencyService currencyService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        private readonly CurrencyService _currencyService = currencyService;

        [SubSlashCommand("daily", "Claim daily stars.")]
        public async Task GetDaily()
        {
            var now = DateTime.UtcNow;
            var lastDailyClaimed = await _currencyService.GetLastDailyClaimed(Context.User.Id);

            if (!await _currencyService.CheckDaily(Context.User.Id))
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"Você já reivindicou suas estrelas diárias nas últimas 24 horas.\nVocê poderá reivindicá-las novamente em {(lastDailyClaimed.AddHours(24) - now).ToString(@"hh\:mm\:ss")} horas."
                }));
                return;
            }
            
            var newBalance = await _currencyService.GiveDailyReward(Context.User.Id);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"Você reivindicou suas estrelas diárias! Você recebeu 1000 estrelas. :star:\nSeu novo saldo é: {newBalance} estrelas."
            }));
        }
        
        [SubSlashCommand("send", "Sends stars to another user.")]
        public async Task SendStarsCommand(User receiver, int amount)
        {
            var sender = Context.User;
            var senderName = sender.GlobalName ?? sender.Username;
            var receiverName = receiver.GlobalName ?? receiver.Username;

            try
            {
                if (receiver.IsBot) throw new InvalidOperationException("You cannot send stars to a bot.");
                await _currencyService.SendStars(sender.Id, receiver.Id, amount);

                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"{senderName} enviou {amount} estrelas para {receiverName}! :star:"
                }));
            }
            catch (Exception ex)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"Erro ao enviar estrelas: {ex.Message}"
                }));
                return;
            }

            try
            {
                var dmChannel = await receiver.GetDMChannelAsync();
                await dmChannel.SendMessageAsync(new MessageProperties
                {
                    Content = $"Você recebeu {amount} estrelas de {senderName}. :star:"
                });
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Não foi possível enviar DM para {receiverName}.\n{ex.Message}");
            }
        }
        
        [SubSlashCommand("get", "Gets stars count of a user.")]
        public async Task GetStars(User? user = null)
        {
            user ??= Context.User;
            var name = user.GlobalName ?? user.Username;
            var starsCount = await _currencyService.GetUserStars(user.Id);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{name} tem {starsCount} estrelas! :star:"
            }));
        }

        [OwnerOnly]
        [SubSlashCommand("set", "[OWNER ONLY] Sets stars count of a user.")]
        public async Task SetStars(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            await _currencyService.SetUserStars(user.Id, amount);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"As estrelas foram definidas para {amount}! :star:"
            }));
        }
        
        [OwnerOnly]
        [SubSlashCommand("add", "[OWNER ONLY] Adds stars to a user.")]
        public async Task AddStars(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            int currentCount = await _currencyService.GetUserStars(user.Id);
            await _currencyService.SetUserStars(user.Id, currentCount + amount);

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram adicionadas. :star:"
            }));
        }

        [OwnerOnly]
        [SubSlashCommand("remove", "[OWNER ONLY] Removes stars from a user.")]
        public async Task RemoveStars(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            int currentCount = await _currencyService.GetUserStars(user.Id);
            await _currencyService.SetUserStars(user.Id, currentCount - amount);
        
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram removidas."
            }));
        }
    }
}
