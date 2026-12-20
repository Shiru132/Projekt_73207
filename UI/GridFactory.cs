namespace HouseholdBudgetManager.UI;

internal static class GridFactory
{
    public static DataGridView Create()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.Fixed3D
        };
    }

    public static int? SelectedId(DataGridView grid)
    {
        if (grid.SelectedRows.Count == 0) return null;
        object? value = grid.SelectedRows[0].Cells["Id"].Value;
        return value is null ? null : Convert.ToInt32(value);
    }

    public static void HideId(DataGridView grid)
    {
        if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;
    }
}
