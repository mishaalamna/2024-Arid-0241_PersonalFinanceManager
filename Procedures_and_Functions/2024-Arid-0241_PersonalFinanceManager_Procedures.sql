

use PersonalFinanceManager
go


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



begin transaction

    declare @u int    = (select isnull(max(user_id), 0) + 1 from dbo.users)
    declare @exp int  = (select isnull(max(exp_id), 0) + 1 from dbo.expense)
    declare @inc int  = (select isnull(max(inc_id), 0) + 1 from dbo.income)
    declare @bud int  = (select isnull(max(budget_id), 0) + 1 from dbo.budget)
    declare @goal int = (select isnull(max(goal_id), 0) + 1 from dbo.savings_goal)
    declare @tr int   = (select isnull(max(trans_id), 0) + 1 from dbo.transactions)

    ------------------------------------------------ valid calls
    exec dbo.adduser @user_id = @u, @username = 'Test Student', @password = 'Test123'

    exec dbo.addexpense @exp_id = @exp, @user_id = 6, @category = 'Books', @amount = 2500, @date = '2026-10-20'
    exec dbo.updateexpense @exp_id = @exp, @category = 'Books', @amount = 2700, @date = '2026-10-20'

    exec dbo.addincome @inc_id = @inc, @user_id = 6, @source = 'Part-time work', @iamount = 15000, @idate = '2026-10-20'
    exec dbo.updateincome @inc_id = @inc, @source = 'Part-time work', @iamount = 16000, @idate = '2026-10-21'

    exec dbo.addbudget @budget_id = @bud, @user_id = 6, @bcategory = 'Books', @limit_amt = 6000, @period = 'Monthly'
    exec dbo.updatebudget @budget_id = @bud, @bcategory = 'Books', @limit_amt = 7000, @period = 'Monthly'

    exec dbo.addsavingsgoal @goal_id = @goal, @user_id = 6, @goalname = 'Course Fund',
                            @target_amt = 50000, @current_amt = 10000, @target_date = '2027-12-31'
    exec dbo.updatesavingsgoal @goal_id = @goal, @goalname = 'Course Fund', @target_amt = 60000,
                               @current_amt = 10000, @target_date = '2027-12-31'
    exec dbo.addmoneytogoal @goal_id = @goal, @amount = 5000

    exec dbo.addtransaction @trans_id = @tr, @budget_id = @bud, @goal_id = @goal, @type = 'Saving',
                            @tamount = 2000, @tdate = '2026-10-20', @note = 'Monthly course fund saving'

    exec dbo.getfinancialsummary @user_id = 6
    exec dbo.getbudgetstatus @user_id = 6

    select * from dbo.expense      where exp_id = @exp
    select * from dbo.income       where inc_id = @inc
    select * from dbo.budget       where budget_id = @bud
    select * from dbo.savings_goal where goal_id = @goal
    select * from dbo.transactions where trans_id = @tr

   
    exec dbo.adduser @user_id = @u, @username = 'Another', @password = 'Pass123'         
    exec dbo.adduser @user_id = 9999, @username = 'Mishaal Amna', @password = 'Pass123'   
    exec dbo.adduser @user_id = 9999, @username = 'New User', @password = '123'           
    exec dbo.addexpense @exp_id = 9999, @user_id = 999, @category = 'Food', @amount = 100, @date = '2026-10-01' 
    exec dbo.addexpense @exp_id = 9999, @user_id = 6, @category = 'Food', @amount = -5, @date = '2026-10-01'    
    exec dbo.updateexpense @exp_id = 99999, @category = 'Food', @amount = 100, @date = '2026-10-01'             
    exec dbo.addbudget @budget_id = 9999, @user_id = 6, @bcategory = 'Books', @limit_amt = 500, @period = 'Monthly' 
    exec dbo.addbudget @budget_id = 9999, @user_id = 6, @bcategory = 'Gym', @limit_amt = 500, @period = 'Daily'     
    exec dbo.deletebudget @budget_id = @bud                                                                     
    exec dbo.deletesavingsgoal @goal_id = @goal                                                                
    exec dbo.addsavingsgoal @goal_id = 9999, @user_id = 6, @goalname = 'Old Goal', @target_amt = 1000,
                            @current_amt = 0, @target_date = '2020-01-01'                                       
    exec dbo.addmoneytogoal @goal_id = @goal, @amount = 0                                                       
    exec dbo.addtransaction @trans_id = 9999, @budget_id = 1, @goal_id = @goal, @type = 'Saving',
                            @tamount = 100, @tdate = '2026-10-20', @note = 'x'                                  
    exec dbo.getfinancialsummary @user_id = 999                                                                 

   
    exec dbo.deleteexpense @exp_id = @exp
    exec dbo.deleteincome @inc_id = @inc
    exec dbo.deleteexpense @exp_id = @exp                                                                       

rollback transaction
go
