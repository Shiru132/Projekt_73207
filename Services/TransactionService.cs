using HouseholdBudgetManager.Data.Repositories;
using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.Services;

public sealed class TransactionService
{
    private readonly TransactionRepository _transactions;
    private readonly CategoryRepository _categories;

    public TransactionService(TransactionRepository transactions, CategoryRepository categories)
    {
        _transactions = transactions;
        _categories = categories;
    }

    public List<FinancialTransaction> GetAll() => _transactions.GetAll();
    public List<FinancialTransaction> GetForMonth(int year, int month)
    {
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        return _transactions.GetForMonth(year, month);
    }

    public int Add(TransactionKind kind, decimal amount, DateTime date, string description, int categoryId)
    {
        FinancialTransaction item = Create(0, kind, amount, date, description, categoryId);
        return _transactions.Add(item);
    }

    public void Update(int id, TransactionKind kind, decimal amount, DateTime date, string description, int categoryId)
    {
        FinancialTransaction item = Create(id, kind, amount, date, description, categoryId);
        _transactions.Update(item);
    }

    public bool Delete(int id) => _transactions.Delete(id);

    private FinancialTransaction Create(int id, TransactionKind kind, decimal amount, DateTime date, string description, int categoryId)
    {
        amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (amount <= 0m || amount > 1_000_000_000m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Kwota musi być większa od zera i nie może przekraczać 1 000 000 000.");
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > 200)
            throw new ArgumentException("Opis musi mieć od 1 do 200 znaków.", nameof(description));
        var category = _categories.GetById(categoryId) ?? throw new InvalidOperationException("Wybrana kategoria nie istnieje.");
        if (category.Kind != kind) throw new InvalidOperationException("Typ kategorii nie pasuje do typu transakcji.");

        return kind switch
        {
            TransactionKind.Income => new Income(id, amount, date, description, category.Id, category.Name),
            TransactionKind.Expense => new Expense(id, amount, date, description, category.Id, category.Name),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }
}
