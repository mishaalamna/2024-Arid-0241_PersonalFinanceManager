using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace PersonalFinanceManager.Data
{
    /// <summary>
    /// Every database call the app makes. Uses the functions and stored procedures
    /// from your Functions.sql and Procedures.sql scripts.
    /// </summary>
    internal static class Repo
    {
        // ------------------------------------------------------------------ users

        /// <summary>Returns the user row, or null if username/password is wrong.
        /// The password check is case-sensitive.</summary>
        public static DataRow Login(string username, string password)
        {
            DataTable dt = Db.Query(
                "select User_id, Username from dbo.Users " +
                "where Username = @u and Password collate Latin1_General_CS_AS = @p",
                Db.P("@u", username), Db.P("@p", password));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool UsernameExists(string username)
        {
            object n = Db.Scalar("select count(*) from dbo.Users where Username = @u", Db.P("@u", username));
            return Convert.ToInt32(n) > 0;
        }

        public static void CreateUser(string username, string password)
        {
            int id = Db.NextId("Users", "User_id");
            Db.ExecProc("dbo.adduser",
                Db.P("@user_id", id),
                Db.P("@username", username),
                Db.P("@password", password),
                Db.P("@role", "User"));
        }

        // ------------------------------------------------------------------ dashboard

        /// <summary>dbo.fn_financialsummary -> totalincome, totalexpense, balance.</summary>
        public static DataRow Summary(int userId)
        {
            DataTable dt = Db.Query(
                "select totalincome, totalexpense, balance from dbo.fn_financialsummary(@u)",
                Db.P("@u", userId));
            return dt.Rows[0];
        }

        /// <summary>dbo.fn_budgetstatus -> spending of the current month per budget.</summary>
        public static DataTable BudgetStatus(int userId)
        {
            return Db.Query(
                "select budget_id, bcategory, limit_amt, totalspent, remainingamount, budgetstatus " +
                "from dbo.fn_budgetstatus(@u) order by budget_id",
                Db.P("@u", userId));
        }

        /// <summary>dbo.fn_usersavingsgoals + dbo.fn_savingsprogress.</summary>
        public static DataTable Goals(int userId)
        {
            return Db.Query(
                "select goal_id, goalname, target_amt, current_amt, amountremaining, target_date, " +
                "       dbo.fn_savingsprogress(goal_id) as progress " +
                "from dbo.fn_usersavingsgoals(@u) order by target_date, goal_id",
                Db.P("@u", userId));
        }

        /// <summary>Latest incomes and expenses together, newest first.</summary>
        public static List<Activity> Recent(int userId, int top)
        {
            DataTable dt = Db.Query(
                "select top (@n) id, tdate, name, type, amount from ( " +
                "  select exp_id as id, [date] as tdate, category as name, 'Expense' as type, amount " +
                "  from dbo.expense where user_id = @u " +
                "  union all " +
                "  select inc_id, idate, source, 'Income', iamount " +
                "  from dbo.income where user_id = @u " +
                ") x order by tdate desc, id desc",
                Db.P("@n", top), Db.P("@u", userId));

            var list = new List<Activity>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Activity
                {
                    Id = Convert.ToInt32(r["id"]),
                    Date = Convert.ToDateTime(r["tdate"]),
                    Name = Convert.ToString(r["name"]),
                    Type = Convert.ToString(r["type"]),
                    Amount = Convert.ToInt64(r["amount"])
                });
            }
            return list;
        }

        // ------------------------------------------------------------------ transactions

        /// <summary>dbo.fn_expensesbydate + dbo.fn_incomebydate, newest first.</summary>
        public static List<Activity> Between(int userId, DateTime from, DateTime to)
        {
            var list = new List<Activity>();

            DataTable exp = Db.Query(
                "select exp_id, category, amount, [date] from dbo.fn_expensesbydate(@u, @s, @e)",
                Db.P("@u", userId), Db.PDate("@s", from), Db.PDate("@e", to));
            foreach (DataRow r in exp.Rows)
            {
                list.Add(new Activity
                {
                    Id = Convert.ToInt32(r["exp_id"]),
                    Date = Convert.ToDateTime(r["date"]),
                    Name = Convert.ToString(r["category"]),
                    Type = "Expense",
                    Amount = Convert.ToInt64(r["amount"])
                });
            }

            DataTable inc = Db.Query(
                "select inc_id, source, iamount, idate from dbo.fn_incomebydate(@u, @s, @e)",
                Db.P("@u", userId), Db.PDate("@s", from), Db.PDate("@e", to));
            foreach (DataRow r in inc.Rows)
            {
                list.Add(new Activity
                {
                    Id = Convert.ToInt32(r["inc_id"]),
                    Date = Convert.ToDateTime(r["idate"]),
                    Name = Convert.ToString(r["source"]),
                    Type = "Income",
                    Amount = Convert.ToInt64(r["iamount"])
                });
            }

            return list.OrderByDescending(a => a.Date).ThenByDescending(a => a.Id).ToList();
        }

        /// <summary>Categories the user already uses (budgets + expenses), for the drop-downs.</summary>
        public static List<string> Categories(int userId)
        {
            DataTable dt = Db.Query(
                "select bcategory as c from dbo.budget where user_id = @u " +
                "union select category from dbo.expense where user_id = @u " +
                "order by 1",
                Db.P("@u", userId));
            var list = new List<string>();
            foreach (DataRow r in dt.Rows) list.Add(Convert.ToString(r["c"]));
            return list;
        }

        /// <summary>dbo.fn_searchtransactions: incomes and expenses whose category / source
        /// contains the search text, newest first.</summary>
        public static List<Activity> Search(int userId, string text, DateTime from, DateTime to)
        {
            DataTable dt = Db.Query(
                "select id, tdate, name, type, amount " +
                "from dbo.fn_searchtransactions(@u, @t, @s, @e) order by tdate desc, id desc",
                Db.P("@u", userId), Db.P("@t", text ?? ""), Db.PDate("@s", from), Db.PDate("@e", to));

            var list = new List<Activity>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Activity
                {
                    Id = Convert.ToInt32(r["id"]),
                    Date = Convert.ToDateTime(r["tdate"]),
                    Name = Convert.ToString(r["name"]),
                    Type = Convert.ToString(r["type"]),
                    Amount = Convert.ToInt64(r["amount"])
                });
            }
            return list;
        }

        /// <summary>exec dbo.addexpense</summary>
        public static void AddExpense(int userId, string category, int amount, DateTime date)
        {
            int id = Db.NextId("Expense", "Exp_id");
            Db.ExecProc("dbo.addexpense",
                Db.P("@exp_id", id),
                Db.P("@user_id", userId),
                Db.P("@category", category),
                Db.P("@amount", amount),
                Db.PDate("@date", date));
        }

        /// <summary>exec dbo.updateexpense</summary>
        public static void UpdateExpense(int expenseId, string category, int amount, DateTime date)
        {
            Db.ExecProc("dbo.updateexpense",
                Db.P("@exp_id", expenseId),
                Db.P("@category", category),
                Db.P("@amount", amount),
                Db.PDate("@date", date));
        }

        /// <summary>exec dbo.deleteexpense</summary>
        public static void DeleteExpense(int expenseId)
        {
            Db.ExecProc("dbo.deleteexpense", Db.P("@exp_id", expenseId));
        }

        /// <summary>exec dbo.addincome</summary>
        public static void AddIncome(int userId, string source, int amount, DateTime date)
        {
            int id = Db.NextId("Income", "Inc_id");
            Db.ExecProc("dbo.addincome",
                Db.P("@inc_id", id),
                Db.P("@user_id", userId),
                Db.P("@source", source),
                Db.P("@iamount", amount),
                Db.PDate("@idate", date));
        }

        /// <summary>exec dbo.updateincome</summary>
        public static void UpdateIncome(int incomeId, string source, int amount, DateTime date)
        {
            Db.ExecProc("dbo.updateincome",
                Db.P("@inc_id", incomeId),
                Db.P("@source", source),
                Db.P("@iamount", amount),
                Db.PDate("@idate", date));
        }

        /// <summary>exec dbo.deleteincome</summary>
        public static void DeleteIncome(int incomeId)
        {
            Db.ExecProc("dbo.deleteincome", Db.P("@inc_id", incomeId));
        }

        // ------------------------------------------------------------------ budgets

        /// <summary>One budget row (for the Edit budget dialog), or null.</summary>
        public static DataRow GetBudget(int userId, int budgetId)
        {
            DataTable dt = Db.Query(
                "select budget_id, bcategory, limit_amt, period from dbo.budget " +
                "where budget_id = @b and user_id = @u",
                Db.P("@b", budgetId), Db.P("@u", userId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>True if the user has a budget for this category (other than <paramref name="exceptBudgetId"/>).</summary>
        public static bool BudgetExists(int userId, string category, int exceptBudgetId = 0)
        {
            object n = Db.Scalar(
                "select count(*) from dbo.budget where user_id = @u and bcategory = @c and budget_id <> @b",
                Db.P("@u", userId), Db.P("@c", category), Db.P("@b", exceptBudgetId));
            return Convert.ToInt32(n) > 0;
        }

        /// <summary>exec dbo.addbudget</summary>
        public static void AddBudget(int userId, string category, int limit, string period)
        {
            int id = Db.NextId("Budget", "Budget_id");
            Db.ExecProc("dbo.addbudget",
                Db.P("@budget_id", id),
                Db.P("@user_id", userId),
                Db.P("@bcategory", category),
                Db.P("@limit_amt", limit),
                Db.P("@period", period));
        }

        /// <summary>exec dbo.updatebudget</summary>
        public static void UpdateBudget(int budgetId, string category, int limit, string period)
        {
            Db.ExecProc("dbo.updatebudget",
                Db.P("@budget_id", budgetId),
                Db.P("@bcategory", category),
                Db.P("@limit_amt", limit),
                Db.P("@period", period));
        }

        /// <summary>exec dbo.deletebudget</summary>
        public static void DeleteBudget(int budgetId)
        {
            Db.ExecProc("dbo.deletebudget", Db.P("@budget_id", budgetId));
        }

        // ------------------------------------------------------------------ savings goals

        /// <summary>exec dbo.addsavingsgoal</summary>
        public static void AddGoal(int userId, string name, int target, int current, DateTime targetDate)
        {
            int id = Db.NextId("Savings_Goal", "Goal_id");
            Db.ExecProc("dbo.addsavingsgoal",
                Db.P("@goal_id", id),
                Db.P("@user_id", userId),
                Db.P("@goalname", name),
                Db.P("@target_amt", target),
                Db.P("@current_amt", current),
                Db.PDate("@target_date", targetDate));
        }

        /// <summary>exec dbo.updatesavingsgoal</summary>
        public static void UpdateGoal(int goalId, string name, int target, int current, DateTime targetDate)
        {
            Db.ExecProc("dbo.updatesavingsgoal",
                Db.P("@goal_id", goalId),
                Db.P("@goalname", name),
                Db.P("@target_amt", target),
                Db.P("@current_amt", current),
                Db.PDate("@target_date", targetDate));
        }

        /// <summary>exec dbo.deletesavingsgoal</summary>
        public static void DeleteGoal(int goalId)
        {
            Db.ExecProc("dbo.deletesavingsgoal", Db.P("@goal_id", goalId));
        }

        /// <summary>exec dbo.addmoneytogoal</summary>
        public static void AddToGoal(int goalId, int amount)
        {
            Db.ExecProc("dbo.addmoneytogoal", Db.P("@goal_id", goalId), Db.P("@amount", amount));
        }
    }
}
