namespace CafeShopInformationSystem;

public sealed class DashboardForm : Form
{
    private readonly CafeShopData _data;

    public DashboardForm(string username, string role = "Staff")
    {
        _data = CafeShopData.Load();
        AppTheme.StyleForm(this, "Cafe Shop Information System | Dashboard");

        Panel sidebar    = BuildSidebar(username, role);
        Panel heroCard   = BuildHeroCard();
        Panel salesCard  = CreateMetricCard("Order Total",    $"PHP {_data.TotalSales:N2}",          "Orders table total",        new Rectangle(280, 186, 240, 122), AppTheme.Caramel);
        Panel ordersCard = CreateMetricCard("Total Orders",   _data.Orders.Count.ToString(),          "Customer orders recorded",  new Rectangle(540, 186, 240, 122), AppTheme.Matcha);
        Panel stockCard  = CreateMetricCard("Low Stock Items",_data.LowStockCount.ToString("00"),     "Needs reorder attention",   new Rectangle(800, 186, 240, 122), AppTheme.Berry);
        Panel schemaCard = BuildSchemaCard();
        Panel ordersPanel = BuildOrdersPanel();

        Controls.AddRange([sidebar, heroCard, salesCard, ordersCard, stockCard, schemaCard, ordersPanel]);
    }

    // ── Sidebar ───────────────────────────────────────────────────────────────

    private Panel BuildSidebar(string username, string role)
    {
        Panel sidebar = new()
        {
            Dock      = DockStyle.Left,
            Width     = 240,
            BackColor = AppTheme.Espresso
        };

        Label brandLabel = new()
        {
            Text      = "BrewBlush",
            Font      = AppTheme.HeaderFont(24),
            ForeColor = Color.White,
            Location  = new Point(26, 34),
            AutoSize  = true
        };

        Label userLabel = new()
        {
            Text        = $"Signed in as {username}",
            Font        = AppTheme.BodyFont(10),
            ForeColor   = AppTheme.SoftText,
            Location    = new Point(28, 76),
            AutoSize    = true,
            MaximumSize = new Size(175, 0)
        };

        Label roleLabel = new()
        {
            Text      = role,
            Font      = AppTheme.HeaderFont(9),
            ForeColor = AppTheme.Matcha,
            Location  = new Point(28, 100),
            AutoSize  = true
        };

        Button reportButton = AppTheme.CreatePrimaryButton("Open Report", new Point(24, 136), new Size(190, 44));
        reportButton.Click += (_, _) =>
        {
            using ReportGeneratorForm f = new();
            f.ShowDialog(this);
        };

        // ── Transaction buttons ───────────────────────────────────────────────
        Button orderButton = AppTheme.CreatePrimaryButton("Customer Order", new Point(24, 190), new Size(190, 44));
        orderButton.Click += (_, _) =>
        {
            using CustomerOrderForm f = new();
            f.ShowDialog(this);
        };

        Button restockButton = AppTheme.CreatePrimaryButton("Inventory Restock", new Point(24, 244), new Size(190, 44));
        restockButton.Click += (_, _) =>
        {
            using InventoryRestockForm f = new();
            f.ShowDialog(this);
        };

        Button dailySalesButton = AppTheme.CreatePrimaryButton("Daily Sales", new Point(24, 298), new Size(190, 44));
        dailySalesButton.Click += (_, _) =>
        {
            using DailySalesForm f = new();
            f.ShowDialog(this);
        };

        // User Management — visible to Admin and Manager only
        Button userMgmtButton = AppTheme.CreateSecondaryButton("User Management", new Point(24, 352), new Size(190, 44));
        userMgmtButton.Visible = role is "Admin" or "Manager";
        userMgmtButton.Click += (_, _) =>
        {
            using UserManagementForm f = new();
            f.ShowDialog(this);
        };

        Button recoveryButton = AppTheme.CreateSecondaryButton("Password Recovery", new Point(24, 406), new Size(190, 44));
        recoveryButton.Click += (_, _) =>
        {
            using PasswordRecoveryForm f = new();
            f.ShowDialog(this);
        };

        Button aboutButton = AppTheme.CreateSecondaryButton("About Program", new Point(24, 460), new Size(190, 44));
        aboutButton.Click += (_, _) =>
        {
            using AboutProgramForm f = new();
            f.ShowDialog(this);
        };

        Button logoutButton = AppTheme.CreateSecondaryButton("Logout", new Point(24, 514), new Size(190, 44));
        logoutButton.Click += (_, _) => Close();

        Panel schemaTag = AppTheme.CreateCard(new Rectangle(16, 574, 208, 72));
        schemaTag.BackColor = Color.FromArgb(31, 26, 36);

        Label schemaTitle = new()
        {
            Text      = "Connected DB",
            Font      = AppTheme.HeaderFont(10),
            ForeColor = AppTheme.Ink,
            Location  = new Point(14, 12),
            AutoSize  = true
        };

        Label schemaValue = new()
        {
            Text        = "cafe_shop  |  MySQL",
            Font        = AppTheme.BodyFont(9),
            ForeColor   = AppTheme.SoftText,
            Location    = new Point(14, 34),
            AutoSize    = true,
            MaximumSize = new Size(170, 0)
        };

        schemaTag.Controls.AddRange([schemaTitle, schemaValue]);
        sidebar.Controls.AddRange([brandLabel, userLabel, roleLabel, reportButton,
                                   orderButton, restockButton, dailySalesButton,
                                   userMgmtButton, recoveryButton, aboutButton,
                                   logoutButton, schemaTag]);
        return sidebar;
    }

