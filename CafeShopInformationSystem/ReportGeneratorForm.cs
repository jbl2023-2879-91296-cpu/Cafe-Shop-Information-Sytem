using System.Data;
using ClosedXML.Excel;
using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

public sealed class ReportGeneratorForm : Form
{
    private readonly ComboBox        _cmbReportType;
    private readonly DateTimePicker  _dtpFrom;
    private readonly DateTimePicker  _dtpTo;
    private readonly DataGridView    _grid;
    private readonly Label           _summaryLabel;
    private readonly Label           _statusLabel;

    private DataTable _currentTable = new();

    public ReportGeneratorForm()
    {
        AppTheme.StyleForm(this, "Cafe Shop Information System | Report Generator");
        ClientSize = new Size(1120, 720);

        // ── Header ────────────────────────────────────────────────────────────
        Label titleLabel = new()
        {
            Text = "Report Generator", Font = AppTheme.HeaderFont(26),
            ForeColor = AppTheme.Ink, Location = new Point(36, 22), AutoSize = true
        };
        Label subtitleLabel = new()
        {
            Text = "Generate and export reports for orders, inventory restocking, and daily sales.",
            Font = AppTheme.BodyFont(11), ForeColor = AppTheme.SoftText,
            Location = new Point(38, 64), AutoSize = true, MaximumSize = new Size(900, 0)
        };

        // ── Filter card ───────────────────────────────────────────────────────
        Panel filterCard = AppTheme.CreateCard(new Rectangle(36, 104, 1044, 120));

        Label lType = new() { Text = "Report Type", Location = new Point(24, 18), AutoSize = true };
        _cmbReportType = new ComboBox
        {
            Location = new Point(24, 40), Width = 240,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = Color.FromArgb(31, 26, 36), ForeColor = AppTheme.Ink,
            FlatStyle = FlatStyle.Flat, Font = AppTheme.BodyFont(11)
        };
        _cmbReportType.Items.AddRange([
            "Customer Order Report",
            "Inventory Restocking Report",
            "Daily Sales Report"
        ]);
        _cmbReportType.SelectedIndex = 0;

        Label lFrom = new() { Text = "From", Location = new Point(290, 18), AutoSize = true };
        _dtpFrom = new DateTimePicker
        {
            Location = new Point(290, 40), Width = 160,
            Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30)
        };

        Label lTo = new() { Text = "To", Location = new Point(470, 18), AutoSize = true };
        _dtpTo = new DateTimePicker
        {
            Location = new Point(470, 40), Width = 160,
            Format = DateTimePickerFormat.Short, Value = DateTime.Today
        };

        Button btnGenerate = AppTheme.CreatePrimaryButton("Generate", new Point(660, 34), new Size(140, 42));
        btnGenerate.Click += (_, _) => GenerateReport();

        Button btnExcel = AppTheme.CreateSecondaryButton("Export to Excel", new Point(814, 34), new Size(160, 42));
        btnExcel.Click += BtnExcel_Click;

        filterCard.Controls.AddRange([lType, _cmbReportType, lFrom, _dtpFrom, lTo, _dtpTo, btnGenerate, btnExcel]);

