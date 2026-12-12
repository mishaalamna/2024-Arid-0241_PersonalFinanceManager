


if db_id('PersonalFinanceManager') is null
    create database PersonalFinanceManager
go

use PersonalFinanceManager
go


if object_id('dbo.Users', 'U') is null
create table Users
(
    User_id  int         not null primary key,
    Username varchar(50) not null,
    Password varchar(20) not null,
    Role     varchar(30) not null
)
go

if object_id('dbo.Expense', 'U') is null
create table Expense
(
    Exp_id   int          not null primary key,
    User_id  int          not null foreign key references Users(User_id),
    Category varchar(100) not null,
    Amount   int          not null,
    Date     date         not null
)
go

if object_id('dbo.Income', 'U') is null
create table Income
(
    Inc_id  int          not null primary key,
    User_id int          not null foreign key references Users(User_id),
    Source  varchar(100) not null,
    IAmount int          not null,
    IDate   date         not null
)
go

if object_id('dbo.Budget', 'U') is null
create table Budget
(
    Budget_id int          not null primary key,
    User_id   int          not null foreign key references Users(User_id),
    BCategory varchar(100) not null,
    Limit_amt int          not null,
    Period    varchar(50)
)
go

if object_id('dbo.Savings_Goal', 'U') is null
create table Savings_Goal
(
    Goal_id     int          not null primary key,
    User_id     int          not null foreign key references Users(User_id),
    GoalName    varchar(100) not null,
    Target_amt  int          not null,
    Current_amt int          not null,
    Target_date date         not null
)
go

if object_id('dbo.Transactions', 'U') is null
create table Transactions
(
    Trans_id  int          not null primary key,
    Budget_id int          not null foreign key references Budget(Budget_id),
    Goal_id   int          not null foreign key references Savings_Goal(Goal_id),
    Type      varchar(100),
    TAmount   int          not null,
    TDate     date         not null,
    Note      varchar(300)
)
go


if not exists (select 1 from Users)
begin
    insert into Users (User_id, Username, Password, Role) values
    (1, 'Ali Khan', 'Ali123', 'User'),
    (2, 'Ayesha Ahmed', 'Ayesha123', 'User'),
    (3, 'Usman Malik', 'Usman123', 'User'),
    (4, 'Fatima Noor', 'Fatima123', 'User'),
    (5, 'Hamza Shah', 'Hamza123', 'User'),
    (6, 'Mishaal Amna', 'Mishaal123', 'User'),
    (7, 'Hassan Raza', 'Hassan123', 'User'),
    (8, 'Zainab Ali', 'Zainab123', 'User'),
    (9, 'Bilal Hussain', 'Bilal123', 'User'),
    (10, 'Sara Khan', 'Sara123', 'User'),
    (11, 'Ahmed Raza', 'Ahmed123', 'User'),
    (12, 'Hira Iqbal', 'Hira123', 'User'),
    (13, 'Talha Javed', 'Talha123', 'User'),
    (14, 'Maryam Aslam', 'Maryam123', 'User'),
    (15, 'Danish Sheikh', 'Danish123', 'User'),
    (16, 'Sana Tariq', 'Sana123', 'User'),
    (17, 'Omer Farooq', 'Omer123', 'User'),
    (18, 'Laiba Hassan', 'Laiba123', 'User'),
    (19, 'Ahmad Ali', 'Ahmad123', 'User'),
    (20, 'Iqra Shah', 'Iqra123', 'User')
end
go

