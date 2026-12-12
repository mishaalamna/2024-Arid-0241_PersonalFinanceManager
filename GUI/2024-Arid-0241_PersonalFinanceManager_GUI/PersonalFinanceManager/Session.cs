namespace PersonalFinanceManager
{
    /// <summary>The user who is currently signed in.</summary>
    internal static class Session
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }

        public static void Clear()
        {
            UserId = 0;
            Username = null;
        }
    }
}
