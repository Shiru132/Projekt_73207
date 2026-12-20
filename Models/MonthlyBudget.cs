namespace HouseholdBudgetManager.Models;

public sealed class MonthlyBudget
{
    public int Id { get; }
    public int CategoryId { get; }
    public string CategoryName { get; }
    public int Year { get; }
    public int Month { get; }
    public decimal LimitAmount { get; }
    public decimal SpentAmount { get; }
    public decimal RemainingAmount => LimitAmount - SpentAmount;
    public bool IsExceeded => SpentAmount > LimitAmount;
    public string PeriodLabel => $"{Month:00}/{Year}";

    public MonthlyBudget(int id, int categoryId, string categoryName, int year, int month, decimal limitAmount, decimal spentAmount = 0m)
    {
        if (categoryId <= 0) throw new ArgumentOutOfRangeException(nameof(categoryId));
        if (year < 2000 || year > 2100) throw new ArgumentOutOfRangeException(nameof(year));
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        if (limitAmount <= 0m) throw new ArgumentOutOfRangeException(nameof(limitAmount));
        if (spentAmount < 0m) throw new ArgumentOutOfRangeException(nameof(spentAmount));

        Id = id;
        CategoryId = categoryId;
        CategoryName = categoryName;
        Year = year;
        Month = month;
        LimitAmount = decimal.Round(limitAmount, 2, MidpointRounding.AwayFromZero);
        SpentAmount = decimal.Round(spentAmount, 2, MidpointRounding.AwayFromZero);
    }
}