if not exists (select 1 from Expense)
begin
    insert into Expense (Exp_id, User_id, Category, Amount, Date) values
    (1, 1, 'Groceries', 8500, '2026-09-01'),
    (2, 2, 'Transport', 3500, '2026-09-02'),
    (3, 3, 'Electricity Bill', 7200, '2026-09-03'),
    (4, 4, 'Shopping', 6500, '2026-09-04'),
    (5, 5, 'Internet Bill', 2500, '2026-09-05'),
    (6, 6, 'University', 5000, '2026-09-06'),
    (7, 7, 'Groceries', 9200, '2026-09-07'),
    (8, 8, 'Mobile Bill', 1800, '2026-09-08'),
    (9, 9, 'Fuel', 6000, '2026-09-09'),
    (10, 10, 'Medical', 4500, '2026-09-10'),
    (11, 11, 'Restaurant', 3200, '2026-09-11'),
    (12, 12, 'Clothing', 7500, '2026-09-12'),
    (13, 13, 'Transport', 2800, '2026-09-13'),
    (14, 14, 'Household', 5500, '2026-09-14'),
    (15, 15, 'Education', 4000, '2026-09-15'),
    (16, 16, 'Food', 4500, '2026-09-16'),
    (17, 17, 'Fuel', 5500, '2026-09-17'),
    (18, 18, 'Books', 3800, '2026-09-18'),
    (19, 19, 'Electricity Bill', 6800, '2026-09-19'),
    (20, 20, 'Shopping', 7200, '2026-09-20')
end
go

if not exists (select 1 from Income)
begin
    insert into Income (Inc_id, User_id, Source, IAmount, IDate) values
    (1, 1, 'Salary', 85000, '2026-09-01'),
    (2, 2, 'Freelancing', 65000, '2026-09-02'),
    (3, 3, 'Salary', 95000, '2026-09-03'),
    (4, 4, 'Tuition', 40000, '2026-09-04'),
    (5, 5, 'Business', 120000, '2026-09-05'),
    (6, 6, 'Freelancing', 55000, '2026-09-06'),
    (7, 7, 'Salary', 75000, '2026-09-07'),
    (8, 8, 'Allowance', 30000, '2026-09-08'),
    (9, 9, 'Salary', 90000, '2026-09-09'),
    (10, 10, 'Freelancing', 60000, '2026-09-10'),
    (11, 11, 'Salary', 100000, '2026-09-11'),
    (12, 12, 'Tuition', 35000, '2026-09-12'),
    (13, 13, 'Business', 110000, '2026-09-13'),
    (14, 14, 'Salary', 80000, '2026-09-14'),
    (15, 15, 'Freelancing', 70000, '2026-09-15'),
    (16, 16, 'Salary', 78000, '2026-09-16'),
    (17, 17, 'Business', 95000, '2026-09-17'),
    (18, 18, 'Freelancing', 58000, '2026-09-18'),
    (19, 19, 'Salary', 88000, '2026-09-19'),
    (20, 20, 'Tuition', 45000, '2026-09-20')
end
go

if not exists (select 1 from Budget)
begin
    insert into Budget (Budget_id, User_id, BCategory, Limit_amt, Period) values
    (1, 1, 'Groceries', 15000, 'Monthly'),
    (2, 2, 'Transport', 8000, 'Monthly'),
    (3, 3, 'Bills', 20000, 'Monthly'),
    (4, 4, 'Shopping', 10000, 'Monthly'),
    (5, 5, 'Food', 12000, 'Monthly'),
    (6, 6, 'Education', 10000, 'Monthly'),
    (7, 7, 'Groceries', 18000, 'Monthly'),
    (8, 8, 'Mobile', 5000, 'Monthly'),
    (9, 9, 'Fuel', 12000, 'Monthly'),
    (10, 10, 'Medical', 10000, 'Monthly'),
    (11, 11, 'Entertainment', 8000, 'Monthly'),
    (12, 12, 'Clothing', 12000, 'Monthly'),
    (13, 13, 'Transport', 7000, 'Monthly'),
    (14, 14, 'Household', 10000, 'Monthly'),
    (15, 15, 'Education', 9000, 'Monthly'),
    (16, 16, 'Food', 10000, 'Monthly'),
    (17, 17, 'Fuel', 10000, 'Monthly'),
    (18, 18, 'Education', 8000, 'Monthly'),
    (19, 19, 'Bills', 15000, 'Monthly'),
    (20, 20, 'Shopping', 12000, 'Monthly')
end
go

