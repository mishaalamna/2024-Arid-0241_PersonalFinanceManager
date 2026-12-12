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
    /// <summary>Screen 4 - Budgets.</summary>
    internal class BudgetsPage : PageBase
    {
        public BudgetsPage() : base("Budgets", "Monthly limits by category")
        {
            Body.AutoScroll = true;

            var btn = new GradientButton { Text = "Add budget", Size = new Size(130, 42) };
            btn.Click += (s, e) =>
            {
                using (var f = new AddBudgetForm())
                {
                    if (f.ShowDialog(FindForm()) == DialogResult.OK) Reload();
                }
            };
            AddHeaderRight(btn, 0);
        }

        public override void Reload()
        {
            DataTable dt;
            try
            {
                dt = Repo.BudgetStatus(Session.UserId);   // dbo.fn_budgetstatus
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }

            ClearBody();

            var note = Ui.MakeLabel(
                "Spent = this month's expenses whose category matches the budget category.",
                Theme.Regular(8.5f), Theme.Muted, Theme.Bg, 0, 0);
            note.Dock = DockStyle.Top;
            note.Padding = new Padding(2, 2, 0, 0);

            var cards = new List<Control>();
            foreach (DataRow r in dt.Rows) cards.Add(Cards.Budget(r, EditBudget, DeleteBudget));
            if (cards.Count == 0)
                cards.Add(Cards.Empty("No budgets yet", "Click \"Add budget\" to set a monthly limit."));

            // Docked Top: the last one added goes on top -> cards first, note under them.
            Body.Controls.Add(note);
            Body.Controls.Add(Ui.CardGrid(cards, 130));
        }

        // The links are inside the cards that Reload rebuilds, so the rebuild
        // runs after the click event has finished (BeginInvoke).

        private void EditBudget(DataRow statusRow)
        {
            DataRow budget;
            try
            {
                budget = Repo.GetBudget(Session.UserId, Convert.ToInt32(statusRow["budget_id"]));
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }
            if (budget == null) { Ui.Warn("This budget no longer exists."); BeginInvoke((Action)Reload); return; }

            using (var f = new AddBudgetForm(budget))
            {
                if (f.ShowDialog(FindForm()) == DialogResult.OK) BeginInvoke((Action)Reload);
            }
        }

        private void DeleteBudget(DataRow statusRow)
        {
            string category = Convert.ToString(statusRow["bcategory"]);
            if (!Ui.Confirm("Delete the budget for \"" + category + "\"?")) return;

            try
            {
                Repo.DeleteBudget(Convert.ToInt32(statusRow["budget_id"]));   // exec dbo.deletebudget
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }
            Ui.Info("Budget deleted.");
            BeginInvoke((Action)Reload);
        }
    }
}
