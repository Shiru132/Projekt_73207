namespace HouseholdBudgetManager.Models;

public sealed class Category
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public TransactionKind Kind { get; }
    public string KindLabel => Kind == TransactionKind.Income ? "Przychód" : "Wydatek";

    public Category(string name, TransactionKind kind, int id = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa kategorii nie może być pusta.", nameof(name));

        Id = id;
        Name = name.Trim();
        Kind = kind;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Nazwa kategorii nie może być pusta.", nameof(newName));

        Name = newName.Trim();
    }

    public override string ToString() => Name;
}
