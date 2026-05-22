using System.Data;
using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

/// <summary>
/// Transaction 3 — Daily Sales
/// Records and summarizes completed sales for daily business monitoring.
/// </summary>
public sealed class DailySalesForm : Form
{
    private readonly DateTimePicker _dtpDate;
    private readonly NumericUpDown  _nudOrders;
    private readonly TextBox        _txtGross;
    private readonly TextBox        _txtDiscounts;
    private readonly Label          _lblNet;
    private readonly TextBox        _txtCash;
    private readonly TextBox        _txtCard;
    private readonly TextBox        _txtGcash;
    private readonly TextBox        _txtNotes;
    private readonly DataGridView   _grid;
    private readonly Label          _statusLabel;

    public DailySalesForm()
    {
        AppTheme.StyleForm(this, "Cafe Shop | Daily Sales Transaction");
        ClientSize  = new Size(1160, 720);
        MaximizeBox = false;

        Label title = new()
        {
            Text = "Daily Sales Transaction", Font = AppTheme.HeaderFont(22),
            ForeColor = AppTheme.Ink, Location = new Point(30, 18), AutoSize = true
        };
        Label sub = new()
        {
            Text = "Record and summarize all completed sales for the day.",
            Font = AppTheme.BodyFont(10), ForeColor = AppTheme.SoftText,
            Location = new Point(32, 54), AutoSize = true
        };

        // ── Left card — entry form ────────────────────────────────────────────
        Panel formCard = AppTheme.CreateCard(new Rectangle(24, 86, 500, 590));

        Label lTitle2 = new()
        {
            Text = "Record Daily Sales", Font = AppTheme.HeaderFont(16),
            ForeColor = AppTheme.Ink, Location = new Point(24, 20), AutoSize = true
        };

        int y = 60;
        const int gap = 12;

        Label lDate = MkLabel("Sales Date", new Point(24, y)); y += 22;
        _dtpDate = new DateTimePicker
        {
            Location = new Point(24, y), Width = 220,
            Format = DateTimePickerFormat.Short, Value = DateTime.Today
        };
        y += 34 + gap;

        Label lOrders = MkLabel("Total Orders Completed", new Point(24, y)); y += 22;
        _nudOrders = new NumericUpDown
        {
            Location = new Point(24, y), Width = 160, Minimum = 0, Maximum = 9999,
            Value = 0, BackColor = Color.FromArgb(31, 26, 36),
            ForeColor = AppTheme.Ink, Font = AppTheme.BodyFont(11)
        };
        y += 34 + gap;

        Label lGross = MkLabel("Gross Sales (PHP)", new Point(24, y)); y += 22;
        _txtGross = AppTheme.CreateTextBox(new Point(24, y), 220);
        _txtGross.TextChanged += RecalcNet;
        y += 28 + gap;

        Label lDisc = MkLabel("Discounts / Voids (PHP)", new Point(24, y)); y += 22;
        _txtDiscounts = AppTheme.CreateTextBox(new Point(24, y), 220);
        _txtDiscounts.TextChanged += RecalcNet;
        y += 28 + gap;

        _lblNet = new Label
        {
            Text = "Net Sales:  PHP 0.00", Font = AppTheme.HeaderFont(14),
            ForeColor = AppTheme.Caramel, Location = new Point(24, y), AutoSize = true
        };
        y += 34 + gap;

        // Payment breakdown
        Label lBreak = new()
        {
            Text = "Payment Breakdown", Font = AppTheme.HeaderFont(11),
            ForeColor = AppTheme.Matcha, Location = new Point(24, y), AutoSize = true
        };
        y += 26;

        Label lCash = MkLabel("Cash (PHP)", new Point(24, y));
        Label lCard = MkLabel("Card (PHP)", new Point(240, y));
        y += 22;
        _txtCash  = AppTheme.CreateTextBox(new Point(24,  y), 200);
        _txtGcash = AppTheme.CreateTextBox(new Point(240, y), 200);
        y += 28 + gap;

        Label lGcash = MkLabel("GCash / Maya (PHP)", new Point(24, y)); y += 22;
        _txtCard = AppTheme.CreateTextBox(new Point(24, y), 200); y += 28 + gap;

        Label lNotes = MkLabel("Notes (optional)", new Point(24, y)); y += 22;
        _txtNotes = AppTheme.CreateTextBox(new Point(24, y), 452); y += 28 + gap + 8;

        Button btnSave = AppTheme.CreatePrimaryButton("Save Daily Sales", new Point(24, y), new Size(200, 44));
        btnSave.Click += BtnSave_Click;

        Button btnAutoFill = AppTheme.CreateSecondaryButton("Auto-fill from Orders", new Point(238, y), new Size(190, 44));
        btnAutoFill.Click += BtnAutoFill_Click;

        formCard.Controls.AddRange([lTitle2, lDate, _dtpDate, lOrders, _nudOrders,
            lGross, _txtGross, lDisc, _txtDiscounts, _lblNet,
            lBreak, lCash, lCard, _txtCash, _txtGcash, lGcash, _txtCard,
            lNotes, _txtNotes, btnSave, btnAutoFill]);

        // ── Right card — history grid ─────────────────────────────────────────
        Panel gridCard = AppTheme.CreateCard(new Rectangle(540, 86, 596, 590));

        Label lHistory = new()
        {
            Text = "Daily Sales History", Font = AppTheme.HeaderFont(16),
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
        LoadHistory();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Label MkLabel(string text, Point loc) => new()
    {
        Text = text, Location = loc, AutoSize = true,
        ForeColor = AppTheme.SoftText, Font = AppTheme.BodyFont(10)
    };

    private void SetStatus(string msg, bool err = false)
    {
        _statusLabel.Text = msg;
        _statusLabel.ForeColor = err ? AppTheme.Berry : AppTheme.Matcha;
    }

    private void RecalcNet(object? sender, EventArgs e)
    {
        decimal.TryParse(_txtGross.Text,     out decimal gross);
        decimal.TryParse(_txtDiscounts.Text, out decimal disc);
        _lblNet.Text = $"Net Sales:  PHP {gross - disc:N2}";
    }

    // ── Auto-fill from today's orders ─────────────────────────────────────────

    private void BtnAutoFill_Click(object? sender, EventArgs e)
    {
        string date = _dtpDate.Value.ToString("yyyy-MM-dd");
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlCommand cmd = new(
                "SELECT COUNT(*) as cnt, COALESCE(SUM(order_total),0) as total, " +
                "COALESCE(SUM(CASE WHEN payment_method='Cash' THEN order_total ELSE 0 END),0) as cash, " +
                "COALESCE(SUM(CASE WHEN payment_method IN ('Credit Card','Debit Card') THEN order_total ELSE 0 END),0) as card, " +
                "COALESCE(SUM(CASE WHEN payment_method IN ('GCash','Maya') THEN order_total ELSE 0 END),0) as gcash " +
                "FROM orders WHERE DATE(ordered_at)=@d AND order_status='Completed'", conn);
            cmd.Parameters.AddWithValue("@d", date);
            using MySqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                _nudOrders.Value  = r.GetInt32("cnt");
                _txtGross.Text    = r.GetDecimal("total").ToString("F2");
                _txtDiscounts.Text = "0.00";
                _txtCash.Text     = r.GetDecimal("cash").ToString("F2");
                _txtCard.Text     = r.GetDecimal("card").ToString("F2");
                _txtGcash.Text    = r.GetDecimal("gcash").ToString("F2");
            }
            SetStatus($"Auto-filled from orders on {date}.");
        }
        catch (Exception ex) { SetStatus($"Error: {ex.Message}", true); }
    }