if not exists (select 1 from Savings_Goal)
begin
    insert into Savings_Goal (Goal_id, User_id, GoalName, Target_amt, Current_amt, Target_date) values
    (1, 1, 'New Laptop', 180000, 75000, '2027-03-01'),
    (2, 2, 'Emergency Fund', 200000, 90000, '2027-01-01'),
    (3, 3, 'Car', 1500000, 350000, '2028-06-01'),
    (4, 4, 'Education', 300000, 120000, '2027-08-01'),
    (5, 5, 'Business Fund', 500000, 200000, '2027-12-01'),
    (6, 6, 'New Phone', 150000, 60000, '2027-02-01'),
    (7, 7, 'House Fund', 2000000, 450000, '2029-01-01'),
    (8, 8, 'Umrah', 350000, 100000, '2027-11-01'),
    (9, 9, 'Motorcycle', 250000, 80000, '2027-05-01'),
    (10, 10, 'Emergency Fund', 250000, 110000, '2027-04-01'),
    (11, 11, 'Wedding Fund', 800000, 250000, '2028-01-01'),
    (12, 12, 'Laptop', 200000, 85000, '2027-06-01'),
    (13, 13, 'Car', 1800000, 400000, '2028-12-01'),
    (14, 14, 'Home Renovation', 600000, 150000, '2027-10-01'),
    (15, 15, 'Higher Education', 500000, 180000, '2028-03-01'),
    (16, 16, 'New Laptop', 220000, 95000, '2027-07-01'),
    (17, 17, 'Business Expansion', 600000, 250000, '2028-02-01'),
    (18, 18, 'Education Fund', 300000, 100000, '2027-09-01'),
    (19, 19, 'New Car', 2000000, 500000, '2029-03-01'),
    (20, 20, 'Travel Fund', 400000, 120000, '2027-12-01')
end
go

if not exists (select 1 from Transactions)
begin
    insert into Transactions (Trans_id, Budget_id, Goal_id, Type, TAmount, TDate, Note) values
    (1, 1, 1, 'Saving', 5000, '2026-09-01', 'Monthly saving for laptop'),
    (2, 2, 2, 'Saving', 4000, '2026-09-02', 'Emergency fund saving'),
    (3, 3, 3, 'Saving', 10000, '2026-09-03', 'Car savings'),
    (4, 4, 4, 'Saving', 6000, '2026-09-04', 'Education savings'),
    (5, 5, 5, 'Saving', 12000, '2026-09-05', 'Business fund saving'),
    (6, 6, 6, 'Saving', 5000, '2026-09-06', 'Phone savings'),
    (7, 7, 7, 'Saving', 15000, '2026-09-07', 'House savings'),
    (8, 8, 8, 'Saving', 7000, '2026-09-08', 'Umrah savings'),
    (9, 9, 9, 'Saving', 6000, '2026-09-09', 'Motorcycle savings'),
    (10, 10, 10, 'Saving', 5000, '2026-09-10', 'Emergency fund saving'),
    (11, 11, 11, 'Saving', 10000, '2026-09-11', 'Wedding savings'),
    (12, 12, 12, 'Saving', 7000, '2026-09-12', 'Laptop savings'),
    (13, 13, 13, 'Saving', 12000, '2026-09-13', 'Car savings'),
    (14, 14, 14, 'Saving', 8000, '2026-09-14', 'Home renovation savings'),
    (15, 15, 15, 'Saving', 9000, '2026-09-15', 'Higher education savings'),
    (16, 16, 16, 'Saving', 6000, '2026-09-16', 'Laptop monthly saving'),
    (17, 17, 17, 'Saving', 12000, '2026-09-17', 'Business expansion saving'),
    (18, 18, 18, 'Saving', 7000, '2026-09-18', 'Education fund saving'),
    (19, 19, 19, 'Saving', 15000, '2026-09-19', 'Car savings'),
    (20, 20, 20, 'Saving', 8000, '2026-09-20', 'Travel fund saving')
end
go



if not exists (select 1 from sys.key_constraints where name = 'UQ_Users_Username')
    alter table Users add constraint UQ_Users_Username unique (Username)
go
if not exists (select 1 from sys.default_constraints where name = 'DF_Users_Role')
    alter table Users add constraint DF_Users_Role default 'User' for Role
