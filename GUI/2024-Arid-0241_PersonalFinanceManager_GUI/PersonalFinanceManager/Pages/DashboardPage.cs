using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;
using PersonalFinanceManager.Data;
using PersonalFinanceManager.Forms;

namespace PersonalFinanceManager.Pages
{
    /// <summary>Screen 2 - Dashboard.</summary>
    internal class DashboardPage : PageBase
    {
        public DashboardPage() : base("Dashboard", "Welcome back, " + Session.Username)
        {
            var btn = new GradientButton { Text = "Add income", Size = new Size(130, 42) };
            btn.Click += (s, e) =>
            {
                using (var f = new AddIncomeForm())
                {
                    if (f.ShowDialog(FindForm()) == DialogResult.OK) Reload();
                }
            };
            AddHeaderRight(btn, 0);
        }

        public override void Reload()
        {
            DataRow summary;
            DataTable budgets, goals;
            List<Activity> recent;
            try
            {
                summary = Repo.Summary(Session.UserId);       // dbo.fn_financialsummary
                budgets = Repo.BudgetStatus(Session.UserId);  // dbo.fn_budgetstatus
                goals = Repo.Goals(Session.UserId);           // dbo.fn_usersavingsgoals
                recent = Repo.Recent(Session.UserId, 10);
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }

            long income = Convert.ToInt64(summary["totalincome"]);
            long expense = Convert.ToInt64(summary["totalexpense"]);
            long balance = Convert.ToInt64(summary["balance"]);

            ClearBody();

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Theme.Bg,
                Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));   // 3 stat cards
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 146));   // budget + goal
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));    // "Recent activity"
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));   // table

            // ---- row 1: balance / income / expenses
            var stats = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
            for (int i = 0; i < 3; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            stats.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            RoundedPanel c1 = Cards.Stat("Current balance", balance, balance < 0 ? Theme.Danger : Theme.Ink);
            RoundedPanel c2 = Cards.Stat("Total income", income, Theme.Income);
            RoundedPanel c3 = Cards.Stat("Total expenses", expense, Theme.Expense);
            c1.Dock = c2.Dock = c3.Dock = DockStyle.Fill;
            c1.Margin = new Padding(0, 0, 11, 16);
            c2.Margin = new Padding(5, 0, 6, 16);
            c3.Margin = new Padding(11, 0, 0, 16);
            stats.Controls.Add(c1, 0, 0);
            stats.Controls.Add(c2, 1, 0);
            stats.Controls.Add(c3, 2, 0);

            // ---- row 2: first budget + first savings goal
            var cards = new List<Control>
            {
                budgets.Rows.Count > 0
                    ? Cards.Budget(budgets.Rows[0], null, null)
                    : Cards.Empty("No budgets yet", "Open the Budgets page to add a monthly limit."),
                goals.Rows.Count > 0
                    ? Cards.Goal(goals.Rows[0], null, null, null)
                    : Cards.Empty("No savings goals yet", "Open the Savings goals page to add one.")
            };
            TableLayoutPanel cardRow = Ui.CardGrid(cards, 130);
            cardRow.Dock = DockStyle.Fill;

            // ---- row 3: heading
            Label heading = Ui.MakeLabel("Recent activity", Theme.Bold(12f), Theme.Ink, Theme.Bg, 0, 0);
            heading.Margin = new Padding(0, 6, 0, 0);

            // ---- row 4: table
            var tableCard = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 10, 16, 12), Margin = Padding.Empty };
            if (recent.Count == 0)
            {
                tableCard.Controls.Add(Ui.MakeLabel("No income or expenses yet.", Theme.Regular(9.5f), Theme.Muted, Color.White, 20, 20));
            }
            else
            {
                DataGridView grid = Ui.MakeActivityGrid();
                foreach (Activity a in recent) Ui.AddActivityRow(grid, a);
                tableCard.Controls.Add(grid);
            }

            layout.Controls.Add(stats, 0, 0);
            layout.Controls.Add(cardRow, 0, 1);
            layout.Controls.Add(heading, 0, 2);
            layout.Controls.Add(tableCard, 0, 3);
            Body.Controls.Add(layout);
        }
    }
}
