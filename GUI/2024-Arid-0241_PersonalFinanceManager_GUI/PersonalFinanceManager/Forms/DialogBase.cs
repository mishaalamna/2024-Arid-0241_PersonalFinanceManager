using System;
using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;

namespace PersonalFinanceManager.Forms
{
    /// <summary>Small white pop-up with fields stacked vertically and a Save button.</summary>
    internal class DialogBase : Form
    {
        private const int W = 380;
        private int _y;

        public DialogBase(string title)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = Theme.Regular(9.5f);
            ClientSize = new Size(W, 200);

            Controls.Add(Ui.MakeLabel(title, Theme.Bold(14f), Theme.Ink, Color.White, 22, 18));
            _y = 64;
        }

        protected T AddField<T>(string label, T control) where T : Control
        {
            Controls.Add(Ui.MakeLabel(label, Theme.Regular(9f), Theme.Muted, Color.White, 24, _y));
            _y += 22;
            control.Location = new Point(24, _y);
            control.Width = W - 48;
            Controls.Add(control);
            _y += control.Height + 14;
            return control;
        }

        protected void AddSaveButton(string text, EventHandler onSave)
        {
            var btn = new GradientButton
            {
                Text = text,
                Location = new Point(24, _y + 6),
                Size = new Size(W - 48, 42),
                BackColor = Color.White
            };
            btn.Click += onSave;
            Controls.Add(btn);
            AcceptButton = btn;
            ClientSize = new Size(W, _y + 6 + 42 + 24);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        // ---- field factories

        protected static ComboBox Combo(bool editable)
        {
            return new ComboBox
            {
                DropDownStyle = editable ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Regular(10.5f),
                MaxLength = editable ? 100 : 0
            };
        }

        protected static FieldBox Field(int maxLength)
        {
            return new FieldBox { Size = new Size(W - 48, 40), MaxLength = maxLength };
        }

        protected static DateTimePicker DatePicker()
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "d MMM yyyy",
                Font = Theme.Regular(10.5f)
            };
        }
    }
}