go
if not exists (select 1 from sys.check_constraints where name = 'CK_Users_Role')
    alter table Users add constraint CK_Users_Role check (Role in ('User', 'Admin'))
go
if not exists (select 1 from sys.check_constraints where name = 'CK_Users_Password')
    alter table Users add constraint CK_Users_Password check (len(Password) >= 6)
go

if not exists (select 1 from sys.check_constraints where name = 'CK_Expense_Amount')
    alter table Expense add constraint CK_Expense_Amount check (Amount > 0)
go
if not exists (select 1 from sys.check_constraints where name = 'CK_Income_Amount')
    alter table Income add constraint CK_Income_Amount check (IAmount > 0)
go

if not exists (select 1 from sys.check_constraints where name = 'CK_Budget_Limit')
    alter table Budget add constraint CK_Budget_Limit check (Limit_amt > 0)
go
if not exists (select 1 from sys.default_constraints where name = 'DF_Budget_Period')
    alter table Budget add constraint DF_Budget_Period default 'Monthly' for Period
go
if not exists (select 1 from sys.check_constraints where name = 'CK_Budget_Period')
    alter table Budget add constraint CK_Budget_Period check (Period in ('Monthly', 'Weekly', 'Yearly'))
go

if not exists (select 1 from sys.check_constraints where name = 'CK_Goal_Target')
    alter table Savings_Goal add constraint CK_Goal_Target check (Target_amt > 0)
go
if not exists (select 1 from sys.check_constraints where name = 'CK_Goal_Current')
    alter table Savings_Goal add constraint CK_Goal_Current check (Current_amt >= 0)
go
if not exists (select 1 from sys.default_constraints where name = 'DF_Goal_Current')
    alter table Savings_Goal add constraint DF_Goal_Current default 0 for Current_amt
go

if not exists (select 1 from sys.check_constraints where name = 'CK_Trans_Amount')
    alter table Transactions add constraint CK_Trans_Amount check (TAmount > 0)
go
if not exists (select 1 from sys.check_constraints where name = 'CK_Trans_Type')
    alter table Transactions add constraint CK_Trans_Type check (Type in ('Saving', 'Withdrawal'))
go



if object_id('dbo.Expense_Log', 'U') is null
create table Expense_Log
(
    Log_id     int identity(1,1) primary key,
    Exp_id     int          not null,
    User_id    int          not null,
    Action     varchar(10)  not null,      -- INSERT / UPDATE / DELETE
    Old_Amount int          null,
    New_Amount int          null,
    Category   varchar(100) null,
    Logged_at  datetime     not null default getdate()
)
go



create or alter function dbo.fn_totalincome (@user_id int)
returns bigint
as
begin
    declare @total bigint
    select @total = isnull(sum(convert(bigint, iamount)), 0)
    from dbo.income
    where user_id = @user_id
    return @total
end
go


create or alter function dbo.fn_totalexpense (@user_id int)
returns bigint
as
begin
    declare @total bigint
    select @total = isnull(sum(convert(bigint, amount)), 0)
    from dbo.expense
    where user_id = @user_id
    return @total
end
go


create or alter function dbo.fn_userbalance (@user_id int)
returns bigint
as
begin
    return dbo.fn_totalincome(@user_id) - dbo.fn_totalexpense(@user_id)
end
go


create or alter function dbo.fn_savingsprogress (@goal_id int)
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
end
go

create or alter function dbo.fn_categoryspent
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
end
go


create or alter function dbo.fn_expensesbydate (@user_id int, @startdate date, @enddate date)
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
)
go


create or alter function dbo.fn_incomebydate (@user_id int, @startdate date, @enddate date)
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
)
go


create or alter function dbo.fn_usersavingsgoals (@user_id int)
returns table
as
return
(
    select goal_id, user_id, goalname, target_amt, current_amt,
           target_amt - current_amt as amountremaining,
           target_date
    from dbo.savings_goal
    where user_id = @user_id
)
go


create or alter function dbo.fn_searchtransactions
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
)
go


/* =============== MULTI-STATEMENT TABLE-VALUED FUNCTIONS =============== */

-- 10. One-row summary: total income, total expense and balance
create or alter function dbo.fn_financialsummary (@user_id int)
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
end
go

