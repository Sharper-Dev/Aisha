namespace BotCore.Services
{
    public enum CurrencyTransferResult
    {
        Success,
        InvalidAmount,
        SameUser,
        InsufficientBalance,
        ReceiverBalanceLimitExceeded
    }
}
