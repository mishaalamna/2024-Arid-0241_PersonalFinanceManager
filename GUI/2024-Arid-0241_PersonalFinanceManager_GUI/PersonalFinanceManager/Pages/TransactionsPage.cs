using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;
using PersonalFinanceManager.Data;
using PersonalFinanceManager.Forms;

namespace PersonalFinanceManager.Pages
{
    /// <summary>Screen 3 - Transactions list (date range + filter) and "Add expense" panel.</summary>
    internal class TransactionsPage : PageBase
    {
        private readonly DateTimePicker _dtFrom;
        private readonly DateTimePicker _dtTo;
        private readonly PillToggle _pillAll, _pillIncome, _pillExpense;
        private readonly DataGridView _grid;
        private readonly FieldBox _txtSearch;
        private readonly Timer _searchTimer = new Timer { Interval = 350 };
        private readonly Label _emptyLabel;

        private readonly ComboBox _cboCategory;
        private readonly FieldBox _txtAmount;
        private readonly DateTimePicker _dtExpense;

        private string _filter = "All";   // All | Income | Expense

        public TransactionsPage() : base("Transactions", "")
        {
            // ---------------- header: date range (instead of subtitle) + filter pills
            SubtitleLabel.Visible = false;
            Header.Height = 84;

            DateTime today = DateTime.Today;
            _dtFrom = MakeDatePicker(new DateTime(today.Year, today.Month, 1).AddMonths(-3));
            _dtTo = MakeDatePicker(today);
            _dtFrom.Location = new Point(0, 44);
            _dtTo.Location = new Point(150, 44);
            Header.Controls.Add(_dtFrom);
            Header.Controls.Add(Ui.MakeLabel("to", Theme.Regular(9f), Theme.Muted, Theme.Bg, 128, 48));
            Header.Controls.Add(_dtTo);
            _dtFrom.ValueChanged += (s, e) => LoadGrid();
            _dtTo.ValueChanged += (s, e) => LoadGrid();

            // Search box (dbo.fn_searchtransactions). Waits a moment after typing stops.
            Header.Controls.Add(Ui.MakeLabel("Search", Theme.Regular(9f), Theme.Muted, Theme.Bg, 296, 48));
            _txtSearch = new FieldBox { Location = new Point(350, 40), Size = new Size(190, 34), MaxLength = 100, CornerColor = Theme.Bg };
            Header.Controls.Add(_txtSearch);
            _txtSearch.Box.TextChanged += (s, e) => { _searchTimer.Stop(); _searchTimer.Start(); };
            _searchTimer.Tick += (s, e) => { _searchTimer.Stop(); LoadGrid(); };

            _pillExpense = new PillToggle { Text = "Expenses", Size = new Size(88, 32) };
            _pillIncome = new PillToggle { Text = "Income", Size = new Size(78, 32) };
            _pillAll = new PillToggle { Text = "All", Size = new Size(54, 32), Selected = true };
            AddHeaderRight(_pillExpense, 0);
            AddHeaderRight(_pillIncome, 88 + 8);
            AddHeaderRight(_pillAll, 88 + 8 + 78 + 8);
            _pillAll.Click += (s, e) => SetFilter("All");
            _pillIncome.Click += (s, e) => SetFilter("Income");
            _pillExpense.Click += (s, e) => SetFilter("Expense");

            // ---------------- body: table on the left, add-expense card on the right
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Theme.Bg };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 316f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var tableCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 16, 0),
                Padding = new Padding(16, 10, 16, 12)
            };
            _grid = Ui.MakeActivityGrid();
            _emptyLabel = Ui.MakeLabel("No transactions in this period.", Theme.Regular(9.5f), Theme.Muted, Color.White, 20, 60);
            _emptyLabel.Visible = false;
            tableCard.Controls.Add(_emptyLabel);
            tableCard.Controls.Add(_grid);
            _emptyLabel.BringToFront();
            AddRowMenu();

            var right = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Theme.Bg };
            var addCard = new RoundedPanel { Dock = DockStyle.Top, Height = 318 };
            right.Controls.Add(addCard);

            const int w = 316 - 40;
            addCard.Controls.Add(Ui.MakeLabel("Add expense", Theme.Bold(11f), Theme.Ink, Color.White, 20, 18));

            addCard.Controls.Add(Ui.MakeLabel("Category", Theme.Regular(9f), Theme.Muted, Color.White, 20, 52));
            _cboCategory = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDown,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Regular(10.5f),
                MaxLength = 100,
                Location = new Point(20, 72),
                Width = w
            };
            addCard.Controls.Add(_cboCategory);

            addCard.Controls.Add(Ui.MakeLabel("Amount (PKR)", Theme.Regular(9f), Theme.Muted, Color.White, 20, 112));
            _txtAmount = new FieldBox { Location = new Point(20, 132), Size = new Size(w, 40), MaxLength = 10 };
            addCard.Controls.Add(_txtAmount);

            addCard.Controls.Add(Ui.MakeLabel("Date", Theme.Regular(9f), Theme.Muted, Color.White, 20, 184));
            _dtExpense = MakeDatePicker(today);
            _dtExpense.Font = Theme.Regular(10.5f);
            _dtExpense.Location = new Point(20, 204);
            _dtExpense.Width = w;
            addCard.Controls.Add(_dtExpense);

            var btnSave = new GradientButton
            {
                Text = "Save expense",
                Location = new Point(20, 252),
                Size = new Size(w, 44),
                BackColor = Color.White
            };
            btnSave.Click += (s, e) => SaveExpense();
            addCard.Controls.Add(btnSave);

            layout.Controls.Add(tableCard, 0, 0);
            layout.Controls.Add(right, 1, 0);
            Body.Controls.Add(layout);
        }

        private static DateTimePicker MakeDatePicker(DateTime value)
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "d MMM yyyy",
                Font = Theme.Regular(9f),
                Width = 120,
                Value = value
            };
        }

        public override void Reload()
        {
            try
            {
                string typed = _cboCategory.Text;
                _cboCategory.Items.Clear();
                foreach (string c in Repo.Categories(Session.UserId)) _cboCategory.Items.Add(c);
                _cboCategory.Text = typed;
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }
            LoadGrid();
        }

        private void SetFilter(string filter)
        {
            _filter = filter;
            _pillAll.Selected = filter == "All";
            _pillIncome.Selected = filter == "Income";
            _pillExpense.Selected = filter == "Expense";
            LoadGrid();
        }

        private void LoadGrid()
        {
            _grid.Rows.Clear();

            DateTime from = _dtFrom.Value.Date, to = _dtTo.Value.Date;
            if (from > to)
            {
                _emptyLabel.Text = "The start date must be before the end date.";
                _emptyLabel.Visible = true;
                return;
            }

            List<Activity> items;
            try
            {
                // dbo.fn_searchtransactions (empty search text = everything)
                items = Repo.Search(Session.UserId, _txtSearch.Text.Trim(), from, to);
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }

            if (_filter != "All") items = items.Where(a => a.Type == _filter).ToList();
            foreach (Activity a in items) Ui.AddActivityRow(_grid, a);
            _grid.ClearSelection();

            _emptyLabel.Text = _txtSearch.Text.Trim().Length > 0
                ? "No transactions match your search."
                : "No transactions in this period.";
            _emptyLabel.Visible = items.Count == 0;
        }

        private void SaveExpense()
        {
            string category = _cboCategory.Text.Trim();
            int amount;

            if (category.Length == 0)
            {
                Ui.Warn("Please enter a category.");
                _cboCategory.Focus();
                return;
            }
            if (!Ui.TryAmount(_txtAmount.Text, out amount))
            {
                Ui.Warn("Please enter a valid amount (a whole number greater than 0).");
                _txtAmount.Focus();
                return;
            }

            try
            {
                Repo.AddExpense(Session.UserId, category, amount, _dtExpense.Value.Date);   // exec dbo.addexpense
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }

            _cboCategory.Text = "";
            _txtAmount.Text = "";
            _dtExpense.Value = DateTime.Today;
            Reload();
            Ui.Info("Expense saved.");
        }

        /// <summary>The selected row as an Activity, or null.</summary>
        private Activity SelectedActivity()
        {
            if (_grid.SelectedRows.Count == 0) return null;
            DataGridViewRow row = _grid.SelectedRows[0];
            string amountText = Convert.ToString(row.Cells["Amount"].Value);
            long amount;
            long.TryParse(amountText.Replace("+", "").Replace("-", "").Replace("PKR", "").Replace(",", "").Trim(), out amount);
            return new Activity
            {
                Id = Convert.ToInt32(row.Cells["Id"].Value),
                Date = DateTime.ParseExact(Convert.ToString(row.Cells["Date"].Value), "d MMM yyyy",
                                           System.Globalization.CultureInfo.InvariantCulture),
                Name = Convert.ToString(row.Cells["Name"].Value),
                Type = Convert.ToString(row.Cells["Type"].Value),
                Amount = amount
            };
        }

        /// <summary>Right-click a row -> Edit / Delete. Double-click a row -> Edit.</summary>
        private void AddRowMenu()
        {
            var menu = new ContextMenuStrip();
            ToolStripItem edit = menu.Items.Add("Edit");
            ToolStripItem delete = menu.Items.Add("Delete");
            _grid.ContextMenuStrip = menu;

            _grid.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    _grid.ClearSelection();
                    _grid.Rows[e.RowIndex].Selected = true;
                }
            };
            menu.Opening += (s, e) => { if (_grid.SelectedRows.Count == 0) e.Cancel = true; };

            edit.Click += (s, e) => EditSelected();
            delete.Click += (s, e) => DeleteSelected();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };
        }

        private void EditSelected()
        {
            Activity a = SelectedActivity();
            if (a == null) return;

            Form f = a.IsIncome ? (Form)new AddIncomeForm(a) : new EditExpenseForm(a);   // updateincome / updateexpense
            using (f)
            {
                if (f.ShowDialog(FindForm()) == DialogResult.OK) Reload();
            }
        }

        private void DeleteSelected()
        {
            Activity a = SelectedActivity();
            if (a == null) return;

            string what = a.IsIncome ? "income" : "expense";
            if (!Ui.Confirm("Delete this " + what + "?\n\n" + a.Name + "  " + Ui.Pkr(a.Amount) + "  (" + Ui.FormatDate(a.Date) + ")"))
                return;

            try
            {
                if (a.IsIncome) Repo.DeleteIncome(a.Id);     // exec dbo.deleteincome
                else Repo.DeleteExpense(a.Id);               // exec dbo.deleteexpense
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }
            Ui.Info(a.IsIncome ? "Income deleted." : "Expense deleted.");
            Reload();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _searchTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}
