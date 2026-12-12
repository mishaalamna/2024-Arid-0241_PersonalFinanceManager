using System;
using System.Windows.Forms;
using PersonalFinanceManager.Controls;
using PersonalFinanceManager.Data;
using PersonalFinanceManager.Forms;

namespace PersonalFinanceManager
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Make sure the functions and stored procedures exist in the
            // PersonalFinanceManager database (only missing ones are created).
            try
            {
                DbSetup.EnsureObjects();
            }
            catch (Exception ex)
            {
                Ui.DbError(ex);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
