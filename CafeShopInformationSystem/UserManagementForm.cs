using System.Data;
using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

/// <summary>
/// User Management form — Add, Update, Activate / Deactivate, List / Search accounts.
/// </summary>
public sealed class UserManagementForm : Form
{
    // ── Controls ─────────────────────────────────────────────────────────────
    private readonly TextBox      _searchBox;
    private readonly DataGridView _grid;
    private readonly Label        _statusLabel;

    // Detail-panel controls
    private readonly TextBox  _txtUsername;
    private readonly TextBox  _txtFullName;
    private readonly TextBox  _txtEmail;
    private readonly TextBox  _txtPassword;
    private readonly ComboBox _cmbRole;
    private readonly ComboBox _cmbSecurityQ;
    private readonly TextBox  _txtSecurityAns;
    private readonly Label    _lblFormTitle;
    private readonly Button   _btnSave;
    private readonly Button   _btnActivate;
    private readonly Button   _btnDeactivate;
    private readonly Button   _btnClear;

    private int _editingUserId = -1;

    // ── Constructor ──────────────────────────────────────────────────────────
    public UserManagementForm()
    {
        AppTheme.StyleForm(this, "Cafe Shop Information System | User Management");
        MaximizeBox = false;
        ClientSize  = new Size(1200, 820);

        // ── Page title ───────────────────────────────────────────────────────
        Label titleLabel = new()
        {
            Text      = "User Management",
            Font      = AppTheme.HeaderFont(24),
            ForeColor = AppTheme.Ink,
            Location  = new Point(30, 20),
            AutoSize  = true
        };

        Label subtitleLabel = new()
        {
            Text      = "Add, update, activate or deactivate staff accounts.",
            Font      = AppTheme.BodyFont(11),
            ForeColor = AppTheme.SoftText,
            Location  = new Point(32, 58),
            AutoSize  = true
        };

        // ── Search bar ───────────────────────────────────────────────────────
        Label searchLabel = new()
        {
            Text      = "Search",
            Font      = AppTheme.BodyFont(10),
            ForeColor = AppTheme.SoftText,
            Location  = new Point(30, 96),
            AutoSize  = true
        };

        _searchBox = AppTheme.CreateTextBox(new Point(30, 116), 340);
        _searchBox.PlaceholderText = "Search by username or name…";
        _searchBox.TextChanged += (_, _) => LoadUsers();

        Button btnRefresh = AppTheme.CreateSecondaryButton("⟳  Refresh", new Point(382, 114), new Size(110, 34));
        btnRefresh.Click += (_, _) => LoadUsers();

        // ── Account list grid ────────────────────────────────────────────────
        Label listLabel = new()
        {
            Text      = "Account List",
            Font      = AppTheme.HeaderFont(12),
            ForeColor = AppTheme.Ink,
            Location  = new Point(30, 162),
            AutoSize  = true
        };

        _grid = new DataGridView
        {
            Location    = new Point(30, 188),
            Size        = new Size(590, 570),
            ReadOnly    = true,
            AllowUserToAddRows  = false,
            MultiSelect         = false,
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor     = Color.FromArgb(31, 26, 36),
            BorderStyle         = BorderStyle.None,
            RowHeadersVisible   = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 38,
            RowTemplate         = { Height = 30 }
        };
        _grid.DefaultCellStyle.BackColor          = Color.FromArgb(31, 26, 36);
        _grid.DefaultCellStyle.ForeColor          = AppTheme.Ink;
        _grid.DefaultCellStyle.SelectionBackColor = AppTheme.Berry;
        _grid.DefaultCellStyle.SelectionForeColor = Color.White;
        _grid.DefaultCellStyle.Padding            = new Padding(4, 0, 4, 0);
        _grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Espresso;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Ink;
        _grid.ColumnHeadersDefaultCellStyle.Font      = AppTheme.HeaderFont(10);
        _grid.EnableHeadersVisualStyles = false;
        _grid.CellClick += Grid_CellClick;

        // ── Detail / edit card ───────────────────────────────────────────────
        Panel detailCard = AppTheme.CreateCard(new Rectangle(648, 96, 524, 700));

        _lblFormTitle = new Label
        {
            Text      = "Add New Account",
            Font      = AppTheme.HeaderFont(18),
            ForeColor = AppTheme.Ink,
            Location  = new Point(28, 20),
            AutoSize  = true
        };

        // row spacing constant
        const int lh = 22;   // label height
        const int th = 28;   // textbox height
        const int gap = 14;  // gap between fields

        int y = 58;

        // ── Username ─────────────────────────────────────────────────────────
        Label lblUser = MakeLabel("Username", new Point(28, y));
        y += lh;
        _txtUsername = AppTheme.CreateTextBox(new Point(28, y), 464);
        y += th + gap;

        // ── Full Name ────────────────────────────────────────────────────────
        Label lblName = MakeLabel("Full Name", new Point(28, y));
        y += lh;
        _txtFullName = AppTheme.CreateTextBox(new Point(28, y), 464);
        y += th + gap;

        // ── Email ────────────────────────────────────────────────────────────
        Label lblEmail = MakeLabel("Email", new Point(28, y));
        y += lh;
        _txtEmail = AppTheme.CreateTextBox(new Point(28, y), 464);
        y += th + gap;

        // ── Password ─────────────────────────────────────────────────────────
        Label lblPwd = MakeLabel("Password  (leave blank to keep current)", new Point(28, y));
        y += lh;
        _txtPassword = AppTheme.CreateTextBox(new Point(28, y), 464, true);
        y += th + gap;

        // ── Role ─────────────────────────────────────────────────────────────
        Label lblRole = MakeLabel("Role", new Point(28, y));
        y += lh;
        _cmbRole = new ComboBox
        {
            Location      = new Point(28, y),
            Width         = 464,
            Height        = 32,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor     = Color.FromArgb(31, 26, 36),
            ForeColor     = AppTheme.Ink,
            FlatStyle     = FlatStyle.Flat,
            Font          = AppTheme.BodyFont(11)
        };
        _cmbRole.Items.AddRange(["Admin", "Manager", "Staff", "Cashier"]);
        _cmbRole.SelectedIndex = 2;
        y += th + gap;

        // ── Security Question ─────────────────────────────────────────────────
        Label lblSecQ = MakeLabel("Security Question", new Point(28, y));
        y += lh;
        _cmbSecurityQ = new ComboBox
        {
            Location      = new Point(28, y),
            Width         = 464,
            Height        = 32,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor     = Color.FromArgb(31, 26, 36),
            ForeColor     = AppTheme.Ink,
            FlatStyle     = FlatStyle.Flat,
            Font          = AppTheme.BodyFont(11)
        };
        _cmbSecurityQ.Items.AddRange([
            "What is your first assigned branch?",
            "Who is your favorite coffee bean supplier?",
            "What is your favorite menu item?"
        ]);
        _cmbSecurityQ.SelectedIndex = 0;
        y += th + gap;

        // ── Security Answer ───────────────────────────────────────────────────
        Label lblSecA = MakeLabel("Security Answer", new Point(28, y));
        y += lh;
        _txtSecurityAns = AppTheme.CreateTextBox(new Point(28, y), 464);
        y += th + gap + 4;

        // ── Save / Clear buttons ──────────────────────────────────────────────
        _btnSave = AppTheme.CreatePrimaryButton("Save Account", new Point(28, y), new Size(200, 44));
        _btnSave.Click += BtnSave_Click;

        _btnClear = AppTheme.CreateSecondaryButton("Clear / New", new Point(240, y), new Size(150, 44));
        _btnClear.Click += (_, _) => ClearForm();
        y += 44 + gap + 4;

        // ── Activate / Deactivate ─────────────────────────────────────────────
        Label lblStatusActions = MakeLabel("Account Status", new Point(28, y));
        y += lh + 4;

        _btnActivate = AppTheme.CreateSecondaryButton("✔  Activate", new Point(28, y), new Size(220, 44));
        _btnActivate.Click += (_, _) => SetActiveStatus(true);

        _btnDeactivate = AppTheme.CreateSecondaryButton("✖  Deactivate", new Point(260, y), new Size(220, 44));
        _btnDeactivate.Click += (_, _) => SetActiveStatus(false);
        y += 44 + gap;

        // ── Hint ─────────────────────────────────────────────────────────────
        Label hintLabel = new()
        {
            Text        = "Click any row in the list to load it for editing.",
            Font        = AppTheme.BodyFont(9),
            ForeColor   = AppTheme.SoftText,
            Location    = new Point(28, y),
            AutoSize    = true,
            MaximumSize = new Size(464, 0)
        };

        detailCard.Controls.AddRange([
            _lblFormTitle,
            lblUser,    _txtUsername,
            lblName,    _txtFullName,
            lblEmail,   _txtEmail,
            lblPwd,     _txtPassword,
            lblRole,    _cmbRole,
            lblSecQ,    _cmbSecurityQ,
            lblSecA,    _txtSecurityAns,
            _btnSave,   _btnClear,
            lblStatusActions,
            _btnActivate, _btnDeactivate,
            hintLabel
        ]);

        // ── Status bar ───────────────────────────────────────────────────────
        _statusLabel = new Label
        {
            Text      = "Ready.",
            Font      = AppTheme.BodyFont(9),
            ForeColor = AppTheme.Matcha,
            Location  = new Point(30, 774),
            AutoSize  = true
        };

        Controls.AddRange([
            titleLabel, subtitleLabel,
            searchLabel, _searchBox, btnRefresh,
            listLabel, _grid,
            detailCard,
            _statusLabel
        ]);

        LoadUsers();
        ClearForm();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static Label MakeLabel(string text, Point location) => new()
    {
        Text      = text,
        Location  = location,
        AutoSize  = true,
        ForeColor = AppTheme.SoftText,
        Font      = AppTheme.BodyFont(10)
    };

    private void SetStatus(string message, bool isError = false)
    {
        _statusLabel.Text      = message;
        _statusLabel.ForeColor = isError ? AppTheme.Berry : AppTheme.Matcha;
    }

    // ── Load / Search ────────────────────────────────────────────────────────

    private void LoadUsers()
    {
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();

            string keyword = _searchBox.Text.Trim();
            string sql = string.IsNullOrEmpty(keyword)
                ? "SELECT user_id, username, full_name, email, role, is_active, created_at FROM users ORDER BY user_id"
                : "SELECT user_id, username, full_name, email, role, is_active, created_at FROM users " +
                  "WHERE username LIKE @kw OR full_name LIKE @kw ORDER BY user_id";

            using MySqlCommand cmd = new(sql, conn);
            if (!string.IsNullOrEmpty(keyword))
                cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");

            using MySqlDataAdapter adapter = new(cmd);
            DataTable table = new();
            adapter.Fill(table);

            if (table.Columns.Contains("user_id"))    table.Columns["user_id"]!.ColumnName    = "ID";
            if (table.Columns.Contains("username"))   table.Columns["username"]!.ColumnName   = "Username";
            if (table.Columns.Contains("full_name"))  table.Columns["full_name"]!.ColumnName  = "Full Name";
            if (table.Columns.Contains("email"))      table.Columns["email"]!.ColumnName      = "Email";
            if (table.Columns.Contains("role"))       table.Columns["role"]!.ColumnName       = "Role";
            if (table.Columns.Contains("is_active"))  table.Columns["is_active"]!.ColumnName  = "Active";
            if (table.Columns.Contains("created_at")) table.Columns["created_at"]!.ColumnName = "Created";

            _grid.CellClick -= Grid_CellClick;
            _grid.DataSource = table;
            _grid.CellClick += Grid_CellClick;

            SetStatus($"{table.Rows.Count} account(s) found.");
        }
        catch (Exception ex)
        {
            SetStatus($"Error loading users: {ex.Message}", true);
        }
    }

