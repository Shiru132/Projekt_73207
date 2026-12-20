namespace HouseholdBudgetManager.Models;

public sealed class FinancialSummary
{
    public int Year { get; }
    public int Month { get; }
    public decimal TotalIncome { get; }
    public decimal TotalExpenses { get; }
    public decimal Balance => TotalIncome - TotalExpenses;
    public decimal SavingsRate => TotalIncome <= 0m ? 0m : Balance / TotalIncome * 100m;

    public FinancialSummary(int year, int month, decimal totalIncome, decimal totalExpenses)
    {
        Year = year;
        Month = month;
        TotalIncome = totalIncome;
        TotalExpenses = totalExpenses;
    }
}
