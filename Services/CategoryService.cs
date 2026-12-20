using HouseholdBudgetManager.Data.Repositories;
using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.Services;

public sealed class CategoryService
{
    private readonly CategoryRepository _repository;
    public CategoryService(CategoryRepository repository) => _repository = repository;

    public List<Category> GetAll() => _repository.GetAll();

    public int Add(string name, TransactionKind kind)
    {
        ValidateName(name);
        if (_repository.GetAll().Any(item => item.Kind == kind && item.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Kategoria o takiej nazwie i typie już istnieje.");
        return _repository.Add(new Category(name, kind));
    }

    public void Rename(int id, string name)
    {
        ValidateName(name);
        var current = _repository.GetById(id) ?? throw new InvalidOperationException("Nie znaleziono kategorii.");
        if (_repository.GetAll().Any(item => item.Id != id && item.Kind == current.Kind && item.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Kategoria o takiej nazwie już istnieje.");
        _repository.UpdateName(id, name.Trim());
    }

    public bool Delete(int id) => _repository.Delete(id);

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 50)
            throw new ArgumentException("Nazwa kategorii musi mieć od 1 do 50 znaków.", nameof(name));
    }
}
