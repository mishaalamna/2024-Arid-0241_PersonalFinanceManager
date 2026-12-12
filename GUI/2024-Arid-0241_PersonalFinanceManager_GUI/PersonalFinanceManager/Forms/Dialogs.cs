using System;
using System.Data;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;
using PersonalFinanceManager.Data;

namespace PersonalFinanceManager.Forms
{
    /// <summary>Add income (exec dbo.addincome) or edit income (exec dbo.updateincome).</summary>
    internal class AddIncomeForm : DialogBase
    {
        private readonly Activity _existing;     // null = add, otherwise edit
        private readonly ComboBox _cboSource;
        private readonly FieldBox _txtAmount;
        private readonly DateTimePicker _dtDate;

        public AddIncomeForm() : this(null) { }

        public AddIncomeForm(Activity existing) : base(existing == null ? "Add income" : "Edit income")
        {
            _existing = existing;
            _cboSource = AddField("Source", Combo(true));
            _cboSource.Items.AddRange(new object[] { "Salary", "Freelancing", "Business", "Tuition", "Allowance", "Part-time work" });
            _txtAmount = AddField("Amount (PKR)", Field(10));
            _dtDate = AddField("Date", DatePicker());
            _dtDate.Value = DateTime.Today;

            if (existing != null)
            {
                _cboSource.Text = existing.Name;
                _txtAmount.Text = existing.Amount.ToString();
                _dtDate.Value = existing.Date;
            }
            AddSaveButton(existing == null ? "Save income" : "Update income", Save);
        }

        private void Save(object sender, EventArgs e)
        {
            string source = _cboSource.Text.Trim();
            int amount;
            if (source.Length == 0) { Ui.Warn("Please enter an income source."); _cboSource.Focus(); return; }
            if (!Ui.TryAmount(_txtAmount.Text, out amount)) { Ui.Warn("Please enter a valid amount (a whole number greater than 0)."); _txtAmount.Focus(); return; }

            try
            {
                if (_existing == null)
                    Repo.AddIncome(Session.UserId, source, amount, _dtDate.Value.Date);
                else
                    Repo.UpdateIncome(_existing.Id, source, amount, _dtDate.Value.Date);
                Ui.Info(_existing == null ? "Income saved." : "Income updated.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
            }
        }
    }

    /// <summary>Edit an expense (exec dbo.updateexpense). New expenses are added on the Transactions page.</summary>
    internal class EditExpenseForm : DialogBase
    {
        private readonly Activity _existing;
        private readonly ComboBox _cboCategory;
        private readonly FieldBox _txtAmount;
        private readonly DateTimePicker _dtDate;

        public EditExpenseForm(Activity existing) : base("Edit expense")
        {
            _existing = existing;
            _cboCategory = AddField("Category", Combo(true));
            try
            {
                foreach (string c in Repo.Categories(Session.UserId)) _cboCategory.Items.Add(c);
            }
            catch (Exception)
            {
                // Suggestions only; the user can still type a category.
            }
            _txtAmount = AddField("Amount (PKR)", Field(10));
            _dtDate = AddField("Date", DatePicker());

            _cboCategory.Text = existing.Name;
            _txtAmount.Text = existing.Amount.ToString();
            _dtDate.Value = existing.Date;
            AddSaveButton("Update expense", Save);
        }

        private void Save(object sender, EventArgs e)
        {
            string category = _cboCategory.Text.Trim();
            int amount;
            if (category.Length == 0) { Ui.Warn("Please enter a category."); _cboCategory.Focus(); return; }
            if (!Ui.TryAmount(_txtAmount.Text, out amount)) { Ui.Warn("Please enter a valid amount (a whole number greater than 0)."); _txtAmount.Focus(); return; }

            try
            {
                Repo.UpdateExpense(_existing.Id, category, amount, _dtDate.Value.Date);
                Ui.Info("Expense updated.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
            }
        }
    }

    /// <summary>Add budget (exec dbo.addbudget) or edit budget (exec dbo.updatebudget).</summary>
    internal class AddBudgetForm : DialogBase
    {
        private readonly int _budgetId;          // 0 = add, otherwise edit
        private readonly ComboBox _cboCategory;
        private readonly FieldBox _txtLimit;
        private readonly ComboBox _cboPeriod;

        public AddBudgetForm() : this(null) { }

        public AddBudgetForm(DataRow existing) : base(existing == null ? "Add budget" : "Edit budget")
        {
            _budgetId = existing == null ? 0 : Convert.ToInt32(existing["budget_id"]);

            _cboCategory = AddField("Category", Combo(true));
            try
            {
                foreach (string c in Repo.Categories(Session.UserId)) _cboCategory.Items.Add(c);
            }
            catch (Exception)
            {
                // Suggestions only; the user can still type a category.
            }
            _txtLimit = AddField("Limit (PKR)", Field(10));
            _cboPeriod = AddField("Period", Combo(false));
            _cboPeriod.Items.AddRange(new object[] { "Monthly", "Weekly", "Yearly" });
            _cboPeriod.SelectedIndex = 0;

            if (existing != null)
            {
                _cboCategory.Text = Convert.ToString(existing["bcategory"]);
                _txtLimit.Text = Convert.ToString(existing["limit_amt"]);
                int i = _cboPeriod.Items.IndexOf(Convert.ToString(existing["period"]));
                _cboPeriod.SelectedIndex = i >= 0 ? i : 0;
            }
            AddSaveButton(existing == null ? "Save budget" : "Update budget", Save);
        }

