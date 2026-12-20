using HouseholdBudgetManager.Data;
using HouseholdBudgetManager.Data.Repositories;
using HouseholdBudgetManager.Services;
using HouseholdBudgetManager.UI;

namespace HouseholdBudgetManager;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var database = new DatabaseContext();
            database.Initialize();

            var categoryRepository = new CategoryRepository(database);
            var transactionRepository = new TransactionRepository(database);
            var budgetRepository = new BudgetRepository(database);
            var savingsGoalRepository = new SavingsGoalRepository(database);

            var categoryService = new CategoryService(categoryRepository);
            var transactionService = new TransactionService(transactionRepository, categoryRepository);
            var budgetService = new BudgetService(budgetRepository, categoryRepository);
            var savingsGoalService = new SavingsGoalService(savingsGoalRepository);
            var reportService = new FinanceReportService(transactionRepository, savingsGoalRepository);

            Application.Run(new MainForm(
                categoryService,
                transactionService,
                budgetService,
                savingsGoalService,
                reportService));
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Nie udało się uruchomić aplikacji.\n\n{exception.Message}",
                "Błąd uruchomienia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
