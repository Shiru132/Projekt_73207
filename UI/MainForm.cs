using HouseholdBudgetManager.Models;
using HouseholdBudgetManager.Services;

namespace HouseholdBudgetManager.UI;

public sealed class MainForm : Form
{
    private readonly CategoryService _categoryService;
    private readonly TransactionService _transactionService;
    private readonly BudgetService _budgetService;
    private readonly SavingsGoalService _goalService;
    private readonly FinanceReportService _reportService;

    private readonly DataGridView _transactionsGrid = GridFactory.Create();
    private readonly DataGridView _categoriesGrid = GridFactory.Create();
    private readonly DataGridView _budgetsGrid = GridFactory.Create();
    private readonly DataGridView _goalsGrid = GridFactory.Create();
    private readonly Label _incomeLabel = new();
    private readonly Label _expenseLabel = new();
    private readonly Label _balanceLabel = new();
    private readonly Label _savingsLabel = new();
    private readonly Label _periodLabel = new();

    public MainForm(
        CategoryService categoryService,
        TransactionService transactionService,
        BudgetService budgetService,
        SavingsGoalService goalService,
        FinanceReportService reportService)
    {
        _categoryService = categoryService;
        _transactionService = transactionService;
        _budgetService = budgetService;
        _goalService = goalService;
        _reportService = reportService;

        Text = "Menedżer budżetu domowego i oszczędności";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 650);
        Size = new Size(1180, 760);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);

        BuildLayout();
        RefreshAll();
    }

    private void BuildLayout()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Color.FromArgb(31, 48, 69), Padding = new Padding(22, 12, 12, 8) };
        var title = new Label
        {
            Text = "Menedżer budżetu domowego i oszczędności",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 17f),
            AutoSize = true,
            Location = new Point(18, 8)
        };
        var subtitle = new Label
        {
            Text = "Kontroluj przychody, wydatki, limity i cele oszczędnościowe",
            ForeColor = Color.FromArgb(210, 220, 232),
            AutoSize = true,
            Location = new Point(20, 42)
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6) };
        tabs.TabPages.Add(BuildDashboardTab());
        tabs.TabPages.Add(BuildTransactionsTab());
        tabs.TabPages.Add(BuildCategoriesTab());
        tabs.TabPages.Add(BuildBudgetsTab());
        tabs.TabPages.Add(BuildGoalsTab());

        Controls.Add(tabs);
        Controls.Add(header);
    }

    private TabPage BuildDashboardTab()
    {
        var page = new TabPage("Podsumowanie") { BackColor = BackColor, Padding = new Padding(22) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Top, Height = 260, ColumnCount = 2, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));

        _periodLabel.Text = "Bieżący miesiąc";
        _periodLabel.Font = new Font("Segoe UI Semibold", 14f);
        _periodLabel.Dock = DockStyle.Fill;
        layout.Controls.Add(_periodLabel, 0, 0);
        layout.SetColumnSpan(_periodLabel, 2);

        ConfigureMetric(_incomeLabel, "Przychody");
        ConfigureMetric(_expenseLabel, "Wydatki");
        ConfigureMetric(_balanceLabel, "Bilans");
        ConfigureMetric(_savingsLabel, "Zgromadzone oszczędności");
        layout.Controls.Add(_incomeLabel, 0, 1);
        layout.Controls.Add(_expenseLabel, 1, 1);
        layout.Controls.Add(_balanceLabel, 0, 2);
        layout.Controls.Add(_savingsLabel, 1, 2);

        var info = new Label
        {
            Text = "Wybierz zakładkę, aby dodawać, edytować i usuwać dane. Informacje są zapisywane lokalnie w bazie SQLite. " +
                   "Kategorie przykładowe są tworzone automatycznie przy pierwszym uruchomieniu.",
            Dock = DockStyle.Top,
            Height = 70,
            Padding = new Padding(2, 20, 2, 2),
            ForeColor = Color.FromArgb(75, 85, 99)
        };
        page.Controls.Add(info);
        page.Controls.Add(layout);
        return page;
    }

    private static void ConfigureMetric(Label label, string caption)
    {
        label.Text = caption + "\n—";
        label.TextAlign = ContentAlignment.MiddleCenter;
        label.Font = new Font("Segoe UI Semibold", 13f);
        label.BackColor = Color.White;
        label.ForeColor = Color.FromArgb(31, 48, 69);
        label.Dock = DockStyle.Fill;
        label.Margin = new Padding(8);
        label.BorderStyle = BorderStyle.FixedSingle;
    }

    private TabPage BuildTransactionsTab()
    {
        var page = new TabPage("Transakcje");
        page.Controls.Add(CreateCrudLayout(_transactionsGrid,
            ("Dodaj", AddTransaction), ("Edytuj", EditTransaction), ("Usuń", DeleteTransaction), ("Odśwież", RefreshAll)));
        return page;
    }

    private TabPage BuildCategoriesTab()
    {
        var page = new TabPage("Kategorie");
        page.Controls.Add(CreateCrudLayout(_categoriesGrid,
            ("Dodaj", AddCategory), ("Zmień nazwę", EditCategory), ("Usuń", DeleteCategory), ("Odśwież", RefreshAll)));
        return page;
    }

    private TabPage BuildBudgetsTab()
    {
        var page = new TabPage("Budżety");
        page.Controls.Add(CreateCrudLayout(_budgetsGrid,
            ("Dodaj", AddBudget), ("Edytuj", EditBudget), ("Usuń", DeleteBudget), ("Odśwież", RefreshAll)));
        return page;
    }

    private TabPage BuildGoalsTab()
    {
        var page = new TabPage("Cele oszczędnościowe");
        page.Controls.Add(CreateCrudLayout(_goalsGrid,
            ("Dodaj cel", AddGoal), ("Edytuj", EditGoal), ("Dodaj wpłatę", AddContribution), ("Usuń", DeleteGoal), ("Odśwież", RefreshAll)));
        return page;
    }

    private static Control CreateCrudLayout(DataGridView grid, params (string Text, Action Click)[] actions)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        foreach (var action in actions)
        {
            var button = new Button
            {
                Text = action.Text,
                AutoSize = true,
                Height = 32,
                Padding = new Padding(10, 2, 10, 2),
                BackColor = Color.FromArgb(232, 238, 245),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 0, 8, 8)
            };
            button.Click += (_, _) => action.Click();
            toolbar.Controls.Add(button);
        }
        panel.Controls.Add(grid);
        panel.Controls.Add(toolbar);
        return panel;
    }

    private void RefreshAll()
    {
        RefreshTransactions();
        RefreshCategories();
        RefreshBudgets();
        RefreshGoals();
        RefreshDashboard();
    }

    private void RefreshTransactions()
    {
        _transactionsGrid.DataSource = _transactionService.GetAll().Select(item => new
        {
            item.Id,
            Typ = item.DisplayType,
            Kwota = item.Amount.ToString("N2") + " zł",
            Data = item.Date.ToString("dd.MM.yyyy"),
            Kategoria = item.CategoryName,
            Opis = item.Description
        }).ToList();
        GridFactory.HideId(_transactionsGrid);
    }

    private void RefreshCategories()
    {
        _categoriesGrid.DataSource = _categoryService.GetAll().Select(item => new
        {
            item.Id,
            Nazwa = item.Name,
            Typ = item.KindLabel
        }).ToList();
        GridFactory.HideId(_categoriesGrid);
    }

    private void RefreshBudgets()
    {
        _budgetsGrid.DataSource = _budgetService.GetAll().Select(item => new
        {
            item.Id,
            Okres = item.PeriodLabel,
            Kategoria = item.CategoryName,
            Limit = item.LimitAmount.ToString("N2") + " zł",
            Wydano = item.SpentAmount.ToString("N2") + " zł",
            Pozostało = item.RemainingAmount.ToString("N2") + " zł",
            Status = item.IsExceeded ? "Przekroczony" : "W normie"
        }).ToList();
        GridFactory.HideId(_budgetsGrid);
    }

    private void RefreshGoals()
    {
        _goalsGrid.DataSource = _goalService.GetAll().Select(item => new
        {
            item.Id,
            Cel = item.Name,
            Zebrano = item.SavedAmount.ToString("N2") + " zł",
            KwotaDocelowa = item.TargetAmount.ToString("N2") + " zł",
            Postęp = item.ProgressPercentage.ToString("N0") + "%",
            Termin = item.TargetDate?.ToString("dd.MM.yyyy") ?? "Nie określono",
            Status = item.IsCompleted ? "Osiągnięty" : "W trakcie"
        }).ToList();
        GridFactory.HideId(_goalsGrid);
    }

    private void RefreshDashboard()
    {
        DateTime now = DateTime.Today;
        FinancialSummary summary = _reportService.CreateMonthlySummary(now.Year, now.Month);
        _periodLabel.Text = $"Podsumowanie: {now:MMMM yyyy}";
        _incomeLabel.Text = $"Przychody\n{summary.TotalIncome:N2} zł";
        _expenseLabel.Text = $"Wydatki\n{summary.TotalExpenses:N2} zł";
        _balanceLabel.Text = $"Bilans\n{summary.Balance:N2} zł";
        _savingsLabel.Text = $"Zgromadzone oszczędności\n{_reportService.GetTotalSaved():N2} zł";
    }

    private void AddTransaction()
    {
        using var dialog = new TransactionDialog(_categoryService.GetAll());
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _transactionService.Add(dialog.Kind, dialog.Amount, dialog.TransactionDate, dialog.Description, dialog.CategoryId));
        RefreshAll();
    }

    private void EditTransaction()
    {
        int? id = GridFactory.SelectedId(_transactionsGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        var item = _transactionService.GetAll().FirstOrDefault(x => x.Id == id.Value);
        if (item is null) return;
        using var dialog = new TransactionDialog(_categoryService.GetAll(), item);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _transactionService.Update(item.Id, dialog.Kind, dialog.Amount, dialog.TransactionDate, dialog.Description, dialog.CategoryId));
        RefreshAll();
    }

    private void DeleteTransaction()
    {
        int? id = GridFactory.SelectedId(_transactionsGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        if (ConfirmDelete("transakcję")) RunSafely(() => _transactionService.Delete(id.Value));
        RefreshAll();
    }

    private void AddCategory()
    {
        using var dialog = new CategoryDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _categoryService.Add(dialog.CategoryName, dialog.Kind));
        RefreshAll();
    }

    private void EditCategory()
    {
        int? id = GridFactory.SelectedId(_categoriesGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        Category? category = _categoryService.GetAll().FirstOrDefault(x => x.Id == id.Value);
        if (category is null) return;
        using var dialog = new CategoryDialog(category);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _categoryService.Rename(category.Id, dialog.CategoryName));
        RefreshAll();
    }

    private void DeleteCategory()
    {
        int? id = GridFactory.SelectedId(_categoriesGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        if (ConfirmDelete("kategorię"))
            RunSafely(() =>
            {
                if (!_categoryService.Delete(id.Value)) throw new InvalidOperationException("Nie znaleziono kategorii.");
            });
        RefreshAll();
    }

    private void AddBudget()
    {
        using var dialog = new BudgetDialog(_categoryService.GetAll());
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _budgetService.Add(dialog.CategoryId, dialog.Year, dialog.Month, dialog.LimitAmount));
        RefreshAll();
    }

    private void EditBudget()
    {
        int? id = GridFactory.SelectedId(_budgetsGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        MonthlyBudget? budget = _budgetService.GetAll().FirstOrDefault(x => x.Id == id.Value);
        if (budget is null) return;
        using var dialog = new BudgetDialog(_categoryService.GetAll(), budget);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _budgetService.Update(budget.Id, dialog.CategoryId, dialog.Year, dialog.Month, dialog.LimitAmount));
        RefreshAll();
    }

    private void DeleteBudget()
    {
        int? id = GridFactory.SelectedId(_budgetsGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        if (ConfirmDelete("budżet")) RunSafely(() => _budgetService.Delete(id.Value));
        RefreshAll();
    }

    private void AddGoal()
    {
        using var dialog = new SavingsGoalDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _goalService.Add(dialog.GoalName, dialog.TargetAmount, dialog.TargetDate));
        RefreshAll();
    }

    private void EditGoal()
    {
        int? id = GridFactory.SelectedId(_goalsGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        SavingsGoal? goal = _goalService.GetAll().FirstOrDefault(x => x.Id == id.Value);
        if (goal is null) return;
        using var dialog = new SavingsGoalDialog(goal);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() => _goalService.Update(goal.Id, dialog.GoalName, dialog.TargetAmount, dialog.SavedAmount, dialog.TargetDate));
        RefreshAll();
    }

    private void AddContribution()
    {
        int? id = GridFactory.SelectedId(_goalsGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        using var dialog = new ContributionDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        RunSafely(() =>
        {
            if (!_goalService.AddContribution(id.Value, dialog.Amount))
                throw new InvalidOperationException("Nie znaleziono celu oszczędnościowego.");
        });
        RefreshAll();
    }

    private void DeleteGoal()
    {
        int? id = GridFactory.SelectedId(_goalsGrid);
        if (id is null) { ShowSelectRowMessage(); return; }
        if (ConfirmDelete("cel oszczędnościowy")) RunSafely(() => _goalService.Delete(id.Value));
        RefreshAll();
    }

    private void RunSafely(Action action)
    {
        try { action(); }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Nie udało się wykonać operacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private bool ConfirmDelete(string objectName)
        => MessageBox.Show(this, $"Czy na pewno usunąć {objectName}?", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private void ShowSelectRowMessage()
        => MessageBox.Show(this, "Najpierw zaznacz rekord na liście.", "Brak zaznaczenia", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
