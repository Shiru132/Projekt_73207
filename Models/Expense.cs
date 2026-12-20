namespace HouseholdBudgetManager.Models;

public sealed class Expense : FinancialTransaction
{
    public override string DisplayType => "Wydatek";

    public Expense(int id, decimal amount, DateTime date, string description, int categoryId, string categoryName)
        : base(id, amount, date, description, categoryId, categoryName, TransactionKind.Expense)
    {
    }
}