-- 11. Budget status of the current month (within / over budget)
create or alter function dbo.fn_budgetstatus (@user_id int)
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
end
go

-- 12. Transactions linked to the user's budgets and savings goals
create or alter function dbo.fn_usertransactions (@user_id int)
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
end
go

-- 13. Month-by-month report for a year: income, expense and savings
--     (always 12 rows, months with no data show 0)
create or alter function dbo.fn_monthlyreport (@user_id int, @year int)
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
end
go


/* ======================== 7. STORED PROCEDURES ======================== */

/* =============================== USERS =============================== */

-- 1. Register a new user
create or alter procedure dbo.adduser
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
end
go


/* ============================== EXPENSE ============================== */

-- 2. Add an expense
create or alter procedure dbo.addexpense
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
end
go

-- 3. Update an expense
create or alter procedure dbo.updateexpense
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
end
go

-- 4. Delete an expense
create or alter procedure dbo.deleteexpense
    @exp_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.expense where exp_id = @exp_id)
    begin raiserror('expense not found. nothing was deleted.', 16, 1) return end

    delete from dbo.expense where exp_id = @exp_id
    print 'expense deleted successfully.'
end
go


/* =============================== INCOME =============================== */

-- 5. Add income
create or alter procedure dbo.addincome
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
end
go

-- 6. Update income
create or alter procedure dbo.updateincome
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
end
go

-- 7. Delete income
create or alter procedure dbo.deleteincome
    @inc_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.income where inc_id = @inc_id)
    begin raiserror('income not found. nothing was deleted.', 16, 1) return end

    delete from dbo.income where inc_id = @inc_id
    print 'income deleted successfully.'
end
go


/* =============================== BUDGET =============================== */

-- 8. Add a budget (one budget per category per user)
create or alter procedure dbo.addbudget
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
end
go

-- 9. Update a budget
create or alter procedure dbo.updatebudget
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
end
go

-- 10. Delete a budget (not allowed while transactions use it)
create or alter procedure dbo.deletebudget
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
end
go


/* ============================ SAVINGS GOAL ============================ */

-- 11. Add a savings goal
create or alter procedure dbo.addsavingsgoal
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
end
go

-- 12. Update a savings goal
create or alter procedure dbo.updatesavingsgoal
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
end
go

-- 13. Delete a savings goal (not allowed while transactions use it)
create or alter procedure dbo.deletesavingsgoal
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
end
go

-- 14. Add money to a savings goal
create or alter procedure dbo.addmoneytogoal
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
end
go


/* ============================ TRANSACTIONS ============================ */

-- 15. Add a transaction (budget and goal must belong to the same user)
create or alter procedure dbo.addtransaction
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
end
go


/* =============================== REPORTS =============================== */

-- 16. Financial summary of a user
create or alter procedure dbo.getfinancialsummary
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
end
go

-- 17. Budget status of a user for the current month
create or alter procedure dbo.getbudgetstatus
    @user_id int
as
begin
    set nocount on
    if not exists (select 1 from dbo.users where user_id = @user_id)
    begin raiserror('the specified user does not exist.', 16, 1) return end

    select * from dbo.fn_budgetstatus(@user_id)
end
go


/* ============================= 8. VIEWS ============================= */

-- Income, expenses and balance of every user
create or alter view dbo.vw_UserFinancialSummary
as
select
    u.User_id,
    u.Username,
    isnull(i.TotalIncome, 0)                            as TotalIncome,
    isnull(e.TotalExpense, 0)                           as TotalExpense,
    isnull(i.TotalIncome, 0) - isnull(e.TotalExpense, 0) as Balance
from dbo.Users u
left join (select User_id, sum(convert(bigint, IAmount)) as TotalIncome
           from dbo.Income group by User_id) i on i.User_id = u.User_id
left join (select User_id, sum(convert(bigint, Amount)) as TotalExpense
           from dbo.Expense group by User_id) e on e.User_id = u.User_id
go

