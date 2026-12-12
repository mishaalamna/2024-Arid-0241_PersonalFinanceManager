using System;
using System.Data;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;
using PersonalFinanceManager.Data;

namespace PersonalFinanceManager.Forms
{
    /// <summary>Screen 1 - Sign in.</summary>
    internal class LoginForm : AuthFormBase
    {
        private readonly FieldBox _txtUser;
        private readonly FieldBox _txtPass;

        public LoginForm() : base("Personal Finance Manager - Sign in")
        {
            AddTitle("Sign in", "Personal Finance Manager");
            _txtUser = AddInput("Username", false, 50);
            _txtPass = AddInput("Password", true, 20);
            GradientButton btn = AddMainButton("Sign in");
            LinkLabel link = AddFooterLink("New here?", "Create account");

            btn.Click += (s, e) => SignIn();
            link.LinkClicked += (s, e) => OpenSignUp();
            Shown += (s, e) => _txtUser.Focus();
        }

        private void SignIn()
        {
            string user = _txtUser.Text.Trim();
            string pass = _txtPass.Text;

            if (user.Length == 0 || pass.Length == 0)
            {
                Ui.Warn("Please enter your username and password.");
                return;
            }

            DataRow row;
            try
            {
                Cursor = Cursors.WaitCursor;
                row = Repo.Login(user, pass);
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (row == null)
            {
                Ui.Warn("Incorrect username or password.");
                _txtPass.Text = "";
                _txtPass.Focus();
                return;
            }

            Session.UserId = Convert.ToInt32(row["User_id"]);
            Session.Username = Convert.ToString(row["Username"]);

            var main = new MainForm();
            main.FormClosed += (s, e) =>
            {
                if (main.LoggedOut)
                {
                    Session.Clear();
                    _txtPass.Text = "";
                    Show();
                    _txtPass.Focus();
                }
                else
                {
                    Close();   // closing the main window exits the app
                }
            };
            Hide();
            main.Show();
        }

        private void OpenSignUp()
        {
            using (var f = new SignUpForm())
            {
                f.StartPosition = FormStartPosition.Manual;
                f.Location = Location;
                f.Size = Size;
                Hide();
                DialogResult result = f.ShowDialog();
                Show();
                if (result == DialogResult.OK)
                {
                    _txtUser.Text = f.CreatedUsername;
                    _txtPass.Text = "";
                    _txtPass.Focus();
                }
            }
        }
    }
}
