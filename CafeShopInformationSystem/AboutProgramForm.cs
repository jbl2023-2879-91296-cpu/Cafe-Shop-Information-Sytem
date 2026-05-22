namespace CafeShopInformationSystem;

public sealed class AboutProgramForm : Form
{
    public AboutProgramForm()
    {
        CafeShopData data = CafeShopData.Load();
        AppTheme.StyleForm(this, "Cafe Shop Information System | About");
        MaximizeBox = false;
        MinimizeBox = false;

        Panel card = AppTheme.CreateCard(new Rectangle(160, 60, 760, 560));

        Label titleLabel = new()
        {
            Text = "About the Program",
            Font = AppTheme.HeaderFont(24),
            ForeColor = AppTheme.Ink,
            Location = new Point(36, 32),
            AutoSize = true
        };

        Label descriptionLabel = new()
        {
            Text = "BrewBlush is a cute sample Information System interface for a cafe shop.\nIt demonstrates account access, dashboard monitoring, and report preparation.",
            Font = AppTheme.BodyFont(11),
            ForeColor = AppTheme.SoftText,
            Location = new Point(36, 82),
            AutoSize = true,
            MaximumSize = new Size(675, 0)
        };

        GroupBox detailsGroup = new()
        {
            Text = "System Details",
            Location = new Point(36, 165),
            ForeColor = AppTheme.Ink,
            Size = new Size(680, 220)
        };

        Label detailsLabel = new()
        {
            Text = "Program Name: BrewBlush Cafe Shop Information System\n" +
                   "Course Activity: Activities 4 and 5\n" +
                   "Platform: C# Windows Forms\n" +
                   "Database Script: cafe_shop-Triggers.sql\n" +
                   $"Schema Used: {data.Customers.Count} customers, {data.Products.Count} products,\n" +
                   $"             {data.InventoryItems.Count} inventory rows, {data.Orders.Count} orders\n" +
                   "Main Views: v_active_products, v_low_stock, v_order_summary",
            Location = new Point(22, 34),
            AutoSize = true,
            MaximumSize = new Size(630, 0),
            Font = AppTheme.BodyFont(11)
        };
        detailsGroup.Controls.Add(detailsLabel);

        Label footerLabel = new()
        {
            Text = "This interface now reads your SQL dump file so the dashboard and reports reflect the real cafe_shop schema.",
            Font = AppTheme.BodyFont(10),
            ForeColor = AppTheme.Matcha,
            Location = new Point(36, 405),
            AutoSize = true,
            MaximumSize = new Size(680, 0)
        };

        Button closeButton = AppTheme.CreatePrimaryButton("Close", new Point(36, 485), new Size(130, 42));
        closeButton.Click += (_, _) => Close();

        card.Controls.AddRange([titleLabel, descriptionLabel, detailsGroup, footerLabel, closeButton]);
        Controls.Add(card);
    }
}
