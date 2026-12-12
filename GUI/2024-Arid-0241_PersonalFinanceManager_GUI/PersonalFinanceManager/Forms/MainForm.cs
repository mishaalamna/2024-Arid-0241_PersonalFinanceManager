using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;
using PersonalFinanceManager.Pages;

namespace PersonalFinanceManager.Forms
{
    /// <summary>Window with the left sidebar; shows one page at a time.</summary>
    internal class MainForm : Form
    {
        private readonly Panel _content;
        private readonly Dictionary<string, NavItem> _nav = new Dictionary<string, NavItem>();

        /// <summary>True when the user pressed "Log out" (go back to Sign in).</summary>
        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            Text = "Personal Finance Manager";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1240, 760);
            MinimumSize = new Size(1080, 680);
            BackColor = Theme.Bg;
            Font = Theme.Regular(9.5f);

            _content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg };
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 210, Height = ClientSize.Height, BackColor = Color.White };
            sidebar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            };

            // Fill first, then Left, so the sidebar is docked before the content fills the rest.
            Controls.Add(_content);
            Controls.Add(sidebar);

            sidebar.Controls.Add(Ui.MakeLabel("Finance Manager", Theme.Bold(11f), Theme.Ink, Color.White, 22, 26));

            string[] pages = { "Dashboard", "Transactions", "Budgets", "Savings goals" };
            int y = 72;
            foreach (string name in pages)
            {
                string pageName = name;
                var item = new NavItem { Text = pageName, Location = new Point(14, y) };
                item.Click += (s, e) => ShowPage(pageName);
                sidebar.Controls.Add(item);
                _nav[pageName] = item;
                y += 44;
            }

            // Signed-in user + log out at the bottom of the sidebar.
            var userLbl = Ui.MakeLabel(Session.Username ?? "", Theme.Regular(9f), Theme.Muted, Color.White, 28, 0);
            userLbl.AutoSize = false;
            userLbl.Size = new Size(170, 20);
            userLbl.AutoEllipsis = true;
            userLbl.Location = new Point(28, sidebar.Height - 98);
            userLbl.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            sidebar.Controls.Add(userLbl);

            var logout = new NavItem { Text = "Log out", Location = new Point(14, sidebar.Height - 70) };
            logout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            logout.Click += (s, e) =>
            {
                if (Ui.Confirm("Do you want to log out?"))
                {
                    LoggedOut = true;
                    Close();
                }
            };
            sidebar.Controls.Add(logout);

            Load += (s, e) => ShowPage("Dashboard");
        }

        public void ShowPage(string name)
        {
            foreach (KeyValuePair<string, NavItem> kv in _nav)
                kv.Value.Selected = kv.Key == name;

            PageBase page;
            switch (name)
            {
                case "Transactions": page = new TransactionsPage(); break;
                case "Budgets": page = new BudgetsPage(); break;
                case "Savings goals": page = new SavingsGoalsPage(); break;
                default: page = new DashboardPage(); break;
            }

            _content.SuspendLayout();
            while (_content.Controls.Count > 0)
            {
                Control old = _content.Controls[0];
                _content.Controls.RemoveAt(0);
                old.Dispose();
            }
            page.Dock = DockStyle.Fill;
            _content.Controls.Add(page);
            _content.ResumeLayout(true);

            page.Reload();
        }
    }
}
