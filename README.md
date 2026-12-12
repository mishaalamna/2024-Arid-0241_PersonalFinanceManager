# Personal Finance Manager – Database Systems Project

**Name:** Mishaal Amna  **Arid No:** 2024-Arid-0241  **Class:** SE-6A

A Windows Forms app (C#, .NET Framework 4.8) with a Microsoft SQL Server database. Users can track their income, expenses, monthly budgets and savings goals.

## Repository structure

| Folder | Assignment | Files |
|---|---|---|
| [`01_Lab_Task_Variables_IfElse_Loops`](01_Lab_Task_Variables_IfElse_Loops) | Lab Task – Variables, If Else, Loops | `2024-Arid-0241_Lab_Task_Variables_IfElse_Loops.sql`, handwritten copy (PDF) |
| [`02_Project_Database_Creation`](02_Project_Database_Creation) | Project – Database Creation | `2024-Arid-0241_PersonalFinanceManager_Database.sql` |
| [`03_Procedures_and_Functions`](03_Procedures_and_Functions) | Project – Procedures & Functions | `2024-Arid-0241_PersonalFinanceManager_Procedures.sql`, `2024-Arid-0241_PersonalFinanceManager_Functions.sql` |
| [`04_GUI`](04_GUI) | Project – GUI Development & SQL Server Connectivity | `2024-Arid-0241_PersonalFinanceManager_GUI/` (Visual Studio solution) |
| [`Database`](Database) | Final submission – complete SQL script | `2024-Arid-0241_PersonalFinanceManager_Complete.sql` |
| [`Docs`](Docs) | ERD, logical diagram, screen designs | |

## 1. Lab Task – Variables + If Else + Loops
This lab uses the Customers, Products, Orders and OrderDetails tables. The script first creates a `StoreDB` database with sample data, then runs the 10 lab queries: variables, IF / ELSE IF / ELSE, WHILE loops, and loops over query results.

## 2. Database Creation
- **Tables:** Users, Expense, Income, Budget, Savings_Goal, Transactions
- **Constraints:** PRIMARY KEY, FOREIGN KEY, NOT NULL, UNIQUE (username), CHECK (amounts > 0, roles, budget periods, transaction types) and DEFAULT values
- **Data:** 20 records in every table, each one linked to a user

## 3. Procedures & Functions
**Stored procedures (17):** adduser, addexpense, updateexpense, deleteexpense, addincome, updateincome, deleteincome, addbudget, updatebudget, deletebudget, addsavingsgoal, updatesavingsgoal, deletesavingsgoal, addmoneytogoal, addtransaction, getfinancialsummary, getbudgetstatus.

Every procedure checks that the record exists, that primary and foreign keys are valid, that amounts are positive, and that records linked to transactions are not deleted. Errors are reported with `RAISERROR`.

**Functions (13):**
| Type | Functions |
|---|---|
| Scalar (5) | fn_totalincome, fn_totalexpense, fn_userbalance, fn_savingsprogress, fn_categoryspent |
| Inline table-valued (4) | fn_expensesbydate, fn_incomebydate, fn_usersavingsgoals, fn_searchtransactions |
| Multi-statement table-valued (4) | fn_financialsummary, fn_budgetstatus, fn_usertransactions, fn_monthlyreport |

Both files end with test queries for valid and invalid input. The tests that change data run inside a transaction that is rolled back, so the sample data stays the same.

## 4. GUI (Windows Forms + SQL Server)
| Screen | Operations | Database objects used |
|---|---|---|
| Sign in / Create account | Sign in, register | `Users`, **adduser** |
| Dashboard | View balance, income, expenses, budget, goal and recent activity; add income | fn_financialsummary, fn_budgetstatus, fn_usersavingsgoals, **addincome** |
| Transactions | View by date range, filter, **search**, add, **edit** (double-click or right-click) and **delete** | fn_searchtransactions, **addexpense, updateexpense, deleteexpense, updateincome, deleteincome** |
| Budgets | View, add, edit, delete | fn_budgetstatus, **addbudget, updatebudget, deletebudget** |
| Savings goals | View progress, add, edit, delete, add money | fn_usersavingsgoals, fn_savingsprogress, **addsavingsgoal, updatesavingsgoal, deletesavingsgoal, addmoneytogoal** |

- Every insert, update and delete goes through a stored procedure.
- Inputs are validated and the app shows success and error messages.
- Queries use parameters, which protects against SQL injection.

## 5. Complete SQL script
`Database/2024-Arid-0241_PersonalFinanceManager_Complete.sql` contains all of the database work in one file:

- database and tables, with all constraints
- sample data
- audit table `Expense_Log`
- 13 functions and 17 stored procedures
- **4 views:** vw_UserFinancialSummary, vw_BudgetStatus, vw_SavingsGoalProgress, vw_AllActivity
- **3 triggers:**
  - trg_expense_audit: logs every insert, update and delete on expenses
  - trg_transaction_update_goal: a Saving or Withdrawal transaction updates its savings goal
  - trg_prevent_user_delete: blocks deleting a user who still has records
- report queries and tests

The script can be run more than once without errors or duplicate data.

## How to run
1. **Database:** open `Database/2024-Arid-0241_PersonalFinanceManager_Complete.sql` in SQL Server Management Studio and press **F5**.
2. **Connection string:** open `04_GUI/2024-Arid-0241_PersonalFinanceManager_GUI/PersonalFinanceManager/Data/Db.cs` and set `Data Source` to your SQL Server name. Use `.` for the default instance, or `.\SQLEXPRESS` for SQL Server Express.
3. **Run:** open `PersonalFinanceManager.sln` in Visual Studio 2019 or 2022 and press **F5**.
4. **Sign in:** use `Mishaal Amna` / `Mishaal123`, or create a new account.

If any function or procedure is missing when the app starts, the app creates it (`Data/DbSetup.cs`).
