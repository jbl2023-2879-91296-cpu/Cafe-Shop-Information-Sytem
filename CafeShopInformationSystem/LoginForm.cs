using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

public sealed class LoginForm : Form
{
    private readonly TextBox _usernameTextBox;
    private readonly TextBox _passwordTextBox;

    public LoginForm()
    {
        AppTheme.StyleForm(this, "Cafe Shop Information System | Login");

        Panel heroPanel = new()
        {
            Dock      = DockStyle.Left,
            Width     = 430,
            BackColor = AppTheme.Espresso
        };

        Label heroTitle = new()
        {
            Text      = "BrewBlush",
            Font      = AppTheme.HeaderFont(28),
            ForeColor = Color.White,
            Location  = new Point(48, 120),
            AutoSize  = true
        };

        Label heroSubtitle = new()
        {
            Text         = "Cute cafe management made easy\nfor orders, staff monitoring,\nand sweet daily reporting.",
            Font         = AppTheme.BodyFont(14),
            ForeColor    = AppTheme.SoftText,
            Location     = new Point(48, 180),
            AutoSize     = true,
            MaximumSize  = new Size(320, 0)
        };

        Label heroBadge = new()
        {
            Text      = "Pink Theme Edition",
            Font      = AppTheme.HeaderFont(10),
            ForeColor = AppTheme.Ink,
            BackColor = AppTheme.Rose,
            Location  = new Point(48, 90),
            AutoSize  = true,
            Padding   = new Padding(12, 6, 12, 6)
        };

        Label dbLabel = new()
        {
            Text        = "Database: cafe_shop  |  MySQL",
            Font        = AppTheme.BodyFont(10),
            ForeColor   = AppTheme.SoftText,
            Location    = new Point(48, 560),
            AutoSize    = true,
            MaximumSize = new Size(320, 0)
        };

        heroPanel.Controls.AddRange([heroBadge, heroTitle, heroSubtitle, dbLabel]);

        Panel loginCard = AppTheme.CreateCard(new Rectangle(500, 85, 470, 540));

        Label welcomeLabel = new()
        {
            Text        = "Welcome back, bestie",
            Font        = AppTheme.HeaderFont(24),
            ForeColor   = AppTheme.Ink,
            Location    = new Point(40, 40),
            AutoSize    = true,
            MaximumSize = new Size(380, 0)
        };

        Label helperLabel = new()
        {
            Text        = "Sign in to manage your cute cafe operations and reports.",
            Font        = AppTheme.BodyFont(11),
            ForeColor   = AppTheme.SoftText,
            Location    = new Point(40, 98),
            AutoSize    = true,
            MaximumSize = new Size(380, 0)
        };

        Label usernameLabel = new()
        {
            Text     = "Username",
            Location = new Point(40, 170),
            AutoSize = true
        };

        _usernameTextBox = AppTheme.CreateTextBox(new Point(40, 198), 380);

        Label passwordLabel = new()
        {
            Text     = "Password",
            Location = new Point(40, 255),
            AutoSize = true
        };

        _passwordTextBox = AppTheme.CreateTextBox(new Point(40, 283), 380, true);

        Button loginButton = AppTheme.CreatePrimaryButton("Sign In", new Point(40, 340), new Size(380, 46));
        loginButton.Click += LoginButton_Click;

        // Allow pressing Enter to log in
        _passwordTextBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) LoginButton_Click(null, EventArgs.Empty);
        };

        LinkLabel forgotPasswordLink = AppTheme.CreateLink("Forgot password?", new Point(40, 404));
        forgotPasswordLink.Click += (_, _) => OpenDialog(new PasswordRecoveryForm());

        LinkLabel aboutLink = AppTheme.CreateLink("About the program", new Point(40, 432));
        aboutLink.Click += (_, _) => OpenDialog(new AboutProgramForm());

        loginCard.Controls.AddRange(
        [
            welcomeLabel,
            helperLabel,
            usernameLabel,
            _usernameTextBox,
            passwordLabel,
            _passwordTextBox,
            loginButton,
            forgotPasswordLink,
            aboutLink
        ]);

        Controls.Add(heroPanel);
        Controls.Add(loginCard);
    }

    // ── Login logic ──────────────────────────────────────────────────────────

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        string username = _usernameTextBox.Text.Trim();
        string password = _passwordTextBox.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Please enter your username and password.", "Missing Information",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();

            const string sql =
                "SELECT user_id, full_name, role, is_active " +
                "FROM users " +
                "WHERE username = @u AND password_hash = SHA2(@p, 256)";

            using MySqlCommand cmd = new(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using MySqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isActive = reader.GetBoolean("is_active");
            if (!isActive)
            {
                MessageBox.Show("Your account has been deactivated.\nPlease contact an administrator.",
                    "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = reader.GetString("full_name");
            string role     = reader.GetString("role");
            reader.Close();

            Hide();
            using DashboardForm dashboardForm = new(fullName, role);
            dashboardForm.ShowDialog(this);
            Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not connect to the database.\n\n{ex.Message}\n\n" +
                "Make sure MySQL is running and run cafe_shop_users.sql first.",
                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenDialog(Form form)
    {
        using (form) form.ShowDialog(this);
    }
}
