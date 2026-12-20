using Microsoft.Data.Sqlite;

namespace HouseholdBudgetManager.Data;

public sealed class DatabaseContext
{
    private readonly string _connectionString;

    public string DatabasePath { get; }

    public DatabaseContext()
    {
        string appDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HouseholdBudgetManager");
        Directory.CreateDirectory(appDirectory);
        DatabasePath = Path.Combine(appDirectory, "household-budget.db");

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
            Cache = SqliteCacheMode.Shared
        };
        _connectionString = builder.ToString();
    }

    public SqliteConnection CreateConnection() => new(_connectionString);

    public void Initialize()
    {
        using var connection = CreateConnection();
        connection.Open();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Categories (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Kind INTEGER NOT NULL CHECK (Kind IN (0, 1)),
                    UNIQUE(Name, Kind)
                );

                CREATE TABLE IF NOT EXISTS Transactions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    AmountCents INTEGER NOT NULL CHECK (AmountCents > 0),
                    TransactionDate TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    Kind INTEGER NOT NULL CHECK (Kind IN (0, 1)),
                    CategoryId INTEGER NOT NULL,
                    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE RESTRICT
                );

                CREATE INDEX IF NOT EXISTS IX_Transactions_Date ON Transactions(TransactionDate);
                CREATE INDEX IF NOT EXISTS IX_Transactions_CategoryId ON Transactions(CategoryId);

                CREATE TABLE IF NOT EXISTS MonthlyBudgets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CategoryId INTEGER NOT NULL,
                    BudgetYear INTEGER NOT NULL,
                    BudgetMonth INTEGER NOT NULL CHECK (BudgetMonth BETWEEN 1 AND 12),
                    LimitCents INTEGER NOT NULL CHECK (LimitCents > 0),
                    UNIQUE(CategoryId, BudgetYear, BudgetMonth),
                    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE RESTRICT
                );

                CREATE TABLE IF NOT EXISTS SavingsGoals (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    TargetCents INTEGER NOT NULL CHECK (TargetCents > 0),
                    SavedCents INTEGER NOT NULL DEFAULT 0 CHECK (SavedCents >= 0),
                    TargetDate TEXT NULL
                );
                """;
            command.ExecuteNonQuery();
        }

        SeedDefaultCategories(connection);
    }

    private static void SeedDefaultCategories(SqliteConnection connection)
    {
        using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM Categories;";
        long count = (long)(countCommand.ExecuteScalar() ?? 0L);
        if (count > 0) return;

        var defaults = new (string Name, int Kind)[]
        {
            ("Wynagrodzenie", 0), ("Premia", 0), ("Inne przychody", 0),
            ("Jedzenie", 1), ("Transport", 1), ("Mieszkanie", 1),
            ("Rachunki", 1), ("Rozrywka", 1), ("Zdrowie", 1), ("Inne wydatki", 1)
        };

        using var transaction = connection.BeginTransaction();
        foreach (var item in defaults)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "INSERT INTO Categories(Name, Kind) VALUES ($name, $kind);";
            command.Parameters.AddWithValue("$name", item.Name);
            command.Parameters.AddWithValue("$kind", item.Kind);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }
}
