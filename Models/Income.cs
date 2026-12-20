namespace HouseholdBudgetManager.Models;

public sealed class Income : FinancialTransaction
{
    public override string DisplayType => "Przychód";

    public Income(int id, decimal amount, DateTime date, string description, int categoryId, string categoryName)
        : base(id, amount, date, description, categoryId, categoryName, TransactionKind.Income)
    {
    }
}
