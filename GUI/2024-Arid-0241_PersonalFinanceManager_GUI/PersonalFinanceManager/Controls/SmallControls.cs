using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceManager.Controls
{
    /// <summary>Thin rounded progress bar with a pink gradient.</summary>
    internal class PinkProgress : Control
    {
        private double _value;
        private bool _danger;

        public PinkProgress()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Height = 8;
        }

        /// <summary>0 - 100</summary>
        public double Value
        {
            get { return _value; }
            set { _value = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        /// <summary>Red bar (used for "Over budget").</summary>
        public bool Danger
        {
            get { return _danger; }
            set { _danger = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 4 || Height < 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float r = (Height - 1) / 2f;

            using (GraphicsPath track = Ui.RoundRect(new RectangleF(0, 0, Width - 1, Height - 1), r))
            using (var b = new SolidBrush(Theme.Track))
                g.FillPath(b, track);

            if (_value <= 0) return;

            float w = (float)((Width - 1) * _value / 100.0);
            if (w < Height) w = Height;
            Color c1 = _danger ? Theme.Danger : Theme.Accent;
            Color c2 = _danger ? Color.FromArgb(185, 28, 28) : Theme.Accent2;

            using (GraphicsPath fill = Ui.RoundRect(new RectangleF(0, 0, w, Height - 1), r))
            using (var brush = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), c1, c2,
                                                        LinearGradientMode.Horizontal))
                g.FillPath(brush, fill);
        }
    }

    /// <summary>Small pill label ("Within budget", "40%").</summary>
    internal class Badge : Control
    {
        public Color FillColor { get; set; }

        public Badge()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            FillColor = Theme.Soft;
            ForeColor = Theme.AccentDark;
            Font = Theme.Bold(8f);
        }

        private void FitToText()
        {
            Size s = TextRenderer.MeasureText(Text ?? "", Font);
            Size = new Size(s.Width + 14, s.Height + 6);
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); FitToText(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); FitToText(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Ui.RoundRect(new RectangleF(0, 0, Width - 1, Height - 1), (Height - 1) / 2f))
            using (var b = new SolidBrush(FillColor))
                g.FillPath(b, p);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>Sidebar menu item (Dashboard, Transactions, ...).</summary>
    internal class NavItem : Control
    {
        private bool _selected;
        private bool _hover;
        private readonly Font _boldFont = Theme.Bold(10f);

        public NavItem()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            BackColor = Color.White;
            Font = Theme.Regular(10f);
            Size = new Size(182, 40);
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _boldFont.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_selected || _hover)
            {
                using (GraphicsPath p = Ui.RoundRect(new RectangleF(0, 0, Width - 1, Height - 1), 8))
                using (var b = new SolidBrush(_selected ? Theme.Soft : Theme.Hover))
                    g.FillPath(b, p);
            }

            TextRenderer.DrawText(g, Text, _selected ? _boldFont : Font,
                new Rectangle(14, 0, Width - 14, Height),
                _selected ? Theme.AccentDark : Theme.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Round filter button (All / Income / Expenses).</summary>
    internal class PillToggle : Control
    {
        private bool _selected;

        public PillToggle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            BackColor = Theme.Bg;
            Font = Theme.Regular(9f);
            Size = new Size(80, 32);
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Ui.RoundRect(rect, (Height - 1) / 2f))
            {
                if (_selected)
                {
                    using (var b = new SolidBrush(Theme.Accent)) g.FillPath(b, p);
                }
                else
                {
                    using (var b = new SolidBrush(Color.White)) g.FillPath(b, p);
                    using (var pen = new Pen(Color.FromArgb(225, 210, 218))) g.DrawPath(pen, p);
                }
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, _selected ? Color.White : Theme.Ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>Text box with a rounded border (the inputs on the Sign in screen).</summary>
    internal class FieldBox : UserControl
    {
        public readonly TextBox Box;

        /// <summary>Colour behind the rounded corners. White by default (box inside a white card).</summary>
        public Color CornerColor { get; set; } = Color.White;

        public FieldBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Size = new Size(280, 40);
            Cursor = Cursors.IBeam;

            Box = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = Theme.Regular(10.5f),
                BackColor = Color.White,
                ForeColor = Theme.Ink
            };
            Controls.Add(Box);

            Box.GotFocus += (s, e) => Invalidate();
            Box.LostFocus += (s, e) => Invalidate();
            Click += (s, e) => Box.Focus();
        }

        [Browsable(true)]
        public override string Text
        {
            get { return Box == null ? "" : Box.Text; }
            set { if (Box != null) Box.Text = value; }
        }

        public bool Password
        {
            get { return Box.UseSystemPasswordChar; }
            set { Box.UseSystemPasswordChar = value; }
        }

        public int MaxLength
        {
            get { return Box.MaxLength; }
            set { Box.MaxLength = value; }
        }

        public new void Focus() { Box.Focus(); }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (Box == null) return;
            Box.SetBounds(12, (Height - Box.Height) / 2, Math.Max(10, Width - 24), Box.Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (Box == null) return;

            // Colour outside the rounded corners (white inside cards, pink on the page).
            g.Clear(CornerColor);
            Color border = Box.Focused ? Theme.Accent : Color.FromArgb(228, 214, 222);
            using (GraphicsPath p = Ui.RoundRect(rect, 8))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(border, Box.Focused ? 1.5f : 1f))
            {
                g.FillPath(fill, p);
                g.DrawPath(pen, p);
            }
        }
    }
}
