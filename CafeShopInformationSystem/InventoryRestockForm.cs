using System.Data;
using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

/// <summary>
/// Transaction 2 — Inventory Restocking
/// Records restocking of ingredients/supplies with supplier details.
/// </summary>
public sealed class InventoryRestockForm : Form
{
    private readonly ComboBox        _cmbProduct;
    private readonly TextBox         _txtSupplier;
    private readonly NumericUpDown   _nudQty;
    private readonly TextBox         _txtUnitCost;
    private readonly Label           _lblTotalCost;
    private readonly DateTimePicker  _dtpDate;
    private readonly TextBox         _txtNotes;
    private readonly DataGridView    _grid;
    private readonly Label           _statusLabel;

    public InventoryRestockForm()
    {
        AppTheme.StyleForm(this, "Cafe Shop | Inventory Restocking Transaction");
        ClientSize  = new Size(1160, 720);
        MaximizeBox = false;

        Label title = new()
        {
            Text = "Inventory Restocking Transaction", Font = AppTheme.HeaderFont(22),
            ForeColor = AppTheme.Ink, Location = new Point(30, 18), AutoSize = true
        };
        Label sub = new()
        {
            Text = "Record supplier deliveries and update stock levels.",
            Font = AppTheme.BodyFont(10), ForeColor = AppTheme.SoftText,
            Location = new Point(32, 54), AutoSize = true
        };

        // ── Left card — entry form ────────────────────────────────────────────
        Panel formCard = AppTheme.CreateCard(new Rectangle(24, 86, 500, 590));

        Label lTitle2 = new()
        {
            Text = "New Restock Entry", Font = AppTheme.HeaderFont(16),
            ForeColor = AppTheme.Ink, Location = new Point(24, 20), AutoSize = true
        };

        int y = 60;
        const int gap = 14;

        Label lProd = MkLabel("Product / Ingredient", new Point(24, y)); y += 22;
        _cmbProduct = MkCombo(new Point(24, y), 452); y += 34 + gap;

        Label lSupp = MkLabel("Supplier Name", new Point(24, y)); y += 22;
        _txtSupplier = AppTheme.CreateTextBox(new Point(24, y), 452); y += 28 + gap;

        Label lQty = MkLabel("Quantity Added", new Point(24, y)); y += 22;
        _nudQty = new NumericUpDown
        {
            Location = new Point(24, y), Width = 200, Minimum = 1, Maximum = 99999,
            Value = 1, BackColor = Color.FromArgb(31, 26, 36),
            ForeColor = AppTheme.Ink, Font = AppTheme.BodyFont(11)
        };
        _nudQty.ValueChanged += RecalcTotal;
        y += 34 + gap;

        Label lCost = MkLabel("Unit Cost (PHP)", new Point(24, y)); y += 22;
        _txtUnitCost = AppTheme.CreateTextBox(new Point(24, y), 200);
        _txtUnitCost.TextChanged += RecalcTotal;
        y += 28 + gap;

        _lblTotalCost = new Label
        {
            Text = "Total Cost:  PHP 0.00", Font = AppTheme.HeaderFont(13),
            ForeColor = AppTheme.Caramel, Location = new Point(24, y), AutoSize = true
        };
        y += 34 + gap;

        Label lDate = MkLabel("Restock Date", new Point(24, y)); y += 22;
        _dtpDate = new DateTimePicker
        {
            Location = new Point(24, y), Width = 200,
            Format = DateTimePickerFormat.Short, Value = DateTime.Today
        };
        y += 34 + gap;

        Label lNotes = MkLabel("Notes (optional)", new Point(24, y)); y += 22;
        _txtNotes = AppTheme.CreateTextBox(new Point(24, y), 452); y += 28 + gap + 8;

        Button btnSave = AppTheme.CreatePrimaryButton("Save Restock", new Point(24, y), new Size(200, 44));
        btnSave.Click += BtnSave_Click;

        Button btnClear = AppTheme.CreateSecondaryButton("Clear", new Point(238, y), new Size(120, 44));
        btnClear.Click += (_, _) => ClearForm();

        formCard.Controls.AddRange([lTitle2, lProd, _cmbProduct, lSupp, _txtSupplier,
            lQty, _nudQty, lCost, _txtUnitCost, _lblTotalCost, lDate, _dtpDate,
            lNotes, _txtNotes, btnSave, btnClear]);

        // ── Right card — history grid ─────────────────────────────────────────
        Panel gridCard = AppTheme.CreateCard(new Rectangle(540, 86, 596, 590));

        Label lHistory = new()
        {
            Text = "Restock History", Font = AppTheme.HeaderFont(16),
            ForeColor = AppTheme.Ink, Location = new Point(24, 20), AutoSize = true
        };

        Button btnRefresh = AppTheme.CreateSecondaryButton("⟳ Refresh", new Point(440, 14), new Size(120, 34));
        btnRefresh.Click += (_, _) => LoadHistory();

        _grid = new DataGridView
        {
            Location = new Point(24, 60), Size = new Size(548, 500),
            ReadOnly = true, AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.FromArgb(31, 26, 36), BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, ColumnHeadersHeight = 34,
            RowTemplate = { Height = 28 }
        };
        _grid.DefaultCellStyle.BackColor = Color.FromArgb(31, 26, 36);
        _grid.DefaultCellStyle.ForeColor = AppTheme.Ink;
        _grid.DefaultCellStyle.SelectionBackColor = AppTheme.Berry;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Espresso;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Ink;
        _grid.EnableHeadersVisualStyles = false;

        gridCard.Controls.AddRange([lHistory, btnRefresh, _grid]);

        _statusLabel = new Label
        {
            Text = "Ready.", Font = AppTheme.BodyFont(9), ForeColor = AppTheme.Matcha,
            Location = new Point(30, 688), AutoSize = true
        };

        Controls.AddRange([title, sub, formCard, gridCard, _statusLabel]);

        LoadProducts();
        LoadHistory();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Label MkLabel(string text, Point loc) => new()
    {
        Text = text, Location = loc, AutoSize = true,
        ForeColor = AppTheme.SoftText, Font = AppTheme.BodyFont(10)
    };

    private static ComboBox MkCombo(Point loc, int width) => new()
    {
        Location = loc, Width = width, DropDownStyle = ComboBoxStyle.DropDownList,
        BackColor = Color.FromArgb(31, 26, 36), ForeColor = AppTheme.Ink,
        FlatStyle = FlatStyle.Flat, Font = AppTheme.BodyFont(11)
    };

    private void SetStatus(string msg, bool err = false)
    {
        _statusLabel.Text = msg;
        _statusLabel.ForeColor = err ? AppTheme.Berry : AppTheme.Matcha;
    }

    private void RecalcTotal(object? sender, EventArgs e)
    {
        if (decimal.TryParse(_txtUnitCost.Text, out decimal cost))
            _lblTotalCost.Text = $"Total Cost:  PHP {cost * (int)_nudQty.Value:N2}";
        else
            _lblTotalCost.Text = "Total Cost:  PHP 0.00";
    }

    // ── Data loaders ──────────────────────────────────────────────────────────

    private void LoadProducts()
    {
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlCommand cmd = new(
                "SELECT p.product_id, p.product_name, i.stock_qty FROM products p " +
                "JOIN inventory i ON i.product_id=p.product_id ORDER BY p.product_name", conn);
            using MySqlDataReader r = cmd.ExecuteReader();
            _cmbProduct.Items.Clear();
            while (r.Read())
                _cmbProduct.Items.Add(new ProdItem(r.GetInt32(0), r.GetString(1), r.GetInt32(2)));
            if (_cmbProduct.Items.Count > 0) _cmbProduct.SelectedIndex = 0;
        }
        catch (Exception ex) { SetStatus($"Error loading products: {ex.Message}", true); }
    }

