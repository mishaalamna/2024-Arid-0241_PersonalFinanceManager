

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


select 'Users' as TableName, count(*) as Records from Users
union all select 'Expense', count(*) from Expense
union all select 'Income', count(*) from Income
union all select 'Budget', count(*) from Budget
union all select 'Savings_Goal', count(*) from Savings_Goal
union all select 'Transactions', count(*) from Transactions
go

select * from Users
select * from Expense
select * from Income
select * from Budget
select * from Savings_Goal
select * from Transactions
go
