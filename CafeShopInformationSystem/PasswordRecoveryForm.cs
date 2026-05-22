using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

public sealed class PasswordRecoveryForm : Form
{
    // ── Step 1 controls ──────────────────────────────────────────────────────
    private readonly TextBox  _txtUsername;
    private readonly ComboBox _cmbQuestion;
    private readonly TextBox  _txtAnswer;
    private readonly Button   _btnVerify;

    // ── Step 2 controls ──────────────────────────────────────────────────────
    private readonly Panel  _step2Panel;
    private readonly TextBox _txtNewPassword;
    private readonly TextBox _txtConfirmPassword;
    private readonly Button  _btnReset;

    private int _verifiedUserId = -1;

    public PasswordRecoveryForm()
    {
        AppTheme.StyleForm(this, "Cafe Shop Information System | Password Recovery");
        MaximizeBox = false;
        MinimizeBox = false;

        Panel card = AppTheme.CreateCard(new Rectangle(160, 60, 760, 560));

        Label titleLabel = new()
        {
            Text      = "Password Recovery",
            Font      = AppTheme.HeaderFont(24),
            ForeColor = AppTheme.Ink,
            Location  = new Point(36, 28),
            AutoSize  = true
        };

        Label subtitleLabel = new()
        {
            Text        = "Enter your username and answer your security question to reset your password.",
            Font        = AppTheme.BodyFont(11),
            ForeColor   = AppTheme.SoftText,
            Location    = new Point(36, 76),
            AutoSize    = true,
            MaximumSize = new Size(680, 0)
        };

        // ── Step 1 ────────────────────────────────────────────────────────────
        Label lblUser = new() { Text = "Username", Location = new Point(36, 140), AutoSize = true };
        _txtUsername = AppTheme.CreateTextBox(new Point(36, 164), 680);

        Label lblQuestion = new() { Text = "Security Question", Location = new Point(36, 214), AutoSize = true };
        _cmbQuestion = new ComboBox
        {
            Location      = new Point(36, 238),
            Width         = 680,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor     = Color.FromArgb(31, 26, 36),
            ForeColor     = AppTheme.Ink,
            FlatStyle     = FlatStyle.Flat
        };
        _cmbQuestion.Items.AddRange(
        [
            "What is your first assigned branch?",
            "Who is your favorite coffee bean supplier?",
            "What is your favorite menu item?"
        ]);
        _cmbQuestion.SelectedIndex = 0;

        Label lblAnswer = new() { Text = "Answer", Location = new Point(36, 290), AutoSize = true };
        _txtAnswer = AppTheme.CreateTextBox(new Point(36, 314), 680);

        _btnVerify = AppTheme.CreatePrimaryButton("Verify Identity", new Point(36, 368), new Size(200, 42));
        _btnVerify.Click += BtnVerify_Click;

        Button btnClose = AppTheme.CreateSecondaryButton("Close", new Point(250, 368), new Size(120, 42));
        btnClose.Click += (_, _) => Close();

        // ── Step 2 (hidden until verified) ───────────────────────────────────
        _step2Panel = new Panel
        {
            Location = new Point(36, 420),
            Size     = new Size(680, 120),
            Visible  = false
        };

        Label lblNew = new()
        {
            Text      = "New Password",
            Location  = new Point(0, 0),
            AutoSize  = true,
            ForeColor = AppTheme.SoftText
        };
        _txtNewPassword = AppTheme.CreateTextBox(new Point(0, 22), 320, true);

        Label lblConfirm = new()
        {
            Text      = "Confirm Password",
            Location  = new Point(340, 0),
            AutoSize  = true,
            ForeColor = AppTheme.SoftText
        };
        _txtConfirmPassword = AppTheme.CreateTextBox(new Point(340, 22), 320, true);

        _btnReset = AppTheme.CreatePrimaryButton("Reset Password", new Point(0, 72), new Size(200, 42));
        _btnReset.Click += BtnReset_Click;

        _step2Panel.Controls.AddRange([lblNew, _txtNewPassword, lblConfirm, _txtConfirmPassword, _btnReset]);

        card.Controls.AddRange(
        [
            titleLabel, subtitleLabel,
            lblUser,     _txtUsername,
            lblQuestion, _cmbQuestion,
            lblAnswer,   _txtAnswer,
            _btnVerify,  btnClose,
            _step2Panel
        ]);

        Controls.Add(card);
    }

    // ── Step 1: verify identity ───────────────────────────────────────────────

    private void BtnVerify_Click(object? sender, EventArgs e)
    {
        string username = _txtUsername.Text.Trim();
        string question = _cmbQuestion.SelectedItem?.ToString() ?? "";
        string answer   = _txtAnswer.Text.Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(answer))
        {
            MessageBox.Show("Please fill in all fields.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();

            const string sql =
                "SELECT user_id FROM users " +
                "WHERE username = @u AND security_q = @q AND security_ans = SHA2(@a, 256)";

            using MySqlCommand cmd = new(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@q", question);
            cmd.Parameters.AddWithValue("@a", answer.ToLowerInvariant());

            object? result = cmd.ExecuteScalar();

            if (result is null)
            {
                MessageBox.Show("Identity could not be verified.\nCheck your username and answer.",
                    "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _verifiedUserId = Convert.ToInt32(result);
            _step2Panel.Visible = true;
            _btnVerify.Enabled  = false;
            MessageBox.Show("Identity verified! Please enter your new password below.",
                "Verified", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Step 2: reset password ────────────────────────────────────────────────

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        string newPwd     = _txtNewPassword.Text;
        string confirmPwd = _txtConfirmPassword.Text;

        if (string.IsNullOrWhiteSpace(newPwd) || newPwd.Length < 6)
        {
            MessageBox.Show("Password must be at least 6 characters.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (newPwd != confirmPwd)
        {
            MessageBox.Show("Passwords do not match.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using MySqlConnection conn = DatabaseConnection.GetConnection();
            using MySqlCommand cmd = new(
                "UPDATE users SET password_hash = SHA2(@p, 256) WHERE user_id = @id", conn);
            cmd.Parameters.AddWithValue("@p",  newPwd);
            cmd.Parameters.AddWithValue("@id", _verifiedUserId);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Password reset successfully! You can now log in with your new password.",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
