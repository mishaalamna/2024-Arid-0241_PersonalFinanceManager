using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceManager.Controls
{
    /// <summary>Pink-to-purple rounded button ("Sign in", "Add income", "Save expense" ...).
    /// Implements IButtonControl so it can be a form's AcceptButton (Enter key).</summary>
    internal class GradientButton : Control, IButtonControl
    {
        private bool _hover;
        private bool _down;

        public DialogResult DialogResult { get; set; }
        public int Radius { get; set; }

        public GradientButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            BackColor = Theme.Bg;          // colour behind the rounded corners
            Font = Theme.Bold(10f);
            Size = new Size(140, 42);
            Radius = 10;
            TabStop = false;
        }

        public void NotifyDefault(bool value) { }

        public void PerformClick()
        {
            if (Enabled && Visible) OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Form form = FindForm();
            if (form != null && DialogResult != DialogResult.None)
                form.DialogResult = DialogResult;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 4 || Height < 4) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color c1 = Theme.Accent, c2 = Theme.Accent2;
            if (!Enabled) { c1 = Color.FromArgb(220, 200, 210); c2 = Color.FromArgb(205, 195, 215); }
            else if (_down) { c1 = ControlPaint.Dark(c1, 0.05f); c2 = ControlPaint.Dark(c2, 0.05f); }
            else if (_hover) { c1 = ControlPaint.Light(c1, 0.15f); c2 = ControlPaint.Light(c2, 0.15f); }

            var rect = new RectangleF(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Ui.RoundRect(rect, Radius))
            using (var brush = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), c1, c2,
                                                        LinearGradientMode.Horizontal))
            {
                g.FillPath(brush, path);
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
