using HouseholdBudgetManager.Models;
using Microsoft.Data.Sqlite;

namespace HouseholdBudgetManager.Data.Repositories;

public sealed class SavingsGoalRepository
{
    private readonly DatabaseContext _database;
    public SavingsGoalRepository(DatabaseContext database) => _database = database;

    public List<SavingsGoal> GetAll()
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, TargetCents, SavedCents, TargetDate FROM SavingsGoals ORDER BY CASE WHEN SavedCents >= TargetCents THEN 1 ELSE 0 END, Name;";
        using var reader = command.ExecuteReader();
        var result = new List<SavingsGoal>();
        while (reader.Read()) result.Add(Map(reader));
        return result;
    }

    public int Add(SavingsGoal goal)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO SavingsGoals(Name, TargetCents, SavedCents, TargetDate)
            VALUES ($name, $target, $saved, $date);
            SELECT last_insert_rowid();
            """;
        Bind(command, goal);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(SavingsGoal goal)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE SavingsGoals
            SET Name = $name, TargetCents = $target, SavedCents = $saved, TargetDate = $date
            WHERE Id = $id;
            """;
        Bind(command, goal);
        command.Parameters.AddWithValue("$id", goal.Id);
        if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("Nie znaleziono celu oszczędnościowego.");
    }

    public bool Delete(int id)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM SavingsGoals WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public bool AddContribution(int id, decimal amount)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE SavingsGoals SET SavedCents = SavedCents + $amount WHERE Id = $id;";
        command.Parameters.AddWithValue("$amount", MoneyConverter.ToCents(amount));
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private static void Bind(SqliteCommand command, SavingsGoal goal)
    {
        command.Parameters.AddWithValue("$name", goal.Name);
        command.Parameters.AddWithValue("$target", MoneyConverter.ToCents(goal.TargetAmount));
        command.Parameters.AddWithValue("$saved", MoneyConverter.ToCents(goal.SavedAmount));
        object dateValue = goal.TargetDate.HasValue ? goal.TargetDate.Value.ToString("yyyy-MM-dd") : DBNull.Value;
        command.Parameters.AddWithValue("$date", dateValue);
    }

    private static SavingsGoal Map(SqliteDataReader reader)
    {
        DateTime? targetDate = reader.IsDBNull(4)
            ? null
            : DateTime.ParseExact(reader.GetString(4), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return new SavingsGoal(
            reader.GetInt32(0), reader.GetString(1),
            MoneyConverter.FromCents(reader.GetInt64(2)),
            MoneyConverter.FromCents(reader.GetInt64(3)), targetDate);
    }
}
