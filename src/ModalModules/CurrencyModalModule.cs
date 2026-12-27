using Microsoft.Extensions.Logging;
using BotCore.Services;
using NetCord;
using NetCord.Rest;
using NetCord.Services.ComponentInteractions;

namespace BotCore.ModalModules
{
    public class CurrencyModalModule(CurrencyService currencyService, MessageLocalizationService messages, ILogger<CurrencyModalModule> logger) : ComponentInteractionModule<ModalInteractionContext>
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
                    Content = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.error_invalid_amount"),
                    Flags = MessageFlags.Ephemeral
                }));
                return;
            }
            try
            {
                var result = await currencyService.SendCurrency(Context.User.Id, targetId, amount);
                if (result != CurrencyTransferResult.Success)
                {
                    await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                    {
                        Content = GetTransferErrorMessage(result),
                        Flags = MessageFlags.Ephemeral
                    }));
                    return;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Currency transfer failed unexpectedly from {SenderId} to {ReceiverId}.", Context.User.Id, targetId);
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = messages.Get(Context.Interaction.UserLocale, "messages.currency.send.error_generic"),
                    Flags = MessageFlags.Ephemeral
                }));
                return;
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
                var dmReply = messages.Format(Context.Interaction.UserLocale, "messages.currency.send.dm_received_mention",
                    new Dictionary<string, object?>
                    {
                        ["amount"] = amount,
                        ["senderId"] = Context.User.Id
                    });
                await dmChannel.SendMessageAsync(new MessageProperties
                {
                    Content = dmReply
                });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not send DM modal response to {ReceiverUsername}.", receiver.Username);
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
    }
}
