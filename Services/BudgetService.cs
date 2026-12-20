using HouseholdBudgetManager.Data.Repositories;
using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.Services;

public sealed class BudgetService
{
    private readonly BudgetRepository _budgets;
    private readonly CategoryRepository _categories;
    public BudgetService(BudgetRepository budgets, CategoryRepository categories)
    {
        _budgets = budgets;
        _categories = categories;
    }

    public List<MonthlyBudget> GetAll() => _budgets.GetAll();

    public int Add(int categoryId, int year, int month, decimal limit)
        => _budgets.Add(Create(0, categoryId, year, month, limit));

    public void Update(int id, int categoryId, int year, int month, decimal limit)
        => _budgets.Update(Create(id, categoryId, year, month, limit));

    public bool Delete(int id) => _budgets.Delete(id);

    private MonthlyBudget Create(int id, int categoryId, int year, int month, decimal limit)
    {
        var category = _categories.GetById(categoryId) ?? throw new InvalidOperationException("Wybrana kategoria nie istnieje.");
        if (category.Kind != TransactionKind.Expense)
            throw new InvalidOperationException("Budżet można przypisać tylko do kategorii wydatków.");
        if (limit <= 0m || limit > 1_000_000_000m)
            throw new ArgumentOutOfRangeException(nameof(limit), "Limit musi być większy od zera.");
        if (year < 2000 || year > 2100) throw new ArgumentOutOfRangeException(nameof(year));
        return new MonthlyBudget(id, category.Id, category.Name, year, month, limit);
    }
}
