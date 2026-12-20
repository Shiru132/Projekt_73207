using HouseholdBudgetManager.Models;
using Microsoft.Data.Sqlite;

namespace HouseholdBudgetManager.Data.Repositories;

public sealed class CategoryRepository
{
    private readonly DatabaseContext _database;
    public CategoryRepository(DatabaseContext database) => _database = database;

    public List<Category> GetAll()
    {
        var result = new List<Category>();
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Kind FROM Categories ORDER BY Kind, Name;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
            result.Add(new Category(reader.GetString(1), (TransactionKind)reader.GetInt32(2), reader.GetInt32(0)));
        return result;
    }

    public Category? GetById(int id)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Kind FROM Categories WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read()
            ? new Category(reader.GetString(1), (TransactionKind)reader.GetInt32(2), reader.GetInt32(0))
            : null;
    }

    public int Add(Category category)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Categories(Name, Kind) VALUES ($name, $kind); SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$name", category.Name);
        command.Parameters.AddWithValue("$kind", (int)category.Kind);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void UpdateName(int id, string name)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Categories SET Name = $name WHERE Id = $id;";
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("Nie znaleziono kategorii.");
    }

    public bool Delete(int id)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Categories WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }
}
