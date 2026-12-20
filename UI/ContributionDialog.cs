namespace HouseholdBudgetManager.UI;

internal sealed class ContributionDialog : Form
{
    private readonly NumericUpDown _amount = new() { DecimalPlaces = 2, Minimum = 0.01m, Maximum = 1_000_000_000m, Width = 250, ThousandsSeparator = true };
    public decimal Amount => _amount.Value;

    public ContributionDialog()
    {
        Text = "Dodaj wpłatę"; FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent; MinimizeBox = false; MaximizeBox = false;
        ClientSize = new Size(390, 125);
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 2 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.Controls.Add(new Label { Text = "Kwota (PLN)", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        table.Controls.Add(_amount, 1, 0);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = new Button { Text = "Dodaj", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Anuluj", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(save); buttons.Controls.Add(cancel); table.Controls.Add(buttons, 0, 1); table.SetColumnSpan(buttons, 2);
        Controls.Add(table); AcceptButton = save; CancelButton = cancel;
    }
}
