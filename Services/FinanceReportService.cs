using HouseholdBudgetManager.Data.Repositories;
using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.Services;

public sealed class FinanceReportService
{
    private readonly TransactionRepository _transactions;
    private readonly SavingsGoalRepository _goals;

    public FinanceReportService(TransactionRepository transactions, SavingsGoalRepository goals)
    {
        _transactions = transactions;
        _goals = goals;
    }

    public FinancialSummary CreateMonthlySummary(int year, int month)
    {
        if (year < 1 || month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        List<FinancialTransaction> items = _transactions.GetForMonth(year, month);
        decimal income = items.Where(item => item.Kind == TransactionKind.Income).Sum(item => item.Amount);
        decimal expenses = items.Where(item => item.Kind == TransactionKind.Expense).Sum(item => item.Amount);
        return new FinancialSummary(year, month, income, expenses);
    }

    public decimal GetTotalSaved() => _goals.GetAll().Sum(item => item.SavedAmount);
}
