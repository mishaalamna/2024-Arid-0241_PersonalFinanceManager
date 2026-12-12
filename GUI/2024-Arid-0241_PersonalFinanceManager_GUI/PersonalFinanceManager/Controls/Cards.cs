using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceManager.Controls
{
    /// <summary>Builds the budget and savings-goal cards used on several pages.</summary>
    internal static class Cards
    {
        private const int CardW = 420;
        private const int CardH = 130;

        private static RoundedPanel NewCard()
        {
            return new RoundedPanel { Size = new Size(CardW, CardH) };
        }

        /// <summary>Card for one row of dbo.fn_budgetstatus.</summary>
        /// <param name="onEdit">If not null, shows an "Edit" link.</param>
        /// <param name="onDelete">If not null, shows a "Delete" link.</param>
        public static RoundedPanel Budget(DataRow r, Action<DataRow> onEdit, Action<DataRow> onDelete)
        {
            string category = Convert.ToString(r["bcategory"]);
            long limit = Convert.ToInt64(r["limit_amt"]);
            long spent = Convert.ToInt64(r["totalspent"]);
            long remaining = Convert.ToInt64(r["remainingamount"]);
            bool over = string.Equals(Convert.ToString(r["budgetstatus"]), "over budget",
                                      StringComparison.OrdinalIgnoreCase);

            RoundedPanel card = NewCard();
            card.Controls.Add(Ui.MakeLabel(category, Theme.Bold(11f), Theme.Ink, Color.White, 20, 16));

            var badge = new Badge { Text = over ? "Over budget" : "Within budget" };
            if (over)
            {
                badge.FillColor = Theme.DangerSoft;
                badge.ForeColor = Theme.Danger;
            }
            badge.Location = new Point(CardW - 20 - badge.Width, 18);
            badge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card.Controls.Add(badge);

            var bar = new PinkProgress
            {
                Location = new Point(20, 52),
                Size = new Size(CardW - 40, 8),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Value = limit > 0 ? spent * 100.0 / limit : 0,
                Danger = over
            };
            card.Controls.Add(bar);

            card.Controls.Add(Ui.MakeLabel("Spent " + Ui.Pkr(spent), Theme.Regular(9f), Theme.Muted, Color.White, 20, 68));
            Ui.AddRightLabel(card,
                remaining >= 0 ? "Remaining " + Ui.Pkr(remaining) : "Over by " + Ui.Pkr(-remaining),
                Theme.Regular(9f), over ? Theme.Danger : Theme.Muted, 68, 20);
            card.Controls.Add(Ui.MakeLabel("Monthly limit " + Ui.Pkr(limit), Theme.Regular(9f), Theme.Muted, Color.White, 20, 94));

            var links = new LinkRow(card, 94);
            if (onDelete != null) links.Add("Delete", Theme.Danger, () => onDelete(r));
            if (onEdit != null) links.Add("Edit", Theme.Accent, () => onEdit(r));
            return card;
        }

        /// <summary>Card for one row of dbo.fn_usersavingsgoals (+ progress).</summary>
        /// <param name="onAddMoney">If not null, shows a "+ Add money" link.</param>
        /// <param name="onEdit">If not null, shows an "Edit" link.</param>
        /// <param name="onDelete">If not null, shows a "Delete" link.</param>
        public static RoundedPanel Goal(DataRow r, Action<int, string> onAddMoney,
                                        Action<DataRow> onEdit, Action<DataRow> onDelete)
        {
            int goalId = Convert.ToInt32(r["goal_id"]);
            string name = Convert.ToString(r["goalname"]);
            long target = Convert.ToInt64(r["target_amt"]);
            long current = Convert.ToInt64(r["current_amt"]);
            long remaining = Convert.ToInt64(r["amountremaining"]);
            DateTime targetDate = Convert.ToDateTime(r["target_date"]);
            decimal progress = Convert.ToDecimal(r["progress"]);

            RoundedPanel card = NewCard();
            card.Controls.Add(Ui.MakeLabel(name, Theme.Bold(11f), Theme.Ink, Color.White, 20, 16));

            var badge = new Badge { Text = Math.Round(progress, 0).ToString("0") + "%" };
            badge.Location = new Point(CardW - 20 - badge.Width, 18);
            badge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card.Controls.Add(badge);

            card.Controls.Add(new PinkProgress
            {
                Location = new Point(20, 52),
                Size = new Size(CardW - 40, 8),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Value = (double)progress
            });

            card.Controls.Add(Ui.MakeLabel(Ui.Pkr(current) + " of " + Ui.Num(target),
                Theme.Regular(9f), Theme.Muted, Color.White, 20, 68));
            Ui.AddRightLabel(card, remaining > 0 ? Ui.Pkr(remaining) + " to go" : "Goal reached!",
                Theme.Regular(9f), remaining > 0 ? Theme.Muted : Theme.AccentDark, 68, 20);
            card.Controls.Add(Ui.MakeLabel("Target date " + Ui.FormatDate(targetDate),
                Theme.Regular(9f), Theme.Muted, Color.White, 20, 94));

            var links = new LinkRow(card, 94);
            if (onDelete != null) links.Add("Delete", Theme.Danger, () => onDelete(r));
            if (onEdit != null) links.Add("Edit", Theme.Accent, () => onEdit(r));
            if (onAddMoney != null) links.Add("+ Add money", Theme.Accent, () => onAddMoney(goalId, name));
            return card;
        }

        /// <summary>Placeholder card when there is nothing to show yet.</summary>
        public static RoundedPanel Empty(string title, string message)
        {
            RoundedPanel card = NewCard();
            card.Controls.Add(Ui.MakeLabel(title, Theme.Bold(11f), Theme.Ink, Color.White, 20, 16));
            card.Controls.Add(Ui.MakeLabel(message, Theme.Regular(9f), Theme.Muted, Color.White, 20, 50));
            return card;
        }

        /// <summary>"Current balance / Total income / Total expenses" card.</summary>
        public static RoundedPanel Stat(string title, long value, Color valueColor)
        {
            var card = new RoundedPanel { Size = new Size(300, 96) };
            card.Controls.Add(Ui.MakeLabel(title, Theme.Regular(9f), Theme.Muted, Color.White, 20, 16));
            card.Controls.Add(Ui.MakeLabel(Ui.Pkr(value), Theme.Bold(19f), valueColor, Color.White, 17, 40));
            return card;
        }
    }

    /// <summary>Places small links on one line, from the right edge of a card towards the left.</summary>
    internal class LinkRow
    {
        private readonly Control _card;
        private readonly int _y;
        private int _right;

        public LinkRow(Control card, int y)
        {
            _card = card;
            _y = y;
            _right = card.Width - 20;
        }

        public void Add(string text, Color color, Action onClick)
        {
            var link = new LinkLabel
            {
                Text = text,
                AutoSize = true,
                Font = Theme.Bold(9f),
                BackColor = Color.White,
                LinkColor = color,
                ActiveLinkColor = Theme.AccentDark,
                LinkBehavior = LinkBehavior.HoverUnderline
            };
            _card.Controls.Add(link);
            int w = link.PreferredWidth;
            link.Location = new Point(_right - w, _y);
            link.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            link.LinkClicked += (s, e) => onClick();
            _right -= w + 12;
        }
    }
}
