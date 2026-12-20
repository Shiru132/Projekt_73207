using HouseholdBudgetManager.Models;
using Microsoft.Data.Sqlite;

namespace HouseholdBudgetManager.Data.Repositories;

public sealed class BudgetRepository
{
    private readonly DatabaseContext _database;
    public BudgetRepository(DatabaseContext database) => _database = database;

    public List<MonthlyBudget> GetAll()
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT b.Id, b.CategoryId, c.Name, b.BudgetYear, b.BudgetMonth,
                   b.LimitCents,
                   COALESCE(SUM(t.AmountCents), 0)
            FROM MonthlyBudgets b
            INNER JOIN Categories c ON c.Id = b.CategoryId
            LEFT JOIN Transactions t
                ON t.CategoryId = b.CategoryId
               AND t.Kind = 1
               AND strftime('%Y', t.TransactionDate) = printf('%04d', b.BudgetYear)
               AND strftime('%m', t.TransactionDate) = printf('%02d', b.BudgetMonth)
            GROUP BY b.Id, b.CategoryId, c.Name, b.BudgetYear, b.BudgetMonth, b.LimitCents
            ORDER BY b.BudgetYear DESC, b.BudgetMonth DESC, c.Name;
            """;
        using var reader = command.ExecuteReader();
        var result = new List<MonthlyBudget>();
        while (reader.Read())
        {
            result.Add(new MonthlyBudget(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2),
                reader.GetInt32(3), reader.GetInt32(4),
                MoneyConverter.FromCents(reader.GetInt64(5)),
                MoneyConverter.FromCents(reader.GetInt64(6))));
        }
        return result;
    }

    public int Add(MonthlyBudget budget)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO MonthlyBudgets(CategoryId, BudgetYear, BudgetMonth, LimitCents)
            VALUES ($categoryId, $year, $month, $limit);
            SELECT last_insert_rowid();
            """;
        Bind(command, budget);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(MonthlyBudget budget)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE MonthlyBudgets
            SET CategoryId = $categoryId, BudgetYear = $year,
                BudgetMonth = $month, LimitCents = $limit
            WHERE Id = $id;
            """;
        Bind(command, budget);
        command.Parameters.AddWithValue("$id", budget.Id);
        if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("Nie znaleziono budżetu.");
    }

    public bool Delete(int id)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM MonthlyBudgets WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private static void Bind(SqliteCommand command, MonthlyBudget budget)
    {
        command.Parameters.AddWithValue("$categoryId", budget.CategoryId);
        command.Parameters.AddWithValue("$year", budget.Year);
        command.Parameters.AddWithValue("$month", budget.Month);
        command.Parameters.AddWithValue("$limit", MoneyConverter.ToCents(budget.LimitAmount));
    }
}
