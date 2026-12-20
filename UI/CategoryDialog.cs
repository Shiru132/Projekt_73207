using HouseholdBudgetManager.Models;

namespace HouseholdBudgetManager.UI;

internal sealed class CategoryDialog : Form
{
    private readonly TextBox _name = new() { Width = 250, MaxLength = 50 };
    private readonly ComboBox _kind = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250, FormattingEnabled = true };
    public string CategoryName => _name.Text.Trim();
    public TransactionKind Kind => (TransactionKind)_kind.SelectedItem!;

    public CategoryDialog(Category? existing = null)
    {
        Text = existing is null ? "Dodaj kategorię" : "Zmień nazwę kategorii";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false; MaximizeBox = false;
        ClientSize = new Size(430, 175);
        _kind.Items.Add(TransactionKind.Income); _kind.Items.Add(TransactionKind.Expense);
        _kind.Format += (_, e) => e.Value = (TransactionKind)e.ListItem! == TransactionKind.Income ? "Przychód" : "Wydatek";
        _kind.SelectedItem = existing?.Kind ?? TransactionKind.Expense;
        _name.Text = existing?.Name ?? string.Empty;
        _kind.Enabled = existing is null;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(layout, 0, "Nazwa", _name); AddRow(layout, 1, "Typ", _kind);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = new Button { Text = "Zapisz", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Anuluj", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(save); buttons.Controls.Add(cancel); layout.Controls.Add(buttons, 0, 2); layout.SetColumnSpan(buttons, 2);
        Controls.Add(layout); AcceptButton = save; CancelButton = cancel;
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_name.Text))
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, "Podaj nazwę kategorii.", "Brak danych", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
