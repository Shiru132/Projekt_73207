namespace HouseholdBudgetManager.Models;

public abstract class FinancialTransaction
{
    public int Id { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }
    public string Description { get; }
    public int CategoryId { get; }
    public string CategoryName { get; }
    public TransactionKind Kind { get; }
    public abstract string DisplayType { get; }
    public decimal SignedAmount => Kind == TransactionKind.Income ? Amount : -Amount;

    protected FinancialTransaction(
        int id,
        decimal amount,
        DateTime date,
        string description,
        int categoryId,
        string categoryName,
        TransactionKind kind)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Kwota musi być większa od zera.");
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Opis transakcji nie może być pusty.", nameof(description));
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));
        if (string.IsNullOrWhiteSpace(categoryName))
            throw new ArgumentException("Kategoria jest wymagana.", nameof(categoryName));

        Id = id;
        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        Date = date.Date;
        Description = description.Trim();
        CategoryId = categoryId;
        CategoryName = categoryName;
        Kind = kind;
    }
}
