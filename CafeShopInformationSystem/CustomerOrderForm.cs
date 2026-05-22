using System.Data;
using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

/// <summary>
/// Transaction 1 — Customer Order
/// Handles customer selection, menu items, quantities, total, and payment.
/// </summary>
public sealed class CustomerOrderForm : Form
{
    // ── Left panel controls ───────────────────────────────────────────────────
    private readonly ComboBox   _cmbCustomer;
    private readonly ComboBox   _cmbProduct;
    private readonly NumericUpDown _nudQty;
    private readonly Label      _lblUnitPrice;
    private readonly DataGridView _gridItems;
    private readonly Label      _lblSubtotal;

    // ── Right panel controls ──────────────────────────────────────────────────
    private readonly ComboBox   _cmbPayment;
    private readonly TextBox    _txtTendered;
    private readonly Label      _lblChange;
    private readonly TextBox    _txtNotes;
    private readonly Label      _lblTotal;
    private readonly Label      _statusLabel;

    private decimal _unitPrice = 0m;
    private readonly DataTable  _itemsTable;

    public CustomerOrderForm()
    {
        AppTheme.StyleForm(this, "Cafe Shop | Customer Order Transaction");
        ClientSize  = new Size(1160, 720);
        MaximizeBox = false;

        // ── Page header ───────────────────────────────────────────────────────
        Label title = new()
        {
            Text = "Customer Order Transaction", Font = AppTheme.HeaderFont(22),
            ForeColor = AppTheme.Ink, Location = new Point(30, 18), AutoSize = true
        };
        Label sub = new()
        {
            Text = "Select customer, add menu items, then process payment.",
            Font = AppTheme.BodyFont(10), ForeColor = AppTheme.SoftText,
            Location = new Point(32, 54), AutoSize = true
        };

        // ── Left card — order builder ─────────────────────────────────────────
        Panel leftCard = AppTheme.CreateCard(new Rectangle(24, 86, 680, 590));

        Label lCustomer = MkLabel("Customer", new Point(24, 22));
        _cmbCustomer = MkCombo(new Point(24, 44), 630);

        Label lProduct = MkLabel("Menu Item", new Point(24, 96));
        _cmbProduct = MkCombo(new Point(24, 118), 420);
        _cmbProduct.SelectedIndexChanged += CmbProduct_Changed;

        Label lQty = MkLabel("Qty", new Point(460, 96));
        _nudQty = new NumericUpDown
        {
            Location = new Point(460, 118), Width = 80, Minimum = 1, Maximum = 999,
            Value = 1, BackColor = Color.FromArgb(31, 26, 36),
            ForeColor = AppTheme.Ink, Font = AppTheme.BodyFont(11)
        };

        _lblUnitPrice = new Label
        {
            Text = "Unit Price: PHP 0.00", Font = AppTheme.BodyFont(10),
            ForeColor = AppTheme.Matcha, Location = new Point(556, 122), AutoSize = true
        };

        Button btnAdd = AppTheme.CreatePrimaryButton("+ Add Item", new Point(24, 162), new Size(140, 38));
        btnAdd.Click += BtnAdd_Click;

        Button btnRemove = AppTheme.CreateSecondaryButton("Remove Selected", new Point(176, 162), new Size(160, 38));
        btnRemove.Click += BtnRemove_Click;

        // Items grid
        _itemsTable = new DataTable();
        _itemsTable.Columns.Add("product_id", typeof(int));
        _itemsTable.Columns.Add("Item");
        _itemsTable.Columns.Add("Qty",        typeof(int));
        _itemsTable.Columns.Add("Unit Price", typeof(decimal));
        _itemsTable.Columns.Add("Line Total", typeof(decimal));

        _gridItems = new DataGridView
        {
            Location = new Point(24, 214), Size = new Size(630, 300),
            ReadOnly = true, AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.FromArgb(31, 26, 36), BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, ColumnHeadersHeight = 34,
            RowTemplate = { Height = 28 }
        };
        _gridItems.DefaultCellStyle.BackColor = Color.FromArgb(31, 26, 36);
        _gridItems.DefaultCellStyle.ForeColor = AppTheme.Ink;
        _gridItems.DefaultCellStyle.SelectionBackColor = AppTheme.Berry;
        _gridItems.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Espresso;
        _gridItems.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Ink;
        _gridItems.EnableHeadersVisualStyles = false;
        _gridItems.DataSource = _itemsTable;

        _lblSubtotal = new Label
        {
            Text = "Order Total:  PHP 0.00", Font = AppTheme.HeaderFont(14),
            ForeColor = AppTheme.Caramel, Location = new Point(24, 526), AutoSize = true
        };

        leftCard.Controls.AddRange([lCustomer, _cmbCustomer, lProduct, _cmbProduct,
            lQty, _nudQty, _lblUnitPrice, btnAdd, btnRemove, _gridItems, _lblSubtotal]);

        // ── Right card — payment ──────────────────────────────────────────────
        Panel rightCard = AppTheme.CreateCard(new Rectangle(720, 86, 416, 590));

        Label lPayTitle = new()
        {
            Text = "Payment Details", Font = AppTheme.HeaderFont(16),
            ForeColor = AppTheme.Ink, Location = new Point(24, 20), AutoSize = true
        };

        _lblTotal = new Label
        {
            Text = "Total:  PHP 0.00", Font = AppTheme.HeaderFont(20),
            ForeColor = AppTheme.Caramel, Location = new Point(24, 58),
            Size = new Size(368, 36), TextAlign = ContentAlignment.MiddleLeft
        };

        Label lPayMethod = MkLabel("Payment Method", new Point(24, 108));
        _cmbPayment = MkCombo(new Point(24, 130), 368);
        _cmbPayment.Items.AddRange(["Cash", "Credit Card", "Debit Card", "GCash", "Maya"]);
        _cmbPayment.SelectedIndex = 0;

        Label lTendered = MkLabel("Amount Tendered (PHP)", new Point(24, 178));
        _txtTendered = AppTheme.CreateTextBox(new Point(24, 200), 368);
        _txtTendered.TextChanged += TxtTendered_Changed;

        _lblChange = new Label
        {
            Text = "Change:  PHP 0.00", Font = AppTheme.HeaderFont(13),
            ForeColor = AppTheme.Matcha, Location = new Point(24, 244), AutoSize = true
        };

        Label lNotes = MkLabel("Notes (optional)", new Point(24, 290));
        _txtNotes = AppTheme.CreateTextBox(new Point(24, 312), 368);

        Button btnSave = AppTheme.CreatePrimaryButton("Place Order", new Point(24, 380), new Size(200, 46));
        btnSave.Click += BtnSave_Click;

        Button btnClear = AppTheme.CreateSecondaryButton("Clear", new Point(238, 380), new Size(120, 46));
        btnClear.Click += (_, _) => ClearForm();

        Button btnClose = AppTheme.CreateSecondaryButton("Close", new Point(238, 438), new Size(120, 38));
        btnClose.Click += (_, _) => Close();

        rightCard.Controls.AddRange([lPayTitle, _lblTotal, lPayMethod, _cmbPayment,
            lTendered, _txtTendered, _lblChange, lNotes, _txtNotes, btnSave, btnClear, btnClose]);

        // ── Status bar ────────────────────────────────────────────────────────
        _statusLabel = new Label
        {
            Text = "Ready.", Font = AppTheme.BodyFont(9), ForeColor = AppTheme.Matcha,
            Location = new Point(30, 688), AutoSize = true
        };

        Controls.AddRange([title, sub, leftCard, rightCard, _statusLabel]);

        LoadCustomers();
        LoadProducts();
        HideProductIdColumn();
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

    private void HideProductIdColumn()
    {
        if (_gridItems.Columns.Contains("product_id"))
            _gridItems.Columns["product_id"]!.Visible = false;
    }

    private decimal OrderTotal => _itemsTable.AsEnumerable()
        .Sum(r => r.Field<decimal>("Line Total"));

    private void RefreshTotals()
    {
        string fmt = $"PHP {OrderTotal:N2}";
        _lblSubtotal.Text = $"Order Total:  {fmt}";
        _lblTotal.Text    = $"Total:  {fmt}";
        TxtTendered_Changed(null, EventArgs.Empty);
    }

    // ── Data loaders ──────────────────────────────────────────────────────────

    private void LoadCustomers()
    {
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlCommand cmd = new("SELECT customer_id, full_name FROM customers ORDER BY full_name", conn);
            using MySqlDataReader r = cmd.ExecuteReader();
            _cmbCustomer.Items.Clear();
            while (r.Read())
                _cmbCustomer.Items.Add(new IdName(r.GetInt32(0), r.GetString(1)));
            if (_cmbCustomer.Items.Count > 0) _cmbCustomer.SelectedIndex = 0;
        }
        catch (Exception ex) { SetStatus($"Error loading customers: {ex.Message}", true); }
    }

