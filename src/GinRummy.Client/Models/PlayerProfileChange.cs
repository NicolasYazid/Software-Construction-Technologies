namespace GinRummy.Client.Models
{
    public sealed class PlayerProfileChange
    {
        public PlayerProfileChange(int publicTag, string username)
        {
            PublicTag = publicTag;
            Username = username;
        }

        public int PublicTag { get; private set; }
        public string Username { get; private set; }
    }
}
