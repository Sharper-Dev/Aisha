namespace BotCore.Models
{
    public class UserInfo
    {
        public ulong Id { get; set; }
        public int Currency { get; set; }
        public DateTime LastDailyClaimed { get; set; }
    }
}
