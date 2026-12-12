using System.Drawing;

namespace PersonalFinanceManager
{
    /// <summary>Colours and fonts taken from the screen designs.</summary>
    internal static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(253, 242, 246);       // pink page background
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(241, 226, 233);
        public static readonly Color Ink = Color.FromArgb(31, 26, 36);         // main text
        public static readonly Color Muted = Color.FromArgb(107, 100, 112);    // secondary text
        public static readonly Color Accent = Color.FromArgb(214, 58, 110);    // pink
        public static readonly Color Accent2 = Color.FromArgb(162, 60, 180);   // purple (gradient end)
        public static readonly Color AccentDark = Color.FromArgb(163, 23, 79);
        public static readonly Color Soft = Color.FromArgb(252, 228, 238);     // selected nav / badges
        public static readonly Color Hover = Color.FromArgb(251, 238, 244);
        public static readonly Color Track = Color.FromArgb(247, 215, 229);    // progress bar track
        public static readonly Color Income = Color.FromArgb(106, 63, 208);    // purple numbers
        public static readonly Color Expense = Color.FromArgb(200, 40, 90);    // red-pink numbers
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerSoft = Color.FromArgb(254, 226, 226);

        public static Font Regular(float size) { return new Font("Segoe UI", size, FontStyle.Regular); }
        public static Font Bold(float size) { return new Font("Segoe UI", size, FontStyle.Bold); }
    }
}
