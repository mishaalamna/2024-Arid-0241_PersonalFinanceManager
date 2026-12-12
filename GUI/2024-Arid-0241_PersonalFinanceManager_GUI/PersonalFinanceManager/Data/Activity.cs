using System;

namespace PersonalFinanceManager.Data
{
    /// <summary>One row in "Recent activity" / "Transactions" (an income or an expense).</summary>
    internal class Activity
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; }      // expense category or income source
        public string Type { get; set; }      // "Income" or "Expense"
        public long Amount { get; set; }

        public bool IsIncome { get { return Type == "Income"; } }
    }
}