    // ── Grid cell click → populate form ──────────────────────────────────────

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow row = _grid.Rows[e.RowIndex];
        if (row.Cells["ID"].Value is null) return;

        _editingUserId = Convert.ToInt32(row.Cells["ID"].Value);

        // Load security question from DB for this user
        string secQ = "";
        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlCommand cmd = new("SELECT security_q FROM users WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", _editingUserId);
            secQ = cmd.ExecuteScalar()?.ToString() ?? "";
        }
        catch { /* ignore, just leave blank */ }

        _lblFormTitle.Text  = "Edit Account";
        _txtUsername.Text   = row.Cells["Username"].Value?.ToString() ?? "";
        _txtFullName.Text   = row.Cells["Full Name"].Value?.ToString() ?? "";
        _txtEmail.Text      = row.Cells["Email"].Value?.ToString() ?? "";
        _txtPassword.Text   = "";
        _txtSecurityAns.Text = "";  // never pre-fill answer

        int qIndex = _cmbSecurityQ.Items.IndexOf(secQ);
        _cmbSecurityQ.SelectedIndex = qIndex >= 0 ? qIndex : 0;

        int roleIndex = _cmbRole.Items.IndexOf(row.Cells["Role"].Value?.ToString() ?? "Staff");
        _cmbRole.SelectedIndex = roleIndex >= 0 ? roleIndex : 2;

        bool isActive = Convert.ToBoolean(row.Cells["Active"].Value);
        _btnActivate.Enabled   = !isActive;
        _btnDeactivate.Enabled = isActive;
    }

    // ── Save (Add or Update) ─────────────────────────────────────────────────

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        string username  = _txtUsername.Text.Trim();
        string fullName  = _txtFullName.Text.Trim();
        string email     = _txtEmail.Text.Trim();
        string password  = _txtPassword.Text;
        string role      = _cmbRole.SelectedItem?.ToString() ?? "Staff";
        string secQ      = _cmbSecurityQ.SelectedItem?.ToString() ?? "";
        string secAns    = _txtSecurityAns.Text.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
        {
            MessageBox.Show("Username, Full Name, and Email are required.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();

            if (_editingUserId == -1)
            {
                // ── INSERT ────────────────────────────────────────────────────
                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Password is required for new accounts.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(secAns))
                {
                    MessageBox.Show("Security answer is required for new accounts.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                const string sql =
                    "INSERT INTO users (username, password_hash, full_name, email, role, is_active, security_q, security_ans) " +
                    "VALUES (@u, SHA2(@p,256), @n, @e, @r, 1, @sq, SHA2(@sa,256))";

                using MySqlCommand cmd = new(sql, conn);
                cmd.Parameters.AddWithValue("@u",  username);
                cmd.Parameters.AddWithValue("@p",  password);
                cmd.Parameters.AddWithValue("@n",  fullName);
                cmd.Parameters.AddWithValue("@e",  email);
                cmd.Parameters.AddWithValue("@r",  role);
                cmd.Parameters.AddWithValue("@sq", secQ);
                cmd.Parameters.AddWithValue("@sa", secAns);
                cmd.ExecuteNonQuery();
                SetStatus($"Account '{username}' created successfully.");
            }
            else
            {
                // ── UPDATE ────────────────────────────────────────────────────
                // Build SQL dynamically based on what was filled in
                bool changePassword = !string.IsNullOrWhiteSpace(password);
                bool changeAnswer   = !string.IsNullOrWhiteSpace(secAns);

                string sql =
                    "UPDATE users SET username=@u, full_name=@n, email=@e, role=@r, security_q=@sq" +
                    (changePassword ? ", password_hash=SHA2(@p,256)" : "") +
                    (changeAnswer   ? ", security_ans=SHA2(@sa,256)" : "") +
                    " WHERE user_id=@id";

                using MySqlCommand cmd = new(sql, conn);
                cmd.Parameters.AddWithValue("@u",  username);
                cmd.Parameters.AddWithValue("@n",  fullName);
                cmd.Parameters.AddWithValue("@e",  email);
                cmd.Parameters.AddWithValue("@r",  role);
                cmd.Parameters.AddWithValue("@sq", secQ);
                cmd.Parameters.AddWithValue("@id", _editingUserId);
                if (changePassword) cmd.Parameters.AddWithValue("@p",  password);
                if (changeAnswer)   cmd.Parameters.AddWithValue("@sa", secAns);
                cmd.ExecuteNonQuery();
                SetStatus($"Account '{username}' updated successfully.");
            }

            LoadUsers();
            ClearForm();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            SetStatus("Username already exists. Choose a different one.", true);
            MessageBox.Show("That username is already taken.", "Duplicate Username",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            SetStatus($"Error saving account: {ex.Message}", true);
            MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Activate / Deactivate ────────────────────────────────────────────────

    private void SetActiveStatus(bool active)
    {
        if (_editingUserId == -1)
        {
            MessageBox.Show("Select an account from the list first.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string action = active ? "activate" : "deactivate";
        if (MessageBox.Show($"Are you sure you want to {action} this account?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlCommand cmd = new("UPDATE users SET is_active=@a WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@a",  active ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", _editingUserId);
            cmd.ExecuteNonQuery();

            SetStatus($"Account {(active ? "activated" : "deactivated")} successfully.");
            LoadUsers();
            ClearForm();
        }
        catch (Exception ex)
        {
            SetStatus($"Error updating status: {ex.Message}", true);
        }
    }

    // ── Clear form ───────────────────────────────────────────────────────────

    private void ClearForm()
    {
        _editingUserId              = -1;
        _lblFormTitle.Text          = "Add New Account";
        _txtUsername.Text           = "";
        _txtFullName.Text           = "";
        _txtEmail.Text              = "";
        _txtPassword.Text           = "";
        _txtSecurityAns.Text        = "";
        _cmbRole.SelectedIndex      = 2;
        _cmbSecurityQ.SelectedIndex = 0;
        _btnActivate.Enabled        = true;
        _btnDeactivate.Enabled      = true;
        _grid.ClearSelection();
    }
}
