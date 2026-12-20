using HouseholdBudgetManager.Data.Repositories;
using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.Services;

public sealed class SavingsGoalService
{
    private readonly SavingsGoalRepository _repository;
    public SavingsGoalService(SavingsGoalRepository repository) => _repository = repository;

    public List<SavingsGoal> GetAll() => _repository.GetAll();

    public int Add(string name, decimal target, DateTime? targetDate)
        => _repository.Add(Create(0, name, target, 0m, targetDate));

    public void Update(int id, string name, decimal target, decimal saved, DateTime? targetDate)
        => _repository.Update(Create(id, name, target, saved, targetDate));

    public bool Delete(int id) => _repository.Delete(id);

    public bool AddContribution(int id, decimal amount)
    {
        if (amount <= 0m || amount > 1_000_000_000m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Wpłata musi być większa od zera.");
        return _repository.AddContribution(id, amount);
    }

    private static SavingsGoal Create(int id, string name, decimal target, decimal saved, DateTime? targetDate)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 80)
            throw new ArgumentException("Nazwa celu musi mieć od 1 do 80 znaków.", nameof(name));
        if (target <= 0m || target > 1_000_000_000m)
            throw new ArgumentOutOfRangeException(nameof(target), "Kwota docelowa musi być większa od zera.");
        if (saved < 0m || saved > 1_000_000_000m)
            throw new ArgumentOutOfRangeException(nameof(saved));
        return new SavingsGoal(id, name, target, saved, targetDate);
    }
}
