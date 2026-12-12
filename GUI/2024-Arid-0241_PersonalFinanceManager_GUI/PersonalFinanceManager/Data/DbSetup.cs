using System;
using System.Data.SqlClient;

namespace PersonalFinanceManager.Data
{
    /// <summary>
    /// Creates the functions and stored procedures the app needs, but only the ones
    /// that are missing from the PersonalFinanceManager database. Objects that already
    /// exist are left untouched. Runs once when the app starts.
    /// The same code is in Database/2024-Arid-0241_PersonalFinanceManager_Complete.sql.
    /// </summary>
    internal static class DbSetup
    {
        private static readonly string[][] Objects =
        {
            new[] { "fn_totalincome", @"create or alter function dbo.fn_totalincome (@user_id int)
returns bigint
as
begin
    declare @total bigint
    select @total = isnull(sum(convert(bigint, iamount)), 0)
    from dbo.income
    where user_id = @user_id
    return @total
end" },
            new[] { "fn_totalexpense", @"create or alter function dbo.fn_totalexpense (@user_id int)
returns bigint
as
begin
    declare @total bigint
    select @total = isnull(sum(convert(bigint, amount)), 0)
    from dbo.expense
    where user_id = @user_id
    return @total
end" },
            new[] { "fn_userbalance", @"create or alter function dbo.fn_userbalance (@user_id int)
returns bigint
as
begin
    return dbo.fn_totalincome(@user_id) - dbo.fn_totalexpense(@user_id)
end" },
            new[] { "fn_savingsprogress", @"create or alter function dbo.fn_savingsprogress (@goal_id int)
returns decimal(6,2)
as
begin
    declare @progress decimal(6,2)
    select @progress =
        case
            when target_amt <= 0 then 0
            when current_amt >= target_amt then 100
            else convert(decimal(6,2), current_amt * 100.0 / target_amt)
        end
    from dbo.savings_goal
    where goal_id = @goal_id
    return isnull(@progress, 0)
end" },
            new[] { "fn_categoryspent", @"create or alter function dbo.fn_categoryspent
(
    @user_id int,
    @category varchar(100),
    @month int,
    @year int
)
returns bigint
as
begin
    if @month not between 1 and 12 return 0

    declare @total bigint
    select @total = isnull(sum(convert(bigint, amount)), 0)
    from dbo.expense
    where user_id = @user_id
      and category = @category
      and month(date) = @month
      and year(date) = @year
    return @total
end" },
            new[] { "fn_expensesbydate", @"create or alter function dbo.fn_expensesbydate (@user_id int, @startdate date, @enddate date)
returns table
as
return
(
    select exp_id, user_id, category, amount, date
    from dbo.expense
    where user_id = @user_id
      and @startdate <= @enddate
      and date >= @startdate
      and date <= @enddate
)" },
            new[] { "fn_incomebydate", @"create or alter function dbo.fn_incomebydate (@user_id int, @startdate date, @enddate date)
returns table
as
return
(
    select inc_id, user_id, source, iamount, idate
    from dbo.income
    where user_id = @user_id
      and @startdate <= @enddate
      and idate >= @startdate
      and idate <= @enddate
)" },
            new[] { "fn_usersavingsgoals", @"create or alter function dbo.fn_usersavingsgoals (@user_id int)
returns table
as
return
(
    select goal_id, user_id, goalname, target_amt, current_amt,
           target_amt - current_amt as amountremaining,
           target_date
    from dbo.savings_goal
    where user_id = @user_id
)" },
            new[] { "fn_searchtransactions", @"create or alter function dbo.fn_searchtransactions
(
    @user_id int,
    @text varchar(100),
    @startdate date,
    @enddate date
)
returns table
as
return
(
    select exp_id as id, date as tdate, category as name, 'Expense' as type, amount
    from dbo.expense
    where user_id = @user_id
      and @startdate <= @enddate
      and date between @startdate and @enddate
      and (isnull(@text, '') = '' or category like '%' + @text + '%')
    union all
    select inc_id, idate, source, 'Income', iamount
    from dbo.income
    where user_id = @user_id
      and @startdate <= @enddate
      and idate between @startdate and @enddate
      and (isnull(@text, '') = '' or source like '%' + @text + '%')
)" },
            new[] { "fn_financialsummary", @"create or alter function dbo.fn_financialsummary (@user_id int)
returns @result table
(
    user_id int,
    totalincome bigint,
    totalexpense bigint,
    balance bigint
)
as
begin
    declare @income bigint, @expense bigint

    select @income = isnull(sum(convert(bigint, iamount)), 0)
    from dbo.income where user_id = @user_id

    select @expense = isnull(sum(convert(bigint, amount)), 0)
    from dbo.expense where user_id = @user_id

    insert into @result (user_id, totalincome, totalexpense, balance)
    values (@user_id, @income, @expense, @income - @expense)

    return
end" },
            new[] { "fn_budgetstatus", @"create or alter function dbo.fn_budgetstatus (@user_id int)
returns @result table
(
    budget_id int,
    bcategory varchar(100),
    limit_amt int,
    totalspent bigint,
    remainingamount bigint,
    budgetstatus varchar(20)
)
as
begin
    insert into @result (budget_id, bcategory, limit_amt, totalspent, remainingamount, budgetstatus)
    select
        b.budget_id,
        b.bcategory,
        b.limit_amt,
        isnull(sum(convert(bigint, e.amount)), 0),
        convert(bigint, b.limit_amt) - isnull(sum(convert(bigint, e.amount)), 0),
        case
            when isnull(sum(convert(bigint, e.amount)), 0) > b.limit_amt then 'over budget'
            else 'within budget'
        end
    from dbo.budget b
    left join dbo.expense e
        on e.user_id = b.user_id
       and e.category = b.bcategory
       and month(e.date) = month(getdate())
       and year(e.date) = year(getdate())
    where b.user_id = @user_id
    group by b.budget_id, b.bcategory, b.limit_amt
    return
end" },
            new[] { "fn_usertransactions", @"create or alter function dbo.fn_usertransactions (@user_id int)
returns @result table
(
    trans_id int, budget_id int, goal_id int, type varchar(100),
    tamount int, tdate date, note varchar(300)
)
as
begin
    insert into @result (trans_id, budget_id, goal_id, type, tamount, tdate, note)
    select t.trans_id, t.budget_id, t.goal_id, t.type, t.tamount, t.tdate, t.note
    from dbo.transactions t
    inner join dbo.budget b       on t.budget_id = b.budget_id
    inner join dbo.savings_goal g on t.goal_id = g.goal_id
    where b.user_id = @user_id and g.user_id = @user_id
    return
end" },
            new[] { "fn_monthlyreport", @"create or alter function dbo.fn_monthlyreport (@user_id int, @year int)
returns @result table
(
    monthno int,
    monthname varchar(10),
    income bigint,
    expense bigint,
    savings bigint
)
as
begin
    declare @m int = 1
    while @m <= 12
    begin
        insert into @result (monthno, monthname, income, expense, savings)
        values (@m, datename(month, datefromparts(@year, @m, 1)), 0, 0, 0)
        set @m = @m + 1
    end

    update r
    set income = isnull((select sum(convert(bigint, iamount)) from dbo.income
                         where user_id = @user_id and year(idate) = @year and month(idate) = r.monthno), 0),
        expense = isnull((select sum(convert(bigint, amount)) from dbo.expense
                          where user_id = @user_id and year(date) = @year and month(date) = r.monthno), 0)
    from @result r

    update @result set savings = income - expense
    return
end" },
            new[] { "adduser", @"create or alter procedure dbo.adduser
    @user_id int,
    @username varchar(50),
    @password varchar(20),
    @role varchar(30) = 'User'
as
begin
    set nocount on
    if exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('a user with this id already exists.', 16, 1) return end
    if ltrim(rtrim(isnull(@username, ''))) = ''
    begin raiserror('username is required.', 16, 1) return end
    if exists (select 1 from dbo.users where username = @username)
    begin raiserror('this username is already taken.', 16, 1) return end
    if len(isnull(@password, '')) < 6
    begin raiserror('password must be at least 6 characters.', 16, 1) return end
    if @role not in ('User', 'Admin')
    begin raiserror('role must be User or Admin.', 16, 1) return end

    insert into dbo.users (user_id, username, password, role)
    values (@user_id, @username, @password, @role)
    print 'user added successfully.'
end" },
            new[] { "addexpense", @"create or alter procedure dbo.addexpense
    @exp_id int, @user_id int, @category varchar(100), @amount int, @date date
as
begin
    set nocount on
    if not exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('the specified user does not exist.', 16, 1) return end
    if exists (select 1 from dbo.expense where exp_id = @exp_id)
    begin raiserror('an expense with this id already exists.', 16, 1) return end
    if ltrim(rtrim(isnull(@category, ''))) = ''
    begin raiserror('category is required.', 16, 1) return end
    if @amount <= 0
    begin raiserror('amount must be greater than zero.', 16, 1) return end

    insert into dbo.expense (exp_id, user_id, category, amount, date)
    values (@exp_id, @user_id, @category, @amount, @date)
    print 'expense added successfully.'
end" },
            new[] { "updateexpense", @"create or alter procedure dbo.updateexpense
    @exp_id int, @category varchar(100), @amount int, @date date
as
begin
    set nocount on
    if not exists (select 1 from dbo.expense where exp_id = @exp_id)
    begin raiserror('expense not found. nothing was updated.', 16, 1) return end
    if ltrim(rtrim(isnull(@category, ''))) = ''
    begin raiserror('category is required.', 16, 1) return end
    if @amount <= 0
    begin raiserror('amount must be greater than zero.', 16, 1) return end

    update dbo.expense
    set category = @category, amount = @amount, date = @date
    where exp_id = @exp_id
    print 'expense updated successfully.'
end" },
            new[] { "deleteexpense", @"create or alter procedure dbo.deleteexpense
    @exp_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.expense where exp_id = @exp_id)
    begin raiserror('expense not found. nothing was deleted.', 16, 1) return end

    delete from dbo.expense where exp_id = @exp_id
    print 'expense deleted successfully.'
end" },
            new[] { "addincome", @"create or alter procedure dbo.addincome
    @inc_id int, @user_id int, @source varchar(100), @iamount int, @idate date
as
begin
    set nocount on
    if not exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('the specified user does not exist.', 16, 1) return end
    if exists (select 1 from dbo.income where inc_id = @inc_id)
    begin raiserror('an income with this id already exists.', 16, 1) return end
    if ltrim(rtrim(isnull(@source, ''))) = ''
    begin raiserror('income source is required.', 16, 1) return end
    if @iamount <= 0
    begin raiserror('amount must be greater than zero.', 16, 1) return end

    insert into dbo.income (inc_id, user_id, source, iamount, idate)
    values (@inc_id, @user_id, @source, @iamount, @idate)
    print 'income added successfully.'
end" },
            new[] { "updateincome", @"create or alter procedure dbo.updateincome
    @inc_id int, @source varchar(100), @iamount int, @idate date
as
begin
    set nocount on
    if not exists (select 1 from dbo.income where inc_id = @inc_id)
    begin raiserror('income not found. nothing was updated.', 16, 1) return end
    if ltrim(rtrim(isnull(@source, ''))) = ''
    begin raiserror('income source is required.', 16, 1) return end
    if @iamount <= 0
    begin raiserror('amount must be greater than zero.', 16, 1) return end

    update dbo.income
    set source = @source, iamount = @iamount, idate = @idate
    where inc_id = @inc_id
    print 'income updated successfully.'
end" },
            new[] { "deleteincome", @"create or alter procedure dbo.deleteincome
    @inc_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.income where inc_id = @inc_id)
    begin raiserror('income not found. nothing was deleted.', 16, 1) return end

    delete from dbo.income where inc_id = @inc_id
    print 'income deleted successfully.'
end" },
            new[] { "addbudget", @"create or alter procedure dbo.addbudget
    @budget_id int, @user_id int, @bcategory varchar(100), @limit_amt int, @period varchar(50)
as
begin
    set nocount on
    if not exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('the specified user does not exist.', 16, 1) return end
    if exists (select 1 from dbo.budget where budget_id = @budget_id)
    begin raiserror('a budget with this id already exists.', 16, 1) return end
    if ltrim(rtrim(isnull(@bcategory, ''))) = ''
    begin raiserror('category is required.', 16, 1) return end
    if exists (select 1 from dbo.budget where user_id = @user_id and bcategory = @bcategory)
    begin raiserror('this user already has a budget for this category.', 16, 1) return end
    if @limit_amt <= 0
    begin raiserror('limit must be greater than zero.', 16, 1) return end
    if @period not in ('Monthly', 'Weekly', 'Yearly')
    begin raiserror('period must be Monthly, Weekly or Yearly.', 16, 1) return end

    insert into dbo.budget (budget_id, user_id, bcategory, limit_amt, period)
    values (@budget_id, @user_id, @bcategory, @limit_amt, @period)
    print 'budget added successfully.'
end" },
            new[] { "updatebudget", @"create or alter procedure dbo.updatebudget
    @budget_id int, @bcategory varchar(100), @limit_amt int, @period varchar(50)
as
begin
    set nocount on
    declare @user_id int
    select @user_id = user_id from dbo.budget where budget_id = @budget_id

    if @user_id is null
    begin raiserror('budget not found. nothing was updated.', 16, 1) return end
    if ltrim(rtrim(isnull(@bcategory, ''))) = ''
    begin raiserror('category is required.', 16, 1) return end
    if exists (select 1 from dbo.budget
               where user_id = @user_id and bcategory = @bcategory and budget_id <> @budget_id)
    begin raiserror('this user already has another budget for this category.', 16, 1) return end
    if @limit_amt <= 0
    begin raiserror('limit must be greater than zero.', 16, 1) return end
    if @period not in ('Monthly', 'Weekly', 'Yearly')
    begin raiserror('period must be Monthly, Weekly or Yearly.', 16, 1) return end

    update dbo.budget
    set bcategory = @bcategory, limit_amt = @limit_amt, period = @period
    where budget_id = @budget_id
    print 'budget updated successfully.'
end" },
            new[] { "deletebudget", @"create or alter procedure dbo.deletebudget
    @budget_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.budget where budget_id = @budget_id)
    begin raiserror('budget not found. nothing was deleted.', 16, 1) return end
    if exists (select 1 from dbo.transactions where budget_id = @budget_id)
    begin raiserror('this budget has transactions linked to it and cannot be deleted.', 16, 1) return end

    delete from dbo.budget where budget_id = @budget_id
    print 'budget deleted successfully.'
end" },
            new[] { "addsavingsgoal", @"create or alter procedure dbo.addsavingsgoal
    @goal_id int, @user_id int, @goalname varchar(100),
    @target_amt int, @current_amt int, @target_date date
as
begin
    set nocount on
    if not exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('the specified user does not exist.', 16, 1) return end
    if exists (select 1 from dbo.savings_goal where goal_id = @goal_id)
    begin raiserror('a savings goal with this id already exists.', 16, 1) return end
    if ltrim(rtrim(isnull(@goalname, ''))) = ''
    begin raiserror('goal name is required.', 16, 1) return end
    if @target_amt <= 0
    begin raiserror('target amount must be greater than zero.', 16, 1) return end
    if @current_amt < 0 or @current_amt > @target_amt
    begin raiserror('current amount must be between 0 and the target amount.', 16, 1) return end
    if @target_date <= cast(getdate() as date)
    begin raiserror('target date must be in the future.', 16, 1) return end

    insert into dbo.savings_goal (goal_id, user_id, goalname, target_amt, current_amt, target_date)
    values (@goal_id, @user_id, @goalname, @target_amt, @current_amt, @target_date)
    print 'savings goal added successfully.'
end" },
            new[] { "updatesavingsgoal", @"create or alter procedure dbo.updatesavingsgoal
    @goal_id int, @goalname varchar(100), @target_amt int, @current_amt int, @target_date date
as
begin
    set nocount on
    if not exists (select 1 from dbo.savings_goal where goal_id = @goal_id)
    begin raiserror('savings goal not found. nothing was updated.', 16, 1) return end
    if ltrim(rtrim(isnull(@goalname, ''))) = ''
    begin raiserror('goal name is required.', 16, 1) return end
    if @target_amt <= 0
    begin raiserror('target amount must be greater than zero.', 16, 1) return end
    if @current_amt < 0
    begin raiserror('current amount cannot be negative.', 16, 1) return end

    update dbo.savings_goal
    set goalname = @goalname, target_amt = @target_amt,
        current_amt = @current_amt, target_date = @target_date
    where goal_id = @goal_id
    print 'savings goal updated successfully.'
end" },
            new[] { "deletesavingsgoal", @"create or alter procedure dbo.deletesavingsgoal
    @goal_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.savings_goal where goal_id = @goal_id)
    begin raiserror('savings goal not found. nothing was deleted.', 16, 1) return end
    if exists (select 1 from dbo.transactions where goal_id = @goal_id)
    begin raiserror('this goal has transactions linked to it and cannot be deleted.', 16, 1) return end

    delete from dbo.savings_goal where goal_id = @goal_id
    print 'savings goal deleted successfully.'
end" },
            new[] { "addmoneytogoal", @"create or alter procedure dbo.addmoneytogoal
    @goal_id int, @amount int
as
begin
    set nocount on
    if not exists (select 1 from dbo.savings_goal where goal_id = @goal_id)
    begin raiserror('savings goal not found.', 16, 1) return end
    if @amount <= 0
    begin raiserror('amount must be greater than zero.', 16, 1) return end

    update dbo.savings_goal
    set current_amt = current_amt + @amount
    where goal_id = @goal_id
    print 'money added to savings goal.'
end" },
            new[] { "addtransaction", @"create or alter procedure dbo.addtransaction
    @trans_id int, @budget_id int, @goal_id int, @type varchar(100),
    @tamount int, @tdate date, @note varchar(300)
as
begin
    set nocount on
    if not exists (select 1 from dbo.budget where budget_id = @budget_id)
    begin raiserror('the specified budget does not exist.', 16, 1) return end
    if not exists (select 1 from dbo.savings_goal where goal_id = @goal_id)
    begin raiserror('the specified savings goal does not exist.', 16, 1) return end
    if (select user_id from dbo.budget where budget_id = @budget_id)
       <> (select user_id from dbo.savings_goal where goal_id = @goal_id)
    begin raiserror('the budget and the goal belong to different users.', 16, 1) return end
    if exists (select 1 from dbo.transactions where trans_id = @trans_id)
    begin raiserror('a transaction with this id already exists.', 16, 1) return end
    if @type not in ('Saving', 'Withdrawal')
    begin raiserror('type must be Saving or Withdrawal.', 16, 1) return end
    if @tamount <= 0
    begin raiserror('amount must be greater than zero.', 16, 1) return end

    insert into dbo.transactions (trans_id, budget_id, goal_id, type, tamount, tdate, note)
    values (@trans_id, @budget_id, @goal_id, @type, @tamount, @tdate, @note)
    print 'transaction added successfully.'
end" },
            new[] { "getfinancialsummary", @"create or alter procedure dbo.getfinancialsummary
    @user_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('the specified user does not exist.', 16, 1) return end

    select u.user_id, u.username, s.totalincome, s.totalexpense, s.balance
    from dbo.users u
    cross apply dbo.fn_financialsummary(u.user_id) s
    where u.user_id = @user_id
end" },
            new[] { "getbudgetstatus", @"create or alter procedure dbo.getbudgetstatus
    @user_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('the specified user does not exist.', 16, 1) return end

    select * from dbo.fn_budgetstatus(@user_id)
end" },
        };

        public static void EnsureObjects()
        {
            using (var con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                foreach (string[] obj in Objects)
                {
                    using (var check = new SqlCommand("select object_id(@n)", con))
                    {
                        check.Parameters.AddWithValue("@n", "dbo." + obj[0]);
                        if (check.ExecuteScalar() != DBNull.Value) continue;   // already exists
                    }
                    using (var create = new SqlCommand(obj[1], con))
                    {
                        create.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
