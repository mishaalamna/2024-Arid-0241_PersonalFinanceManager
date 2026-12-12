using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using PersonalFinanceManager.Data;

namespace PersonalFinanceManager.Controls
{
    /// <summary>Shared helpers for drawing, formatting and building common controls.</summary>
    internal static class Ui
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private const string AppTitle = "Personal Finance Manager";

        // ------------------------------------------------------------------ drawing

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Height) d = r.Height;
            if (d > r.Width) d = r.Width;
            if (d <= 0f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ------------------------------------------------------------------ formatting

        public static string Pkr(long value)
        {
            return "PKR " + value.ToString("N0", Inv);
        }

        public static string Num(long value)
        {
            return value.ToString("N0", Inv);
        }

        public static string FormatDate(DateTime d)
        {
            return d.ToString("d MMM yyyy", Inv);
        }

        /// <summary>Parses "2,500" / "2500" into a whole number greater than 0.</summary>
        public static bool TryAmount(string text, out int value)
        {
            value = 0;
            string s = (text ?? "").Replace(",", "").Replace("PKR", "").Trim();
            return int.TryParse(s, NumberStyles.Integer, Inv, out value) && value > 0;
        }

        /// <summary>Same as TryAmount but 0 is allowed (empty counts as 0).</summary>
        public static bool TryAmountOrZero(string text, out int value)
        {
            value = 0;
            string s = (text ?? "").Replace(",", "").Replace("PKR", "").Trim();
            if (s.Length == 0) return true;
            return int.TryParse(s, NumberStyles.Integer, Inv, out value) && value >= 0;
        }

        // ------------------------------------------------------------------ messages

        public static void Warn(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void DbError(Exception ex)
        {
            MessageBox.Show(
                "Something went wrong while talking to the database.\n\n" + ex.Message +
                "\n\nIf this is a connection error, check the connection string in Data\\Db.cs.",
                AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }

        // ------------------------------------------------------------------ builders

        public static Label MakeLabel(string text, Font font, Color fore, Color back, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = fore,
                BackColor = back,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        /// <summary>Adds an auto-size label whose right edge sits <paramref name="rightGap"/> px from the parent's right edge.</summary>
        public static Label AddRightLabel(Control parent, string text, Font font, Color fore, int y, int rightGap)
        {
            var lbl = MakeLabel(text, font, fore, Color.White, 0, y);
            parent.Controls.Add(lbl);
            lbl.Location = new Point(parent.Width - rightGap - lbl.PreferredWidth, y);
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            return lbl;
        }

        /// <summary>Two cards per row, like the Budgets and Savings goals screens.</summary>
        public static TableLayoutPanel CardGrid(IList<Control> cards, int cardHeight)
        {
            int rows = (cards.Count + 1) / 2;
            var table = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = Math.Max(rows, 1),
                Dock = DockStyle.Top,
                Height = rows * (cardHeight + 16),
                BackColor = Theme.Bg,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            for (int r = 0; r < rows; r++)
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, cardHeight + 16));

            for (int i = 0; i < cards.Count; i++)
            {
                Control c = cards[i];
                c.Dock = DockStyle.Fill;
                c.Margin = (i % 2 == 0) ? new Padding(0, 0, 8, 16) : new Padding(8, 0, 0, 16);
                table.Controls.Add(c, i % 2, i / 2);
            }
            return table;
        }

        /// <summary>Table with Date / Category / Type / Amount columns.</summary>
        public static DataGridView MakeActivityGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Border,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = Theme.Regular(9.5f)
            };
            g.RowTemplate.Height = 38;

            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Muted;
            g.ColumnHeadersDefaultCellStyle.Font = Theme.Bold(9f);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Theme.Ink;
            g.DefaultCellStyle.SelectionBackColor = Theme.Soft;
            g.DefaultCellStyle.SelectionForeColor = Theme.Ink;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            g.Columns.Add("Id", "Id");
            g.Columns.Add("Date", "Date");
            g.Columns.Add("Name", "Category / source");
            g.Columns.Add("Type", "Type");
            g.Columns.Add("Amount", "Amount");

            g.Columns["Id"].Visible = false;
            g.Columns["Date"].FillWeight = 25;
            g.Columns["Name"].FillWeight = 35;
            g.Columns["Type"].FillWeight = 20;
            g.Columns["Amount"].FillWeight = 20;
            g.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["Amount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["Amount"].DefaultCellStyle.Font = Theme.Bold(9.5f);

            foreach (DataGridViewColumn col in g.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            // Do not start with the first row highlighted.
            g.DataBindingComplete += (s, e) => g.ClearSelection();
            g.VisibleChanged += (s, e) => g.ClearSelection();

            return g;
        }

        public static void AddActivityRow(DataGridView grid, Activity a)
        {
            string amount = (a.IsIncome ? "+" : "-") + Pkr(a.Amount);
            int i = grid.Rows.Add(a.Id, FormatDate(a.Date), a.Name, a.Type, amount);
            Color c = a.IsIncome ? Theme.Income : Theme.Expense;
            grid.Rows[i].Cells["Amount"].Style.ForeColor = c;
            grid.Rows[i].Cells["Amount"].Style.SelectionForeColor = c;
        }
    }
}