    // ── Load history ──────────────────────────────────────────────────────────

    private void LoadHistory()
    {
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            const string sql =
                "SELECT sale_id, sale_date, total_orders, gross_sales, discounts, net_sales, " +
                "cash_sales, card_sales, gcash_sales, notes " +
                "FROM daily_sales ORDER BY sale_date DESC LIMIT 60";
            using MySqlCommand cmd = new(sql, conn);
            using MySqlDataAdapter da = new(cmd);
            DataTable dt = new();
            da.Fill(dt);

            if (dt.Columns.Contains("sale_id"))      dt.Columns["sale_id"]!.ColumnName      = "ID";
            if (dt.Columns.Contains("sale_date"))     dt.Columns["sale_date"]!.ColumnName     = "Date";
            if (dt.Columns.Contains("total_orders"))  dt.Columns["total_orders"]!.ColumnName  = "Orders";
            if (dt.Columns.Contains("gross_sales"))   dt.Columns["gross_sales"]!.ColumnName   = "Gross";
            if (dt.Columns.Contains("discounts"))     dt.Columns["discounts"]!.ColumnName     = "Discounts";
            if (dt.Columns.Contains("net_sales"))     dt.Columns["net_sales"]!.ColumnName     = "Net Sales";
            if (dt.Columns.Contains("cash_sales"))    dt.Columns["cash_sales"]!.ColumnName    = "Cash";
            if (dt.Columns.Contains("card_sales"))    dt.Columns["card_sales"]!.ColumnName    = "Card";
            if (dt.Columns.Contains("gcash_sales"))   dt.Columns["gcash_sales"]!.ColumnName   = "GCash";

            _grid.DataSource = dt;
            SetStatus($"{dt.Rows.Count} daily sales record(s) loaded.");
        }
        catch (Exception ex) { SetStatus($"Error loading history: {ex.Message}", true); }
    }

    // ── Save ──────────────────────────────────────────────────────────────────

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(_txtGross.Text, out decimal gross) || gross < 0)
        {
            MessageBox.Show("Enter a valid gross sales amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        decimal.TryParse(_txtDiscounts.Text, out decimal disc);
        decimal.TryParse(_txtCash.Text,      out decimal cash);
        decimal.TryParse(_txtCard.Text,      out decimal card);
        decimal.TryParse(_txtGcash.Text,     out decimal gcash);
        decimal net = gross - disc;

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            const string sql =
                "INSERT INTO daily_sales (sale_date, total_orders, gross_sales, discounts, net_sales, cash_sales, card_sales, gcash_sales, notes) " +
                "VALUES (@dt, @ord, @gross, @disc, @net, @cash, @card, @gcash, @notes) " +
                "ON DUPLICATE KEY UPDATE total_orders=@ord, gross_sales=@gross, discounts=@disc, " +
                "net_sales=@net, cash_sales=@cash, card_sales=@card, gcash_sales=@gcash, notes=@notes";
            using MySqlCommand cmd = new(sql, conn);
            cmd.Parameters.AddWithValue("@dt",    _dtpDate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@ord",   (int)_nudOrders.Value);
            cmd.Parameters.AddWithValue("@gross", gross);
            cmd.Parameters.AddWithValue("@disc",  disc);
            cmd.Parameters.AddWithValue("@net",   net);
            cmd.Parameters.AddWithValue("@cash",  cash);
            cmd.Parameters.AddWithValue("@card",  card);
            cmd.Parameters.AddWithValue("@gcash", gcash);
            cmd.Parameters.AddWithValue("@notes", _txtNotes.Text.Trim());
            cmd.ExecuteNonQuery();

            SetStatus($"Daily sales for {_dtpDate.Value:MMM dd, yyyy} saved. Net: PHP {net:N2}");
            MessageBox.Show($"Daily sales saved!\nNet Sales: PHP {net:N2}", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadHistory();
        }
        catch (Exception ex)
        {
            SetStatus($"Error saving: {ex.Message}", true);
            MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
