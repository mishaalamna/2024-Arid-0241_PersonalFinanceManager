using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;

namespace PersonalFinanceManager.Pages
{
    /// <summary>Page with a big title, a subtitle, an optional button on the right and a body.</summary>
    internal class PageBase : UserControl
    {
        protected readonly Panel Header;
        protected readonly Panel Body;
        protected readonly Label TitleLabel;
        protected readonly Label SubtitleLabel;

        public PageBase(string title, string subtitle)
        {
            BackColor = Theme.Bg;
            Padding = new Padding(32, 24, 32, 24);
            DoubleBuffered = true;
            Size = new Size(1000, 700);

            Body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg };
            Header = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Theme.Bg };

            // Fill first, then Top.
            Controls.Add(Body);
            Controls.Add(Header);

            TitleLabel = Ui.MakeLabel(title, Theme.Bold(20f), Theme.Ink, Theme.Bg, -2, 0);
            SubtitleLabel = Ui.MakeLabel(subtitle, Theme.Regular(9f), Theme.Muted, Theme.Bg, 1, 42);
            Header.Controls.Add(TitleLabel);
            Header.Controls.Add(SubtitleLabel);
        }

        /// <summary>Puts a control at the top-right corner of the header.</summary>
        protected void AddHeaderRight(Control c, int rightGap)
        {
            c.Location = new Point(Header.Width - rightGap - c.Width, 4);
            c.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Header.Controls.Add(c);
        }

        protected void ClearBody()
        {
            while (Body.Controls.Count > 0)
            {
                Control c = Body.Controls[0];
                Body.Controls.RemoveAt(0);
                c.Dispose();
            }
        }

        /// <summary>Reads the data from the database and rebuilds the page.</summary>
        public virtual void Reload() { }
    }
}