    private void LoadProducts()
    {
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlCommand cmd = new(
                "SELECT p.product_id, p.product_name, p.price FROM products p " +
                "JOIN inventory i ON i.product_id=p.product_id " +
                "WHERE p.is_active=1 AND i.stock_qty>0 ORDER BY p.product_name", conn);
            using MySqlDataReader r = cmd.ExecuteReader();
            _cmbProduct.Items.Clear();
            while (r.Read())
                _cmbProduct.Items.Add(new ProductItem(r.GetInt32(0), r.GetString(1), r.GetDecimal(2)));
            if (_cmbProduct.Items.Count > 0) _cmbProduct.SelectedIndex = 0;
        }
        catch (Exception ex) { SetStatus($"Error loading products: {ex.Message}", true); }
    }

    // ── Event handlers ────────────────────────────────────────────────────────

    private void CmbProduct_Changed(object? sender, EventArgs e)
    {
        if (_cmbProduct.SelectedItem is ProductItem p)
        {
            _unitPrice = p.Price;
            _lblUnitPrice.Text = $"Unit Price: PHP {p.Price:N2}";
        }
    }

    private void TxtTendered_Changed(object? sender, EventArgs e)
    {
        if (decimal.TryParse(_txtTendered.Text, out decimal tendered))
        {
            decimal change = tendered - OrderTotal;
            _lblChange.Text = $"Change:  PHP {change:N2}";
            _lblChange.ForeColor = change >= 0 ? AppTheme.Matcha : AppTheme.Berry;
        }
        else
        {
            _lblChange.Text = "Change:  PHP 0.00";
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (_cmbProduct.SelectedItem is not ProductItem p) return;

        int qty = (int)_nudQty.Value;
        decimal lineTotal = p.Price * qty;

        // Check if item already in list — update qty instead
        foreach (DataRow row in _itemsTable.Rows)
        {
            if ((int)row["product_id"] == p.Id)
            {
                row["Qty"]        = (int)row["Qty"] + qty;
                row["Line Total"] = (decimal)row["Line Total"] + lineTotal;
                RefreshTotals();
                return;
            }
        }

        _itemsTable.Rows.Add(p.Id, p.Name, qty, p.Price, lineTotal);
        RefreshTotals();
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        if (_gridItems.SelectedRows.Count == 0) return;
        int idx = _gridItems.SelectedRows[0].Index;
        _itemsTable.Rows.RemoveAt(idx);
        RefreshTotals();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_cmbCustomer.SelectedItem is not IdName customer)
        {
            MessageBox.Show("Please select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_itemsTable.Rows.Count == 0)
        {
            MessageBox.Show("Add at least one item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!decimal.TryParse(_txtTendered.Text, out decimal tendered) || tendered < OrderTotal)
        {
            MessageBox.Show("Amount tendered must be ≥ order total.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string payment = _cmbPayment.SelectedItem?.ToString() ?? "Cash";
        decimal change = tendered - OrderTotal;

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlTransaction tx = conn.BeginTransaction();

            // Insert order
            using MySqlCommand cmdOrder = new(
                "INSERT INTO orders (customer_id, order_status, order_total, payment_method, amount_tendered, change_amount, notes) " +
                "VALUES (@cid, 'Completed', @total, @pay, @tendered, @change, @notes)", conn, tx);
            cmdOrder.Parameters.AddWithValue("@cid",      customer.Id);
            cmdOrder.Parameters.AddWithValue("@total",    OrderTotal);
            cmdOrder.Parameters.AddWithValue("@pay",      payment);
            cmdOrder.Parameters.AddWithValue("@tendered", tendered);
            cmdOrder.Parameters.AddWithValue("@change",   change);
            cmdOrder.Parameters.AddWithValue("@notes",    _txtNotes.Text.Trim());
            cmdOrder.ExecuteNonQuery();

            long orderId = cmdOrder.LastInsertedId;

            // Insert order items
            foreach (DataRow row in _itemsTable.Rows)
            {
                using MySqlCommand cmdItem = new(
                    "INSERT INTO order_items (order_id, product_id, qty, unit_price, line_total) " +
                    "VALUES (@oid, @pid, @qty, @up, @lt)", conn, tx);
                cmdItem.Parameters.AddWithValue("@oid", orderId);
                cmdItem.Parameters.AddWithValue("@pid", (int)row["product_id"]);
                cmdItem.Parameters.AddWithValue("@qty", (int)row["Qty"]);
                cmdItem.Parameters.AddWithValue("@up",  (decimal)row["Unit Price"]);
                cmdItem.Parameters.AddWithValue("@lt",  (decimal)row["Line Total"]);
                cmdItem.ExecuteNonQuery();
            }

            tx.Commit();
            SetStatus($"Order #{orderId} placed successfully for {customer.Name}.");
            MessageBox.Show($"Order #{orderId} placed!\nTotal: PHP {OrderTotal:N2}  |  Change: PHP {change:N2}",
                "Order Placed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }
        catch (Exception ex)
        {
            SetStatus($"Error placing order: {ex.Message}", true);
            MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _itemsTable.Rows.Clear();
        _txtTendered.Text = "";
        _txtNotes.Text    = "";
        _nudQty.Value     = 1;
        if (_cmbCustomer.Items.Count > 0) _cmbCustomer.SelectedIndex = 0;
        if (_cmbProduct.Items.Count  > 0) _cmbProduct.SelectedIndex  = 0;
        RefreshTotals();
    }

    // ── Helper records ────────────────────────────────────────────────────────
    private sealed record IdName(int Id, string Name) { public override string ToString() => Name; }
    private sealed record ProductItem(int Id, string Name, decimal Price) { public override string ToString() => Name; }
}