-- Spending of the current month against every budget
create or alter view dbo.vw_BudgetStatus
as
select
    b.Budget_id,
    b.User_id,
    u.Username,
    b.BCategory,
    b.Limit_amt,
    b.Period,
    isnull(sum(convert(bigint, e.Amount)), 0)                         as TotalSpent,
    convert(bigint, b.Limit_amt) - isnull(sum(convert(bigint, e.Amount)), 0) as Remaining,
    case when isnull(sum(convert(bigint, e.Amount)), 0) > b.Limit_amt
         then 'over budget' else 'within budget' end                  as BudgetStatus
from dbo.Budget b
join dbo.Users u on u.User_id = b.User_id
left join dbo.Expense e
    on e.User_id = b.User_id
   and e.Category = b.BCategory
   and month(e.Date) = month(getdate())
   and year(e.Date) = year(getdate())
group by b.Budget_id, b.User_id, u.Username, b.BCategory, b.Limit_amt, b.Period
go

-- Progress of every savings goal
create or alter view dbo.vw_SavingsGoalProgress
as
select
    g.Goal_id,
    g.User_id,
    u.Username,
    g.GoalName,
    g.Target_amt,
    g.Current_amt,
    g.Target_amt - g.Current_amt          as AmountRemaining,
    dbo.fn_savingsprogress(g.Goal_id)     as ProgressPercent,
    g.Target_date,
    datediff(day, getdate(), g.Target_date) as DaysLeft
from dbo.Savings_Goal g
join dbo.Users u on u.User_id = g.User_id
go

-- All incomes and expenses in one list (used for "Recent activity")
create or alter view dbo.vw_AllActivity
as
select Exp_id as Id, User_id, Date as ActivityDate, Category as Name, 'Expense' as Type, Amount
from dbo.Expense
union all
select Inc_id, User_id, IDate, Source, 'Income', IAmount
from dbo.Income
go


/* ============================ 9. TRIGGERS ============================ */

-- Writes every insert / update / delete on Expense into Expense_Log
create or alter trigger dbo.trg_expense_audit
on dbo.Expense
after insert, update, delete
as
begin
    set nocount on

    insert into dbo.Expense_Log (Exp_id, User_id, Action, Old_Amount, New_Amount, Category)
    select i.Exp_id, i.User_id, 'INSERT', null, i.Amount, i.Category
    from inserted i
    where not exists (select 1 from deleted d where d.Exp_id = i.Exp_id)

    insert into dbo.Expense_Log (Exp_id, User_id, Action, Old_Amount, New_Amount, Category)
    select i.Exp_id, i.User_id, 'UPDATE', d.Amount, i.Amount, i.Category
    from inserted i
    join deleted d on d.Exp_id = i.Exp_id

    insert into dbo.Expense_Log (Exp_id, User_id, Action, Old_Amount, New_Amount, Category)
    select d.Exp_id, d.User_id, 'DELETE', d.Amount, null, d.Category
    from deleted d
    where not exists (select 1 from inserted i where i.Exp_id = d.Exp_id)
end
go

-- A new 'Saving' transaction adds money to its savings goal,
-- a 'Withdrawal' takes money out (never below 0)
create or alter trigger dbo.trg_transaction_update_goal
on dbo.Transactions
after insert
as
begin
    set nocount on

    update g
    set Current_amt = case
                          when g.Current_amt + x.Change < 0 then 0
                          else g.Current_amt + x.Change
                      end
    from dbo.Savings_Goal g
    join (select Goal_id,
                 sum(case when Type = 'Withdrawal' then -TAmount else TAmount end) as Change
          from inserted
          group by Goal_id) x on x.Goal_id = g.Goal_id
end
go

-- A user who still has records cannot be deleted
create or alter trigger dbo.trg_prevent_user_delete
on dbo.Users
instead of delete
as
begin
    set nocount on

    if exists (select 1 from deleted d where
                  exists (select 1 from dbo.Expense      where User_id = d.User_id)
               or exists (select 1 from dbo.Income       where User_id = d.User_id)
               or exists (select 1 from dbo.Budget       where User_id = d.User_id)
               or exists (select 1 from dbo.Savings_Goal where User_id = d.User_id))
    begin
        raiserror('this user still has income, expense, budget or savings records and cannot be deleted.', 16, 1)
        return
    end

    delete from dbo.Users where User_id in (select User_id from deleted)