    private void LoadHistory()
    {
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            const string sql =
                "SELECT rt.restock_id, p.product_name, rt.supplier_name, rt.qty_added, " +
                "rt.unit_cost, rt.total_cost, rt.restock_date, rt.notes " +
                "FROM restock_transactions rt " +
                "JOIN products p ON p.product_id=rt.product_id " +
                "ORDER BY rt.restock_date DESC, rt.restock_id DESC LIMIT 100";
            using MySqlCommand cmd = new(sql, conn);
            using MySqlDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);

            if (dt.Columns.Contains("restock_id"))    dt.Columns["restock_id"]!.ColumnName    = "ID";
            if (dt.Columns.Contains("product_name"))  dt.Columns["product_name"]!.ColumnName  = "Product";
            if (dt.Columns.Contains("supplier_name")) dt.Columns["supplier_name"]!.ColumnName = "Supplier";
            if (dt.Columns.Contains("qty_added"))     dt.Columns["qty_added"]!.ColumnName     = "Qty Added";
            if (dt.Columns.Contains("unit_cost"))     dt.Columns["unit_cost"]!.ColumnName     = "Unit Cost";
            if (dt.Columns.Contains("total_cost"))    dt.Columns["total_cost"]!.ColumnName    = "Total Cost";
            if (dt.Columns.Contains("restock_date"))  dt.Columns["restock_date"]!.ColumnName  = "Date";

