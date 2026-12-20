using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.UI;

internal sealed class TransactionDialog : Form
{
    private readonly ComboBox _kind = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250, FormattingEnabled = true };
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250 };
    private readonly NumericUpDown _amount = new() { DecimalPlaces = 2, Minimum = 0.01m, Maximum = 1_000_000_000m, Width = 250, ThousandsSeparator = true };
    private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Short, Width = 250 };
    private readonly TextBox _description = new() { Width = 250, MaxLength = 200 };
    private readonly List<Category> _categories;

    public TransactionKind Kind => (TransactionKind)_kind.SelectedItem!;
    public int CategoryId => ((Category)_category.SelectedItem!).Id;
    public decimal Amount => _amount.Value;
    public DateTime TransactionDate => _date.Value.Date;
    public string Description => _description.Text.Trim();

    public TransactionDialog(List<Category> categories, FinancialTransaction? existing = null)
    {
        _categories = categories;
        Text = existing is null ? "Dodaj transakcję" : "Edytuj transakcję";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(430, 300);
        BuildForm();

        _kind.Items.Add(TransactionKind.Income);
        _kind.Items.Add(TransactionKind.Expense);
        _kind.Format += (_, e) => e.Value = (TransactionKind)e.ListItem! == TransactionKind.Income ? "Przychód" : "Wydatek";
        _kind.SelectedIndexChanged += (_, _) => LoadCategories();
        _kind.SelectedItem = existing?.Kind ?? TransactionKind.Expense;

        if (existing is not null)
        {
            _amount.Value = existing.Amount;
            _date.Value = existing.Date;
            _description.Text = existing.Description;
            LoadCategories(existing.CategoryId);
        }
    }

    private void BuildForm()
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 6 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(table, 0, "Rodzaj", _kind);
        AddRow(table, 1, "Kategoria", _category);
        AddRow(table, 2, "Kwota (PLN)", _amount);
        AddRow(table, 3, "Data", _date);
        AddRow(table, 4, "Opis", _description);
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        var save = new Button { Text = "Zapisz", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Anuluj", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(save); buttons.Controls.Add(cancel);
        table.Controls.Add(buttons, 0, 5); table.SetColumnSpan(buttons, 2);
        Controls.Add(table);
        AcceptButton = save; CancelButton = cancel;
        save.Click += (_, e) =>
        {
            if (_category.SelectedItem is null || string.IsNullOrWhiteSpace(_description.Text))
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, "Wybierz kategorię i wpisz opis transakcji.", "Brak danych", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };
    }

    private void LoadCategories(int? selectedId = null)
    {
        if (_kind.SelectedItem is not TransactionKind selectedKind) return;
        _category.DataSource = _categories.Where(item => item.Kind == selectedKind).ToList();
        _category.DisplayMember = nameof(Category.Name);
        _category.ValueMember = nameof(Category.Id);
        if (selectedId.HasValue) _category.SelectedValue = selectedId.Value;
        if (_category.SelectedIndex < 0 && _category.Items.Count > 0) _category.SelectedIndex = 0;
    }

    private static void AddRow(TableLayoutPanel table, int row, string label, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        table.Controls.Add(new Label { Text = label, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, row);
        table.Controls.Add(control, 1, row);
    }
}