end
go


/* ===================== 10. SAMPLE QUERIES / TESTS ===================== */

-- Tables
select * from Users
select * from Expense
select * from Income
select * from Budget
select * from Savings_Goal
select * from Transactions

-- Functions (user 6 = Mishaal Amna)
select dbo.fn_totalincome(6)    as TotalIncome
select dbo.fn_totalexpense(6)   as TotalExpense
select dbo.fn_userbalance(6)    as Balance
select dbo.fn_savingsprogress(6) as SavingsProgressPercent
select * from dbo.fn_expensesbydate(6, '2026-09-01', '2026-10-31')
select * from dbo.fn_incomebydate(6, '2026-09-01', '2026-10-31')
select * from dbo.fn_usersavingsgoals(6)
select * from dbo.fn_financialsummary(6)
select * from dbo.fn_budgetstatus(6)
select * from dbo.fn_usertransactions(6)

-- Stored procedures (read only)
exec dbo.getfinancialsummary @user_id = 6
exec dbo.getbudgetstatus @user_id = 6

-- Views
select * from dbo.vw_UserFinancialSummary order by Balance desc
select * from dbo.vw_BudgetStatus where User_id = 6
select * from dbo.vw_SavingsGoalProgress order by ProgressPercent desc
select top 10 * from dbo.vw_AllActivity where User_id = 6 order by ActivityDate desc

-- Reports
-- Total spending per category
select Category, count(*) as Expenses, sum(Amount) as TotalSpent
from Expense
group by Category
order by TotalSpent desc

-- Users who spent more than 20% of their income
select Username, TotalIncome, TotalExpense
from dbo.vw_UserFinancialSummary
where TotalIncome > 0 and TotalExpense > TotalIncome * 0.20

-- Goals with less than 30% saved
select Username, GoalName, ProgressPercent
from dbo.vw_SavingsGoalProgress
where ProgressPercent < 30

-- Test the procedures and triggers, then undo everything (rollback),
-- so the sample data stays the same.
begin transaction

    declare @exp int  = (select isnull(max(Exp_id), 0) + 1 from Expense)
    declare @inc int  = (select isnull(max(Inc_id), 0) + 1 from Income)
    declare @bud int  = (select isnull(max(Budget_id), 0) + 1 from Budget)
    declare @goal int = (select isnull(max(Goal_id), 0) + 1 from Savings_Goal)
    declare @tr int   = (select isnull(max(Trans_id), 0) + 1 from Transactions)

    exec dbo.addexpense @exp_id = @exp, @user_id = 6, @category = 'Books', @amount = 2500, @date = '2026-10-20'
    exec dbo.updateexpense @exp_id = @exp, @category = 'Books', @amount = 2700, @date = '2026-10-20'
    exec dbo.addincome @inc_id = @inc, @user_id = 6, @source = 'Part-time work', @iamount = 15000, @idate = '2026-10-20'
    exec dbo.addbudget @budget_id = @bud, @user_id = 6, @bcategory = 'Books', @limit_amt = 6000, @period = 'Monthly'
    exec dbo.addsavingsgoal @goal_id = @goal, @user_id = 6, @goalname = 'Course Fund',
                            @target_amt = 50000, @current_amt = 10000, @target_date = '2027-12-31'
    exec dbo.addtransaction @trans_id = @tr, @budget_id = @bud, @goal_id = @goal,
                            @type = 'Saving', @tamount = 2000, @tdate = '2026-10-20', @note = 'Monthly course fund saving'

    select * from Expense_Log where Exp_id = @exp                         -- INSERT + UPDATE rows (trigger)
    select Current_amt from Savings_Goal where Goal_id = @goal            -- 12000 (trigger added 2000)

    exec dbo.deleteexpense @exp_id = @exp
    select * from Expense_Log where Exp_id = @exp                        

rollback transaction
go


select name, type_desc
from sys.objects
where type in ('FN', 'IF', 'TF', 'P', 'V', 'TR')
order by type_desc, name
go
