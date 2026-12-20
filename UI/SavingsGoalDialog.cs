using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.UI;

internal sealed class SavingsGoalDialog : Form
{
    private readonly TextBox _name = new() { Width = 250, MaxLength = 80 };
    private readonly NumericUpDown _target = new() { DecimalPlaces = 2, Minimum = 0.01m, Maximum = 1_000_000_000m, Width = 250, ThousandsSeparator = true };
    private readonly NumericUpDown _saved = new() { DecimalPlaces = 2, Minimum = 0m, Maximum = 1_000_000_000m, Width = 250, ThousandsSeparator = true };
    private readonly CheckBox _hasDate = new() { Text = "Określ termin", AutoSize = true };
    private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Short, Width = 250, Enabled = false };
    public string GoalName => _name.Text.Trim();
    public decimal TargetAmount => _target.Value;
    public decimal SavedAmount => _saved.Value;
    public DateTime? TargetDate => _hasDate.Checked ? _date.Value.Date : null;

    public SavingsGoalDialog(SavingsGoal? existing = null)
    {
        Text = existing is null ? "Dodaj cel oszczędnościowy" : "Edytuj cel oszczędnościowy";
        FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false; MaximizeBox = false; ClientSize = new Size(450, 300);
        _name.Text = existing?.Name ?? string.Empty;
        _target.Value = existing?.TargetAmount ?? 1000m;
        _saved.Value = existing?.SavedAmount ?? 0m;
        _hasDate.Checked = existing?.TargetDate is not null;
        _date.Enabled = _hasDate.Checked;
        _date.Value = existing?.TargetDate ?? DateTime.Today.AddMonths(3);
        _hasDate.CheckedChanged += (_, _) => _date.Enabled = _hasDate.Checked;

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 6 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(table, 0, "Nazwa celu", _name); AddRow(table, 1, "Kwota docelowa", _target); AddRow(table, 2, "Zebrano", _saved);
        AddRow(table, 3, "Termin", _hasDate); AddRow(table, 4, "Data", _date);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = new Button { Text = "Zapisz", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Anuluj", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(save); buttons.Controls.Add(cancel); table.Controls.Add(buttons, 0, 5); table.SetColumnSpan(buttons, 2);
        Controls.Add(table); AcceptButton = save; CancelButton = cancel;
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_name.Text) || _target.Value <= 0m)
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, "Sprawdź nazwę i kwoty celu.", "Nieprawidłowe dane", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
