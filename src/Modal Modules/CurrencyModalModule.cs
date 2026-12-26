using BotCore.Services;
using NetCord;
using NetCord.Rest;
using NetCord.Services.ComponentInteractions;

namespace BotCore.ModalModules
{
    public class CurrencyModalModule(CurrencyService currencyService, MessageLocalizationService messages) : ComponentInteractionModule<ModalInteractionContext>
    {
        [ComponentInteraction("send_currency")]
        public async Task HandleSendCurrencyAsync(ulong targetId)
        {
            var amountRaw = Context.Components.OfType<Label>()
            .Select(l => l.Component)
            .OfType<TextInput>()
            .FirstOrDefault(c => c.CustomId == "amount")?.Value;

            if (!int.TryParse(amountRaw, out var amount) || amount <= 0)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties()
                {
                    Content = "Digite um número inteiro maior que zero.",
                    Flags = MessageFlags.Ephemeral
                }));
                return;
            }
            try
            {
                await currencyService.SendCurrency(Context.User.Id, targetId, amount);  
            }
            catch(Exception e)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties()
                {
                    Content = $"Falha no envio.",
                    Flags = MessageFlags.Ephemeral
                }));  
            }
            var reply = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.success_mention",
                new Dictionary<string, object?>
                {
                    ["amount"] = amount,
                    ["targetId"] = targetId
                });
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties()
            {
                Content = reply,
                Flags = MessageFlags.Ephemeral
            }));

            var receiver = await Context.Client.Rest.GetUserAsync(targetId);

            try
            {
                var dmChannel = await receiver.GetDMChannelAsync();
                await dmChannel.SendMessageAsync(new MessageProperties
                {
                    Content = $"Você recebeu {amount} de moeda de <@{Context.User.Id}>."
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Não foi possível enviar DM para {receiver.Username}.\n{ex.Message}");
            }
            }
    }
}