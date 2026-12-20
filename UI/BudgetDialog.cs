using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.UI;

internal sealed class BudgetDialog : Form
{
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250 };
    private readonly NumericUpDown _amount = new() { DecimalPlaces = 2, Minimum = 0.01m, Maximum = 1_000_000_000m, Width = 250, ThousandsSeparator = true };
    private readonly NumericUpDown _month = new() { Minimum = 1, Maximum = 12, Width = 250 };
    private readonly NumericUpDown _year = new() { Minimum = 2000, Maximum = 2100, Width = 250 };
    public int CategoryId => ((Category)_category.SelectedItem!).Id;
    public decimal LimitAmount => _amount.Value;
    public int Month => (int)_month.Value;
    public int Year => (int)_year.Value;

    public BudgetDialog(List<Category> categories, MonthlyBudget? existing = null)
    {
        Text = existing is null ? "Dodaj budżet" : "Edytuj budżet";
        FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false; MaximizeBox = false; ClientSize = new Size(430, 255);
        _category.DataSource = categories.Where(x => x.Kind == TransactionKind.Expense).ToList();
        _category.DisplayMember = nameof(Category.Name); _category.ValueMember = nameof(Category.Id);
        _month.Value = existing?.Month ?? DateTime.Today.Month;
        _year.Value = existing?.Year ?? DateTime.Today.Year;
        _amount.Value = existing?.LimitAmount ?? 500m;
        if (existing is not null) _category.SelectedValue = existing.CategoryId;

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 5 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(table, 0, "Kategoria", _category); AddRow(table, 1, "Miesiąc", _month); AddRow(table, 2, "Rok", _year); AddRow(table, 3, "Limit (PLN)", _amount);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = new Button { Text = "Zapisz", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Anuluj", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(save); buttons.Controls.Add(cancel); table.Controls.Add(buttons, 0, 4); table.SetColumnSpan(buttons, 2);
        Controls.Add(table); AcceptButton = save; CancelButton = cancel;
        save.Click += (_, _) =>
        {
            if (_category.SelectedItem is null)
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, "Najpierw dodaj kategorię wydatków.", "Brak kategorii", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };
    }

    private static void AddRow(TableLayoutPanel table, int row, string caption, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        table.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        table.Controls.Add(control, 1, row);
    }
}