    // ── Hero card ─────────────────────────────────────────────────────────────

    private Panel BuildHeroCard()
    {
        Panel heroCard = AppTheme.CreateCard(new Rectangle(270, 28, 790, 130));
        heroCard.BackColor = Color.FromArgb(35, 28, 39);

        Label titleLabel = new()
        {
            Text      = "Cafe Shop Dashboard",
            Font      = AppTheme.HeaderFont(28),
            ForeColor = AppTheme.Ink,
            Location  = new Point(26, 18),
            AutoSize  = true
        };

        Label subtitleLabel = new()
        {
            Text        = "Monitor orders, products, and inventory from your MySQL-based information system.",
            Font        = AppTheme.BodyFont(11),
            ForeColor   = AppTheme.SoftText,
            Location    = new Point(28, 76),
            AutoSize    = true,
            MaximumSize = new Size(480, 0)
        };

        Panel statusChip = new()
        {
            BackColor = AppTheme.Berry,
            Location  = new Point(598, 24),
            Size      = new Size(160, 34)
        };

        Label chipLabel = new()
        {
            Text      = "MySQL connected",
            Font      = AppTheme.HeaderFont(10),
            ForeColor = Color.White,
            Location  = new Point(18, 8),
            AutoSize  = true
        };
        statusChip.Controls.Add(chipLabel);

        Label dateLabel = new()
        {
            Text      = DateTime.Now.ToString("dddd, MMMM dd, yyyy"),
            Font      = AppTheme.BodyFont(10),
            ForeColor = AppTheme.Matcha,
            Location  = new Point(598, 80),
            AutoSize  = true
        };

        heroCard.Controls.AddRange([titleLabel, subtitleLabel, statusChip, dateLabel]);
        return heroCard;
    }

    // ── Schema card ───────────────────────────────────────────────────────────

    private Panel BuildSchemaCard()
    {
        Panel schemaCard = AppTheme.CreateCard(new Rectangle(270, 330, 330, 278));

        Label schemaTitle = new()
        {
            Text      = "Schema Snapshot",
            Font      = AppTheme.HeaderFont(16),
            ForeColor = AppTheme.Ink,
            Location  = new Point(24, 20),
            AutoSize  = true
        };

        FlowLayoutPanel statsPanel = new()
        {
            Location      = new Point(24, 64),
            Size          = new Size(282, 112),
            FlowDirection = FlowDirection.TopDown,
            WrapContents  = false
        };

        statsPanel.Controls.Add(CreateInfoRow("Customers",      _data.Customers.Count.ToString()));
        statsPanel.Controls.Add(CreateInfoRow("Products",       _data.Products.Count.ToString()));
        statsPanel.Controls.Add(CreateInfoRow("Inventory Rows", _data.InventoryItems.Count.ToString()));
        statsPanel.Controls.Add(CreateInfoRow("Orders",         _data.Orders.Count.ToString()));

        Label viewsTitle = new()
        {
            Text      = "Views and Trigger",
            Font      = AppTheme.HeaderFont(11),
            ForeColor = AppTheme.Matcha,
            Location  = new Point(24, 182),
            AutoSize  = true
        };

        Label viewsValue = new()
        {
            Text        = "v_active_products\nv_low_stock\nv_order_summary\ntrg_order_items_bi",
            Font        = AppTheme.BodyFont(10),
            ForeColor   = AppTheme.Ink,
            Location    = new Point(24, 206),
            AutoSize    = true,
            MaximumSize = new Size(250, 0)
        };

        schemaCard.Controls.AddRange([schemaTitle, statsPanel, viewsTitle, viewsValue]);
        return schemaCard;
    }

