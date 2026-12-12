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
    /// <summary>Screen 5 - Savings goals.</summary>
    internal class SavingsGoalsPage : PageBase
    {
        public SavingsGoalsPage() : base("Savings goals", "Progress toward your targets")
        {
            Body.AutoScroll = true;

            var btn = new GradientButton { Text = "Add savings goal", Size = new Size(160, 42) };
            btn.Click += (s, e) =>
            {
                using (var f = new AddSavingsGoalForm())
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
                dt = Repo.Goals(Session.UserId);   // dbo.fn_usersavingsgoals + dbo.fn_savingsprogress
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }

            ClearBody();

            var cards = new List<Control>();
            foreach (DataRow r in dt.Rows) cards.Add(Cards.Goal(r, AddMoney, EditGoal, DeleteGoal));
            if (cards.Count == 0)
                cards.Add(Cards.Empty("No savings goals yet", "Click \"Add savings goal\" to create one."));

            Body.Controls.Add(Ui.CardGrid(cards, 130));
        }

        private void AddMoney(int goalId, string goalName)
        {
            using (var f = new AddMoneyForm(goalId, goalName))
            {
                // Rebuild after the link's click event has finished (the link is inside the card we rebuild).
                if (f.ShowDialog(FindForm()) == DialogResult.OK) BeginInvoke((Action)Reload);
            }
        }

        private void EditGoal(DataRow goal)
        {
            using (var f = new AddSavingsGoalForm(goal))
            {
                if (f.ShowDialog(FindForm()) == DialogResult.OK) BeginInvoke((Action)Reload);
            }
        }

        private void DeleteGoal(DataRow goal)
        {
            string name = Convert.ToString(goal["goalname"]);
            if (!Ui.Confirm("Delete the savings goal \"" + name + "\"?")) return;

            try
            {
                Repo.DeleteGoal(Convert.ToInt32(goal["goal_id"]));   // exec dbo.deletesavingsgoal
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }
            Ui.Info("Savings goal deleted.");
            BeginInvoke((Action)Reload);
        }
    }
}
