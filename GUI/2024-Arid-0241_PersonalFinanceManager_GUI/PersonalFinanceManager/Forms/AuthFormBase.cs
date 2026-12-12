using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;

namespace PersonalFinanceManager.Forms
{
    /// <summary>Pink window with a centred white card (used by Sign in and Create account).</summary>
    internal class AuthFormBase : Form
    {
        protected readonly RoundedPanel Card;
        protected const int CardWidth = 380;
        protected const int Inner = CardWidth - 48;   // width of inputs inside the card
        protected int Y = 26;                         // next free y position inside the card

        public AuthFormBase(string windowTitle)
        {
            Text = windowTitle;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(960, 640);
            MinimumSize = new Size(520, 560);
            BackColor = Theme.Bg;
            Font = Theme.Regular(9.5f);

            Card = new RoundedPanel { Size = new Size(CardWidth, 300) };
            Controls.Add(Card);
            Resize += (s, e) => CenterCard();
        }

        protected void AddTitle(string title, string subtitle)
        {
            Card.Controls.Add(Ui.MakeLabel(title, Theme.Bold(18f), Theme.Ink, Color.White, 22, Y));
            Y += 42;
            Card.Controls.Add(Ui.MakeLabel(subtitle, Theme.Regular(9f), Theme.Muted, Color.White, 25, Y));
            Y += 34;
        }

        protected FieldBox AddInput(string label, bool password, int maxLength)
        {
            Card.Controls.Add(Ui.MakeLabel(label, Theme.Regular(9f), Theme.Ink, Color.White, 24, Y));
            Y += 21;
            var box = new FieldBox
            {
                Location = new Point(24, Y),
                Size = new Size(Inner, 40),
                Password = password,
                MaxLength = maxLength
            };
            Card.Controls.Add(box);
            Y += 52;
            return box;
        }

        protected GradientButton AddMainButton(string text)
        {
            Y += 4;
            var btn = new GradientButton
            {
                Text = text,
                Location = new Point(24, Y),
                Size = new Size(Inner, 42),
                BackColor = Color.White
            };
            Card.Controls.Add(btn);
            AcceptButton = btn;
            Y += 58;
            return btn;
        }

        /// <summary>"New here? Create account" style line. Returns the link.</summary>
        protected LinkLabel AddFooterLink(string question, string linkText)
        {
            var link = new LinkLabel
            {
                Text = question + " " + linkText,
                AutoSize = true,
                Font = Theme.Regular(9f),
                ForeColor = Theme.Muted,
                BackColor = Color.White,
                LinkColor = Theme.AccentDark,
                ActiveLinkColor = Theme.Accent,
                LinkArea = new LinkArea(question.Length + 1, linkText.Length)
            };
            Card.Controls.Add(link);
            link.Location = new Point((CardWidth - link.PreferredWidth) / 2, Y);
            Y += 40;
            Card.Height = Y;
            CenterCard();
            return link;
        }

        protected void CenterCard()
        {
            int x = (ClientSize.Width - Card.Width) / 2;
            int y = (ClientSize.Height - Card.Height) / 2 - 30;
            Card.Location = new Point(x < 0 ? 0 : x, y < 0 ? 0 : y);
        }
    }
}