        // ── Grid ──────────────────────────────────────────────────────────────
        Panel gridPanel = new()
        {
            Location = new Point(36, 244), Size = new Size(1044, 380),
            BackColor = Color.FromArgb(31, 26, 36)
        };

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true, AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.FromArgb(31, 26, 36), BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, ColumnHeadersHeight = 36,
            RowTemplate = { Height = 28 }
        };
        _grid.DefaultCellStyle.BackColor = Color.FromArgb(31, 26, 36);
        _grid.DefaultCellStyle.ForeColor = AppTheme.Ink;
        _grid.DefaultCellStyle.SelectionBackColor = AppTheme.Berry;
        _grid.DefaultCellStyle.SelectionForeColor = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Espresso;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Ink;
        _grid.ColumnHeadersDefaultCellStyle.Font = AppTheme.HeaderFont(10);
        _grid.EnableHeadersVisualStyles = false;
        gridPanel.Controls.Add(_grid);

        _summaryLabel = new Label
        {
            Text = "Select a report type and click Generate.",
            Font = AppTheme.BodyFont(10), ForeColor = AppTheme.Matcha,
            Location = new Point(36, 636), AutoSize = true
        };

        _statusLabel = new Label
        {
            Text = "Ready.", Font = AppTheme.BodyFont(9), ForeColor = AppTheme.SoftText,
            Location = new Point(36, 660), AutoSize = true
        };

        Controls.AddRange([titleLabel, subtitleLabel, filterCard, gridPanel, _summaryLabel, _statusLabel]);
        GenerateReport();
    }

    // ── Generate ──────────────────────────────────────────────────────────────

    private void GenerateReport()
    {
        string type = _cmbReportType.SelectedItem?.ToString() ?? "";
        string from = _dtpFrom.Value.ToString("yyyy-MM-dd");
        string to   = _dtpTo.Value.ToString("yyyy-MM-dd");

        try
        {
            _currentTable = type switch
            {
                "Inventory Restocking Report" => LoadRestockReport(from, to),
                "Daily Sales Report"          => LoadDailySalesReport(from, to),
                _                             => LoadOrderReport(from, to)
            };

            _grid.DataSource = _currentTable;
            _summaryLabel.Text = $"{type}  |  {_dtpFrom.Value:MMM dd, yyyy} – {_dtpTo.Value:MMM dd, yyyy}  |  {_currentTable.Rows.Count} record(s)";
            _statusLabel.Text = "Report generated. Click 'Export to Excel' to save.";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = $"Error: {ex.Message}";
            MessageBox.Show(ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Data loaders ──────────────────────────────────────────────────────────

    private static DataTable LoadOrderReport(string from, string to)
    {
        using MySqlConnection conn = DatabaseConnection.GetConnection();
        const string sql =
            "SELECT o.order_id AS 'Order ID', c.full_name AS 'Customer', " +
            "o.order_status AS 'Status', o.payment_method AS 'Payment', " +
            "o.order_total AS 'Total (PHP)', o.amount_tendered AS 'Tendered', " +
            "o.change_amount AS 'Change', o.ordered_at AS 'Date & Time', o.notes AS 'Notes' " +
            "FROM orders o JOIN customers c ON c.customer_id=o.customer_id " +
            "WHERE DATE(o.ordered_at) BETWEEN @f AND @t ORDER BY o.ordered_at DESC";
        using MySqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@f", from);
        cmd.Parameters.AddWithValue("@t", to);
        using MySqlDataAdapter da = new(cmd);
        DataTable dt = new();
        da.Fill(dt);
        return dt;
    }

    private static DataTable LoadRestockReport(string from, string to)
    {
        using MySqlConnection conn = DatabaseConnection.GetConnection();
        const string sql =
            "SELECT rt.restock_id AS 'Restock ID', p.product_name AS 'Product', " +
            "rt.supplier_name AS 'Supplier', rt.qty_added AS 'Qty Added', " +
            "rt.unit_cost AS 'Unit Cost (PHP)', rt.total_cost AS 'Total Cost (PHP)', " +
            "rt.restock_date AS 'Date', rt.notes AS 'Notes' " +
            "FROM restock_transactions rt JOIN products p ON p.product_id=rt.product_id " +
            "WHERE rt.restock_date BETWEEN @f AND @t ORDER BY rt.restock_date DESC";
        using MySqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@f", from);
        cmd.Parameters.AddWithValue("@t", to);
        using MySqlDataAdapter da = new(cmd);
        DataTable dt = new();
        da.Fill(dt);
        return dt;
    }

    private static DataTable LoadDailySalesReport(string from, string to)
    {
        using MySqlConnection conn = DatabaseConnection.GetConnection();
        const string sql =
            "SELECT sale_date AS 'Date', total_orders AS 'Orders', " +
            "gross_sales AS 'Gross Sales (PHP)', discounts AS 'Discounts (PHP)', " +
            "net_sales AS 'Net Sales (PHP)', cash_sales AS 'Cash', " +
            "card_sales AS 'Card', gcash_sales AS 'GCash/Maya', notes AS 'Notes' " +
            "FROM daily_sales WHERE sale_date BETWEEN @f AND @t ORDER BY sale_date DESC";
        using MySqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@f", from);
        cmd.Parameters.AddWithValue("@t", to);
        using MySqlDataAdapter da = new(cmd);
        DataTable dt = new();
        da.Fill(dt);
        return dt;
    }

    // ── Excel Export ──────────────────────────────────────────────────────────

    private void BtnExcel_Click(object? sender, EventArgs e)
    {
        if (_currentTable.Rows.Count == 0)
        {
            MessageBox.Show("Generate a report first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog dlg = new()
        {
            Title = "Export Report to Excel",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"BrewBlush_{_cmbReportType.SelectedItem?.ToString()?.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            string reportType = _cmbReportType.SelectedItem?.ToString() ?? "Report";
            ExportToExcel(dlg.FileName, reportType);
            _statusLabel.Text = $"Exported: {Path.GetFileName(dlg.FileName)}";
            if (MessageBox.Show("Export successful! Open the file now?", "Done",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Export failed:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportToExcel(string filePath, string reportType)
    {
        using XLWorkbook wb = new();

        // ── Sheet 1: Data ─────────────────────────────────────────────────────
        IXLWorksheet ws1 = wb.Worksheets.Add("Report Data");

        // Header block
        ws1.Cell("A1").Value = "BrewBlush Cafe Shop Information System";
        ws1.Cell("A1").Style.Font.Bold = true;
        ws1.Cell("A1").Style.Font.FontSize = 16;
        ws1.Cell("A1").Style.Font.FontColor = XLColor.FromArgb(214, 75, 150);

        ws1.Cell("A2").Value = reportType;
        ws1.Cell("A2").Style.Font.Bold = true;
        ws1.Cell("A2").Style.Font.FontSize = 12;

        ws1.Cell("A3").Value = $"Period: {_dtpFrom.Value:MMM dd, yyyy} – {_dtpTo.Value:MMM dd, yyyy}";
        ws1.Cell("A3").Style.Font.FontSize = 10;
        ws1.Cell("A3").Style.Font.Italic = true;

        ws1.Cell("A4").Value = $"Generated: {DateTime.Now:MMMM dd, yyyy  hh:mm tt}";
        ws1.Cell("A4").Style.Font.FontSize = 10;
        ws1.Cell("A4").Style.Font.Italic = true;

        // Merge header cells across all columns
        int colCount = _currentTable.Columns.Count;
        if (colCount > 1)
        {
            ws1.Range(1, 1, 1, colCount).Merge();
            ws1.Range(2, 1, 2, colCount).Merge();
            ws1.Range(3, 1, 3, colCount).Merge();
            ws1.Range(4, 1, 4, colCount).Merge();
        }

        // Cafe logo placeholder (text-based since no image file)
        ws1.Cell("A5").Value = "☕  BrewBlush — Pink Theme Edition";
        ws1.Cell("A5").Style.Font.FontColor = XLColor.FromArgb(255, 92, 163);
        ws1.Cell("A5").Style.Font.Bold = true;
        if (colCount > 1) ws1.Range(5, 1, 5, colCount).Merge();

        // Column headers (row 7)
        int headerRow = 7;
        for (int c = 0; c < _currentTable.Columns.Count; c++)
        {
            IXLCell cell = ws1.Cell(headerRow, c + 1);
            cell.Value = _currentTable.Columns[c].ColumnName;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(41, 34, 47);
            cell.Style.Font.FontColor       = XLColor.FromArgb(255, 228, 240);
            cell.Style.Font.Bold            = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.BottomBorder  = XLBorderStyleValues.Thin;
            cell.Style.Border.BottomBorderColor = XLColor.FromArgb(214, 75, 150);
        }

        // Data rows
        for (int r = 0; r < _currentTable.Rows.Count; r++)
        {
            for (int c = 0; c < _currentTable.Columns.Count; c++)
            {
                object val = _currentTable.Rows[r][c];
                IXLCell cell = ws1.Cell(headerRow + 1 + r, c + 1);

                if (val is decimal d)       cell.Value = (double)d;
                else if (val is int i)      cell.Value = i;
                else if (val is DateTime dt) cell.Value = dt;
                else                        cell.Value = val?.ToString() ?? "";

                // Alternate row shading
                if (r % 2 == 0)
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(31, 26, 36);
                else
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(41, 34, 47);

                cell.Style.Font.FontColor = XLColor.FromArgb(255, 228, 240);
            }
        }

        // Totals row for numeric columns
        int dataEndRow = headerRow + _currentTable.Rows.Count;
        int totalsRow  = dataEndRow + 2;
        ws1.Cell(totalsRow, 1).Value = "TOTAL";
        ws1.Cell(totalsRow, 1).Style.Font.Bold = true;
        ws1.Cell(totalsRow, 1).Style.Font.FontColor = XLColor.FromArgb(255, 92, 163);

        for (int c = 0; c < _currentTable.Columns.Count; c++)
        {
            if (_currentTable.Columns[c].DataType == typeof(decimal) ||
                _currentTable.Columns[c].DataType == typeof(int))
            {
                string colLetter = ColumnLetter(c + 1);
                ws1.Cell(totalsRow, c + 1).FormulaA1 =
                    $"=SUM({colLetter}{headerRow + 1}:{colLetter}{dataEndRow})";
                ws1.Cell(totalsRow, c + 1).Style.Font.Bold = true;
                ws1.Cell(totalsRow, c + 1).Style.Font.FontColor = XLColor.FromArgb(255, 92, 163);
            }
        }

        // Signature placeholder
        int sigRow = totalsRow + 3;
        ws1.Cell(sigRow, 1).Value = "Prepared by:";
        ws1.Cell(sigRow + 2, 1).Value = "_______________________________";
        ws1.Cell(sigRow + 3, 1).Value = "Authorized Signature / Date";
        ws1.Cell(sigRow + 3, 1).Style.Font.Italic = true;
        ws1.Cell(sigRow + 3, 1).Style.Font.FontColor = XLColor.Gray;

        ws1.Columns().AdjustToContents();

        // ── Sheet 2: Chart Data + Chart ───────────────────────────────────────
        IXLWorksheet ws2 = wb.Worksheets.Add("Chart");

        ws2.Cell("A1").Value = "BrewBlush — " + reportType + " Chart";
        ws2.Cell("A1").Style.Font.Bold = true;
        ws2.Cell("A1").Style.Font.FontSize = 14;
        ws2.Cell("A1").Style.Font.FontColor = XLColor.FromArgb(214, 75, 150);

        // Build chart-friendly summary data based on report type
        BuildChartData(ws2, reportType);

        wb.SaveAs(filePath);
    }

    private void BuildChartData(IXLWorksheet ws2, string reportType)
    {
        // Write chart source data starting at row 3
        ws2.Cell("A3").Value = "Category";
        ws2.Cell("B3").Value = "Value (PHP)";
        ws2.Cell("A3").Style.Font.Bold = true;
        ws2.Cell("B3").Style.Font.Bold = true;

        int row = 4;

        if (reportType == "Daily Sales Report")
        {
            ws2.Cell("A3").Value = "Date";
            ws2.Cell("B3").Value = "Net Sales (PHP)";
            ws2.Cell("C3").Value = "Gross Sales (PHP)";
            ws2.Cell("C3").Style.Font.Bold = true;

            foreach (DataRow dr in _currentTable.Rows)
            {
                ws2.Cell(row, 1).Value = dr["Date"]?.ToString() ?? "";
                ws2.Cell(row, 2).Value = dr.Table.Columns.Contains("Net Sales (PHP)")
                    ? (double)Convert.ToDecimal(dr["Net Sales (PHP)"]) : 0;
                ws2.Cell(row, 3).Value = dr.Table.Columns.Contains("Gross Sales (PHP)")
                    ? (double)Convert.ToDecimal(dr["Gross Sales (PHP)"]) : 0;
                row++;
            }
        }
        else if (reportType == "Inventory Restocking Report")
        {
            ws2.Cell("A3").Value = "Product";
            ws2.Cell("B3").Value = "Total Cost (PHP)";
            ws2.Cell("C3").Value = "Qty Added";
            ws2.Cell("C3").Style.Font.Bold = true;

            foreach (DataRow dr in _currentTable.Rows)
            {
                ws2.Cell(row, 1).Value = dr["Product"]?.ToString() ?? "";
                ws2.Cell(row, 2).Value = dr.Table.Columns.Contains("Total Cost (PHP)")
                    ? (double)Convert.ToDecimal(dr["Total Cost (PHP)"]) : 0;
                ws2.Cell(row, 3).Value = dr.Table.Columns.Contains("Qty Added")
                    ? Convert.ToInt32(dr["Qty Added"]) : 0;
                row++;
            }
        }
        else // Customer Order Report — summarize by payment method
        {
            var grouped = _currentTable.AsEnumerable()
                .GroupBy(r => r["Payment"]?.ToString() ?? "Unknown")
                .Select(g => new { Method = g.Key, Total = g.Sum(r => Convert.ToDecimal(r["Total (PHP)"])) });

            ws2.Cell("A3").Value = "Payment Method";
            ws2.Cell("B3").Value = "Total Sales (PHP)";

            foreach (var g in grouped)
            {
                ws2.Cell(row, 1).Value = g.Method;
                ws2.Cell(row, 2).Value = (double)g.Total;
                row++;
            }
        }

        int dataEndRow = row - 1;
        if (dataEndRow < 4) return;

        // ── Style the chart data table ────────────────────────────────────────
        var headerRange = ws2.Range(3, 1, 3, 3);
        headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(41, 34, 47);
        headerRange.Style.Font.FontColor       = XLColor.FromArgb(255, 228, 240);
        headerRange.Style.Font.Bold            = true;

        for (int r = 4; r <= dataEndRow; r++)
        {
            var rowRange = ws2.Range(r, 1, r, 3);
            rowRange.Style.Fill.BackgroundColor = r % 2 == 0
                ? XLColor.FromArgb(31, 26, 36)
                : XLColor.FromArgb(41, 34, 47);
            rowRange.Style.Font.FontColor = XLColor.FromArgb(255, 228, 240);
        }

        // ── Chart instruction note ────────────────────────────────────────────
        int noteRow = dataEndRow + 2;
        ws2.Cell(noteRow, 1).Value =
            "📊  To create a chart: select the data above (A3 to C" + dataEndRow +
            "), then Insert → Chart → Clustered Bar or Line Chart.";
        ws2.Cell(noteRow, 1).Style.Font.Italic = true;
        ws2.Cell(noteRow, 1).Style.Font.FontColor = XLColor.FromArgb(255, 150, 206);
        ws2.Range(noteRow, 1, noteRow, 5).Merge();

        // ── Totals row ────────────────────────────────────────────────────────
        int totRow = dataEndRow + 1;
        ws2.Cell(totRow, 1).Value = "TOTAL";
        ws2.Cell(totRow, 1).Style.Font.Bold = true;
        ws2.Cell(totRow, 1).Style.Font.FontColor = XLColor.FromArgb(255, 92, 163);
        ws2.Cell(totRow, 2).FormulaA1 = $"=SUM(B4:B{dataEndRow})";
        ws2.Cell(totRow, 2).Style.Font.Bold = true;
        ws2.Cell(totRow, 2).Style.Font.FontColor = XLColor.FromArgb(255, 92, 163);

        ws2.Columns().AdjustToContents();
    }

    // ── Utility ───────────────────────────────────────────────────────────────

    private static string ColumnLetter(int col)
    {
        string result = "";
        while (col > 0)
        {
            col--;
            result = (char)('A' + col % 26) + result;
            col /= 26;
        }
        return result;
    }
}
