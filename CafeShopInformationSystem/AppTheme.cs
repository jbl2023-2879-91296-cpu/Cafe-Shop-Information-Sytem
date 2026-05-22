using System.Drawing.Drawing2D;

namespace CafeShopInformationSystem;

internal static class AppTheme
{
    public static readonly Color Espresso = Color.FromArgb(20, 18, 24);
    public static readonly Color Latte = Color.FromArgb(27, 22, 31);
    public static readonly Color Caramel = Color.FromArgb(255, 92, 163);
    public static readonly Color Cream = Color.FromArgb(41, 34, 47);
    public static readonly Color Matcha = Color.FromArgb(255, 150, 206);
    public static readonly Color Ink = Color.FromArgb(255, 228, 240);
    public static readonly Color Rose = Color.FromArgb(59, 42, 58);
    public static readonly Color Blush = Color.FromArgb(92, 63, 88);
    public static readonly Color Berry = Color.FromArgb(214, 75, 150);
    public static readonly Color SoftText = Color.FromArgb(211, 186, 202);
    public static readonly Color Border = Color.FromArgb(96, 63, 95);

    public static Font HeaderFont(float size) => new("Segoe UI Semibold", size, FontStyle.Bold);

    public static Font BodyFont(float size) => new("Segoe UI", size, FontStyle.Regular);

    public static Button CreatePrimaryButton(string text, Point location, Size size)
    {
        Button button = new()
        {
            Text = text,
            Location = location,
            Size = size,
            BackColor = Caramel,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = HeaderFont(10),
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseDownBackColor = Berry;
        button.FlatAppearance.MouseOverBackColor = Berry;
        return button;
    }

    public static Button CreateSecondaryButton(string text, Point location, Size size)
    {
        Button button = new()
        {
            Text = text,
            Location = location,
            Size = size,
            BackColor = Rose,
            ForeColor = Ink,
            FlatStyle = FlatStyle.Flat,
            Font = HeaderFont(10),
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseDownBackColor = Blush;
        button.FlatAppearance.MouseOverBackColor = Blush;
        return button;
    }

    public static TextBox CreateTextBox(Point location, int width, bool isPassword = false)
    {
        return new TextBox
        {
            Location = location,
            Width = width,
            Font = BodyFont(11),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(31, 26, 36),
            ForeColor = Ink,
            UseSystemPasswordChar = isPassword
        };
    }

    public static LinkLabel CreateLink(string text, Point location)
    {
        return new LinkLabel
        {
            Text = text,
            Location = location,
            AutoSize = true,
            LinkColor = Matcha,
            ActiveLinkColor = Caramel,
            VisitedLinkColor = Berry,
            Font = BodyFont(9)
        };
    }

    public static void StyleForm(Form form, string title)
    {
        form.Text = title;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ClientSize = new Size(1080, 680);
        form.BackColor = Latte;
        form.ForeColor = Ink;
        form.Font = BodyFont(10);
    }

    public static Panel CreateCard(Rectangle bounds)
    {
        Panel panel = new()
        {
            Bounds = bounds,
            BackColor = Cream
        };

        panel.Paint += (_, e) =>
        {
            using GraphicsPath path = RoundedRectangle(panel.ClientRectangle, 24);
            panel.Region = new Region(path);
        };

        return panel;
    }

    private static GraphicsPath RoundedRectangle(Rectangle rectangle, int radius)
    {
        GraphicsPath path = new();
        int diameter = radius * 2;

        path.AddArc(rectangle.X, rectangle.Y, diameter, diameter, 180, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Y, diameter, diameter, 270, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rectangle.X, rectangle.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
