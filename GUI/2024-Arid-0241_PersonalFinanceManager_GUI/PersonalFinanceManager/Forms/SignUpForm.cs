using System;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;
using PersonalFinanceManager.Data;

namespace PersonalFinanceManager.Forms
{
    /// <summary>Screen 6 - Create account.</summary>
    internal class SignUpForm : AuthFormBase
    {
        private readonly FieldBox _txtUser;
        private readonly FieldBox _txtPass;
        private readonly FieldBox _txtConfirm;

        public string CreatedUsername { get; private set; }

        public SignUpForm() : base("Personal Finance Manager - Create account")
        {
            ShowInTaskbar = true;

            AddTitle("Create account", "Start tracking your money");
            _txtUser = AddInput("Username", false, 50);      // Users.Username varchar(50)
            _txtPass = AddInput("Password", true, 20);       // Users.Password varchar(20)
            _txtConfirm = AddInput("Confirm password", true, 20);
            GradientButton btn = AddMainButton("Create account");
            LinkLabel link = AddFooterLink("Already have an account?", "Sign in");

            btn.Click += (s, e) => CreateAccount();
            link.LinkClicked += (s, e) => { DialogResult = DialogResult.Cancel; };
            Shown += (s, e) => _txtUser.Focus();
        }

        private void CreateAccount()
        {
            string user = _txtUser.Text.Trim();
            string pass = _txtPass.Text;

            if (user.Length < 3)
            {
                Ui.Warn("Username must be at least 3 characters.");
                _txtUser.Focus();
                return;
            }
            if (pass.Length < 6)
            {
                Ui.Warn("Password must be at least 6 characters.");
                _txtPass.Focus();
                return;
            }
            if (pass != _txtConfirm.Text)
            {
                Ui.Warn("Passwords do not match.");
                _txtConfirm.Text = "";
                _txtConfirm.Focus();
                return;
            }

            try
            {
                if (Repo.UsernameExists(user))
                {
                    Ui.Warn("That username is already taken. Please choose another one.");
                    _txtUser.Focus();
                    return;
                }
                Repo.CreateUser(user, pass);
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }

            Ui.Info("Account created. You can sign in now.");
            CreatedUsername = user;
            DialogResult = DialogResult.OK;
        }
    }
}