        private void Save(object sender, EventArgs e)
        {
            string category = _cboCategory.Text.Trim();
            int limit;
            if (category.Length == 0) { Ui.Warn("Please enter a category."); _cboCategory.Focus(); return; }
            if (!Ui.TryAmount(_txtLimit.Text, out limit)) { Ui.Warn("Please enter a valid limit (a whole number greater than 0)."); _txtLimit.Focus(); return; }

            try
            {
                if (Repo.BudgetExists(Session.UserId, category, _budgetId))
                {
                    Ui.Warn("You already have a budget for \"" + category + "\".");
                    return;
                }
                if (_budgetId == 0)
                    Repo.AddBudget(Session.UserId, category, limit, _cboPeriod.Text);
                else
                    Repo.UpdateBudget(_budgetId, category, limit, _cboPeriod.Text);
                Ui.Info(_budgetId == 0 ? "Budget saved." : "Budget updated.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
            }
        }
    }

    /// <summary>Add savings goal (exec dbo.addsavingsgoal) or edit it (exec dbo.updatesavingsgoal).</summary>
    internal class AddSavingsGoalForm : DialogBase
    {
        private readonly int _goalId;            // 0 = add, otherwise edit
        private readonly FieldBox _txtName;
        private readonly FieldBox _txtTarget;
        private readonly FieldBox _txtCurrent;
        private readonly DateTimePicker _dtTarget;

        public AddSavingsGoalForm() : this(null) { }

        public AddSavingsGoalForm(DataRow existing) : base(existing == null ? "Add savings goal" : "Edit savings goal")
        {
            _goalId = existing == null ? 0 : Convert.ToInt32(existing["goal_id"]);

            _txtName = AddField("Goal name", Field(100));
            _txtTarget = AddField("Target amount (PKR)", Field(10));
            _txtCurrent = AddField("Already saved (PKR)", Field(10));
            _txtCurrent.Text = "0";
            _dtTarget = AddField("Target date", DatePicker());

            if (existing == null)
            {
                _dtTarget.MinDate = DateTime.Today.AddDays(1);
                _dtTarget.Value = DateTime.Today.AddYears(1);
            }
            else
            {
                _txtName.Text = Convert.ToString(existing["goalname"]);
                _txtTarget.Text = Convert.ToString(existing["target_amt"]);
                _txtCurrent.Text = Convert.ToString(existing["current_amt"]);
                _dtTarget.Value = Convert.ToDateTime(existing["target_date"]);
            }
            AddSaveButton(existing == null ? "Save goal" : "Update goal", Save);
        }

        private void Save(object sender, EventArgs e)
        {
            string name = _txtName.Text.Trim();
            int target, current;
            if (name.Length == 0) { Ui.Warn("Please enter a goal name."); _txtName.Focus(); return; }
            if (!Ui.TryAmount(_txtTarget.Text, out target)) { Ui.Warn("Please enter a valid target amount (a whole number greater than 0)."); _txtTarget.Focus(); return; }
            if (!Ui.TryAmountOrZero(_txtCurrent.Text, out current)) { Ui.Warn("\"Already saved\" must be 0 or a whole number."); _txtCurrent.Focus(); return; }
            if (_goalId == 0 && current > target) { Ui.Warn("\"Already saved\" cannot be more than the target amount."); _txtCurrent.Focus(); return; }

            try
            {
                if (_goalId == 0)
                    Repo.AddGoal(Session.UserId, name, target, current, _dtTarget.Value.Date);
                else
                    Repo.UpdateGoal(_goalId, name, target, current, _dtTarget.Value.Date);
                Ui.Info(_goalId == 0 ? "Savings goal saved." : "Savings goal updated.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
            }
        }
    }

    /// <summary>"+ Add money" on a savings goal card (exec dbo.addmoneytogoal).</summary>
    internal class AddMoneyForm : DialogBase
    {
        private readonly int _goalId;
        private readonly FieldBox _txtAmount;

        public AddMoneyForm(int goalId, string goalName) : base("Add money to " + goalName)
        {
            _goalId = goalId;
            _txtAmount = AddField("Amount (PKR)", Field(10));
            AddSaveButton("Add money", Save);
        }

        private void Save(object sender, EventArgs e)
        {
            int amount;
            if (!Ui.TryAmount(_txtAmount.Text, out amount)) { Ui.Warn("Please enter a valid amount (a whole number greater than 0)."); _txtAmount.Focus(); return; }

            try
            {
                Repo.AddToGoal(_goalId, amount);
                Ui.Info("Money added to the goal.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
            }
        }
    }
}
