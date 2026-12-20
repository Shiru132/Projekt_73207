namespace HouseholdBudgetManager.Models;

public sealed class SavingsGoal
{
    public int Id { get; }
    public string Name { get; }
    public decimal TargetAmount { get; }
    public decimal SavedAmount { get; }
    public DateTime? TargetDate { get; }
    public decimal RemainingAmount => Math.Max(0m, TargetAmount - SavedAmount);
    public decimal ProgressPercentage => TargetAmount <= 0m ? 0m : Math.Min(100m, SavedAmount / TargetAmount * 100m);
    public bool IsCompleted => SavedAmount >= TargetAmount;

    public SavingsGoal(int id, string name, decimal targetAmount, decimal savedAmount, DateTime? targetDate)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nazwa celu nie może być pusta.", nameof(name));
        if (targetAmount <= 0m) throw new ArgumentOutOfRangeException(nameof(targetAmount));
        if (savedAmount < 0m) throw new ArgumentOutOfRangeException(nameof(savedAmount));

        Id = id;
        Name = name.Trim();
        TargetAmount = decimal.Round(targetAmount, 2, MidpointRounding.AwayFromZero);
        SavedAmount = decimal.Round(savedAmount, 2, MidpointRounding.AwayFromZero);
        TargetDate = targetDate?.Date;
    }
}