    // ── Orders panel ──────────────────────────────────────────────────────────

    private Panel BuildOrdersPanel()
    {
        Panel ordersPanel = AppTheme.CreateCard(new Rectangle(620, 330, 440, 278));

        Label ordersTitle = new()
        {
            Text      = "Recent Order Summary",
            Font      = AppTheme.HeaderFont(16),
            ForeColor = AppTheme.Ink,
            Location  = new Point(24, 20),
            AutoSize  = true
        };

        ListView orderList = new()
        {
            View          = View.Details,
            FullRowSelect = true,
            HeaderStyle   = ColumnHeaderStyle.Nonclickable,
            GridLines     = false,
            BorderStyle   = BorderStyle.None,
            Location      = new Point(24, 60),
            Size          = new Size(392, 172),
            BackColor     = Color.FromArgb(31, 26, 36),
            ForeColor     = AppTheme.Ink
        };
        orderList.Columns.Add("Order",    55);
        orderList.Columns.Add("Customer", 155);
        orderList.Columns.Add("Status",   95);
        orderList.Columns.Add("Total",    80);

        foreach ((OrderRecord order, CustomerRecord? customer) in _data.GetOrderSummary().Take(6))
        {
            orderList.Items.Add(new ListViewItem(
            [
                order.OrderId.ToString(),
                customer?.FullName ?? "Unknown",
                order.OrderStatus,
                order.OrderTotal.ToString("N2")
            ]));
        }

        Label footerHint = new()
        {
            Text      = "Open Report to view the full report generator.",
            Font      = AppTheme.BodyFont(9),
            ForeColor = AppTheme.Matcha,
            Location  = new Point(24, 238),
            AutoSize  = true
        };

        ordersPanel.Controls.AddRange([ordersTitle, orderList, footerHint]);
        return ordersPanel;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Panel CreateMetricCard(string title, string value, string caption, Rectangle bounds, Color accent)
    {
        Panel card = AppTheme.CreateCard(bounds);

        Panel accentBar = new()
        {
            BackColor = accent,
            Location  = new Point(0, 0),
            Size      = new Size(bounds.Width, 8)
        };

        Label titleLabel = new()
        {
            Text      = title,
            Font      = AppTheme.BodyFont(11),
            ForeColor = AppTheme.SoftText,
            Location  = new Point(20, 22),
            AutoSize  = true
        };

        Label valueLabel = new()
        {
            Text      = value,
            Font      = AppTheme.HeaderFont(18),
            ForeColor = AppTheme.Ink,
            Location  = new Point(20, 46),
            Size      = new Size(bounds.Width - 40, 42),
            TextAlign = ContentAlignment.MiddleLeft
        };

        Label captionLabel = new()
        {
            Text        = caption,
            Font        = AppTheme.BodyFont(9),
            ForeColor   = AppTheme.Matcha,
            Location    = new Point(20, 88),
            AutoSize    = true,
            MaximumSize = new Size(bounds.Width - 40, 0)
        };

        card.Controls.AddRange([accentBar, titleLabel, valueLabel, captionLabel]);
        return card;
    }

    private static Panel CreateInfoRow(string label, string value)
    {
        Panel row = new()
        {
            Size      = new Size(260, 24),
            BackColor = Color.Transparent,
            Margin    = new Padding(0, 0, 0, 4)
        };

        Label nameLabel = new()
        {
            Text      = label,
            Font      = AppTheme.BodyFont(10),
            ForeColor = AppTheme.SoftText,
            Location  = new Point(0, 2),
            AutoSize  = true
        };

        Label valueLabel = new()
        {
            Text      = value,
            Font      = AppTheme.HeaderFont(10),
            ForeColor = AppTheme.Ink,
            Location  = new Point(195, 1),
            AutoSize  = true
        };

        row.Controls.AddRange([nameLabel, valueLabel]);
        return row;
    }
}
