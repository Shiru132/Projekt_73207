using HouseholdBudgetManager.Models;
using Microsoft.Data.Sqlite;

namespace HouseholdBudgetManager.Data.Repositories;

public sealed class TransactionRepository
{
    private readonly DatabaseContext _database;
    public TransactionRepository(DatabaseContext database) => _database = database;

    public List<FinancialTransaction> GetAll()
    {
        const string sql = """
            SELECT t.Id, t.AmountCents, t.TransactionDate, t.Description, t.Kind,
                   t.CategoryId, c.Name
            FROM Transactions t
            INNER JOIN Categories c ON c.Id = t.CategoryId
            ORDER BY t.TransactionDate DESC, t.Id DESC;
            """;
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        var result = new List<FinancialTransaction>();
        while (reader.Read()) result.Add(Map(reader));
        return result;
    }

    public List<FinancialTransaction> GetForMonth(int year, int month)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT t.Id, t.AmountCents, t.TransactionDate, t.Description, t.Kind,
                   t.CategoryId, c.Name
            FROM Transactions t
            INNER JOIN Categories c ON c.Id = t.CategoryId
            WHERE strftime('%Y', t.TransactionDate) = $year
              AND strftime('%m', t.TransactionDate) = $month
            ORDER BY t.TransactionDate DESC, t.Id DESC;
            """;
        command.Parameters.AddWithValue("$year", year.ToString("0000"));
        command.Parameters.AddWithValue("$month", month.ToString("00"));
        using var reader = command.ExecuteReader();
        var result = new List<FinancialTransaction>();
        while (reader.Read()) result.Add(Map(reader));
        return result;
    }

    public int Add(FinancialTransaction item)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Transactions(AmountCents, TransactionDate, Description, Kind, CategoryId)
            VALUES ($amount, $date, $description, $kind, $categoryId);
            SELECT last_insert_rowid();
            """;
        Bind(command, item);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(FinancialTransaction item)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Transactions
            SET AmountCents = $amount, TransactionDate = $date, Description = $description,
                Kind = $kind, CategoryId = $categoryId
            WHERE Id = $id;
            """;
        Bind(command, item);
        command.Parameters.AddWithValue("$id", item.Id);
        if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("Nie znaleziono transakcji.");
    }

    public bool Delete(int id)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Transactions WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private static void Bind(SqliteCommand command, FinancialTransaction item)
    {
        command.Parameters.AddWithValue("$amount", MoneyConverter.ToCents(item.Amount));
        command.Parameters.AddWithValue("$date", item.Date.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$description", item.Description);
        command.Parameters.AddWithValue("$kind", (int)item.Kind);
        command.Parameters.AddWithValue("$categoryId", item.CategoryId);
    }

    private static FinancialTransaction Map(SqliteDataReader reader)
    {
        int id = reader.GetInt32(0);
        decimal amount = MoneyConverter.FromCents(reader.GetInt64(1));
        DateTime date = DateTime.ParseExact(reader.GetString(2), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string description = reader.GetString(3);
        var kind = (TransactionKind)reader.GetInt32(4);
        int categoryId = reader.GetInt32(5);
        string categoryName = reader.GetString(6);

        return kind switch
        {
            TransactionKind.Income => new Income(id, amount, date, description, categoryId, categoryName),
            TransactionKind.Expense => new Expense(id, amount, date, description, categoryId, categoryName),
            _ => throw new InvalidOperationException("Nieobsługiwany rodzaj transakcji w bazie danych.")
        };
    }
}