            _grid.DataSource = dt;
            SetStatus($"{dt.Rows.Count} restock record(s) loaded.");
        }
        catch (Exception ex) { SetStatus($"Error loading history: {ex.Message}", true); }
    }

    // ── Save ──────────────────────────────────────────────────────────────────

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_cmbProduct.SelectedItem is not ProdItem prod)
        {
            MessageBox.Show("Select a product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_txtSupplier.Text))
        {
            MessageBox.Show("Supplier name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!decimal.TryParse(_txtUnitCost.Text, out decimal unitCost) || unitCost < 0)
        {
            MessageBox.Show("Enter a valid unit cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int qty = (int)_nudQty.Value;
        decimal totalCost = unitCost * qty;

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlTransaction tx = conn.BeginTransaction();

            // Insert restock record
            using MySqlCommand cmdR = new(
                "INSERT INTO restock_transactions (product_id, supplier_name, qty_added, unit_cost, total_cost, restock_date, notes) " +
                "VALUES (@pid, @sup, @qty, @uc, @tc, @dt, @notes)", conn, tx);
            cmdR.Parameters.AddWithValue("@pid",   prod.Id);
            cmdR.Parameters.AddWithValue("@sup",   _txtSupplier.Text.Trim());
            cmdR.Parameters.AddWithValue("@qty",   qty);
            cmdR.Parameters.AddWithValue("@uc",    unitCost);
            cmdR.Parameters.AddWithValue("@tc",    totalCost);
            cmdR.Parameters.AddWithValue("@dt",    _dtpDate.Value.ToString("yyyy-MM-dd"));
            cmdR.Parameters.AddWithValue("@notes", _txtNotes.Text.Trim());
            cmdR.ExecuteNonQuery();

            // Update inventory stock
            using MySqlCommand cmdI = new(
                "UPDATE inventory SET stock_qty = stock_qty + @qty, updated_at = NOW() WHERE product_id = @pid",
                conn, tx);
            cmdI.Parameters.AddWithValue("@qty", qty);
            cmdI.Parameters.AddWithValue("@pid", prod.Id);
            cmdI.ExecuteNonQuery();

            tx.Commit();
            SetStatus($"Restock saved. {prod.Name} stock updated (+{qty} units).");
            MessageBox.Show($"Restock recorded!\n{prod.Name}: +{qty} units\nTotal Cost: PHP {totalCost:N2}",
                "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadHistory();
        }
        catch (Exception ex)
        {
            SetStatus($"Error saving restock: {ex.Message}", true);
            MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _txtSupplier.Text = "";
        _txtUnitCost.Text = "";
        _txtNotes.Text    = "";
        _nudQty.Value     = 1;
        _dtpDate.Value    = DateTime.Today;
        _lblTotalCost.Text = "Total Cost:  PHP 0.00";
        if (_cmbProduct.Items.Count > 0) _cmbProduct.SelectedIndex = 0;
    }

    private sealed record ProdItem(int Id, string Name, int Stock)
    {
        public override string ToString() => $"{Name}  (Stock: {Stock})";
    }
}
