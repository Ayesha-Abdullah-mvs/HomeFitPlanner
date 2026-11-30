using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HomeFitPlanner.Core.Services;

namespace HomeFitPlanner.UI;

/// <summary>
/// Login / Register screen. Shown at startup and again after every sign-out.
/// Calls onAuthenticated() when the user successfully logs in or registers.
/// </summary>
public class LoginForm : Form
{
    private readonly Action _onAuthenticated;
    private readonly AuthService _auth = AuthService.Instance;

    private TextBox _txtLoginId = null!;
    private TextBox _txtLoginPass = null!;
    private Label _lblLoginError = null!;
    private Button _btnLogin = null!;

    private TextBox _txtRegName = null!;
    private TextBox _txtRegEmail = null!;
    private TextBox _txtRegUsername = null!;
    private TextBox _txtRegPass = null!;
    private TextBox _txtRegPassConfirm = null!;
    private ComboBox _cmbRegGoal = null!;
    private Label _lblRegError = null!;
    private Button _btnRegister = null!;

    private Button _btnTabLogin = null!;
    private Button _btnTabRegister = null!;
    private Panel _pnlLoginTab = null!;
    private Panel _pnlRegisterTab = null!;

    public LoginForm(Action onAuthenticated)
    {
        _onAuthenticated = onAuthenticated;
        InitializeComponent();
    }

    /// <summary>Clears all fields and brings the form back to the front after sign-out.</summary>
    public void ResetAndShow()
    {
        _txtLoginId.Text = string.Empty;
        _txtLoginPass.Text = string.Empty;
        _lblLoginError.Text = string.Empty;
        _btnLogin.Enabled = true;
        _btnLogin.Text = "Log In";

        _txtRegName.Text = string.Empty;
        _txtRegEmail.Text = string.Empty;
        _txtRegUsername.Text = string.Empty;
        _txtRegPass.Text = string.Empty;
        _txtRegPassConfirm.Text = string.Empty;
        _lblRegError.Text = string.Empty;
        _btnRegister.Enabled = true;
        _btnRegister.Text = "Create Account";
        _cmbRegGoal.SelectedIndex = 0;

        // Always return to the Log In tab
        SwitchTab(login: true);

        Show();
        BringToFront();
        Activate();
    }

    private void InitializeComponent()
    {
        Text = "HomeFit Planner — Welcome";
        Size = new Size(500, 620);
        MinimumSize = new Size(500, 620);
        MaximumSize = new Size(500, 620);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = Color.FromArgb(7, 7, 11);
        DoubleBuffered = true;

        // Closing the login form exits the app
        FormClosing += (s, e) => Application.Exit();

        Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(40, 55, 80), 2);
            e.Graphics.DrawRectangle(pen, 1, 1, ClientSize.Width - 2, ClientSize.Height - 2);
        };
        MouseDown += DragForm_MouseDown;

        // ✕ close button — exits the whole app
        var btnClose = new Button
        {
            Text = "✕",
            Font = new Font("Segoe UI", 11, FontStyle.Regular),
            ForeColor = Color.FromArgb(148, 163, 184),
            BackColor = Color.Transparent,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(34, 34),
            Location = new Point(ClientSize.Width - 44, 10),
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnClose.Click += (s, e) => Application.Exit();
        Controls.Add(btnClose);

        // Branding
        Controls.Add(new Label
        {
            Text = "💪 HomeFit Planner",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(204, 255, 0),
            AutoSize = true,
            Location = new Point(40, 36)
        });
        Controls.Add(new Label
        {
            Text = "Personalized Home Workout Planning System",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(123, 126, 153),
            AutoSize = true,
            Location = new Point(40, 72)
        });

        // Tab bar
        var pnlTabs = new Panel
        {
            Location = new Point(40, 110),
            Size = new Size(420, 44),
            BackColor = Color.FromArgb(17, 18, 32)
        };
        _btnTabLogin = CreateTabButton("Log In", 0, true);
        _btnTabLogin.Click += (s, e) => SwitchTab(login: true);
        _btnTabRegister = CreateTabButton("Create Account", 210, false);
        _btnTabRegister.Click += (s, e) => SwitchTab(login: false);
        pnlTabs.Controls.Add(_btnTabLogin);
        pnlTabs.Controls.Add(_btnTabRegister);
        Controls.Add(pnlTabs);

        _pnlLoginTab = BuildLoginPanel();
        _pnlLoginTab.Location = new Point(40, 162);
        Controls.Add(_pnlLoginTab);

        _pnlRegisterTab = BuildRegisterPanel();
        _pnlRegisterTab.Location = new Point(40, 162);
        _pnlRegisterTab.Visible = false;
        Controls.Add(_pnlRegisterTab);

        Controls.Add(new Label
        {
            Text = "DSA Final Project — Institute of Data Science, UET Lahore",
            Font = new Font("Segoe UI", 7.5f),
            ForeColor = Color.FromArgb(60, 70, 90),
            AutoSize = true,
            Location = new Point(40, 578)
        });
    }

    // ── Panels ────────────────────────────────────────────────────────────────

    private Panel BuildLoginPanel()
    {
        var pnl = new Panel { Size = new Size(420, 390), BackColor = Color.FromArgb(17, 18, 32) };
        pnl.Paint += PanelBorderPaint;
        int y = 24;

        AddFormLabel(pnl, "Email or Username", ref y);
        _txtLoginId = AddTextBox(pnl, ref y);
        _txtLoginId.PlaceholderText = "Enter your email or username";

        AddFormLabel(pnl, "Password", ref y);
        _txtLoginPass = AddTextBox(pnl, ref y, isPassword: true);
        _txtLoginPass.PlaceholderText = "Enter your password";
        _txtLoginPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };

        y += 8;
        _lblLoginError = new Label
        {
            Text = string.Empty,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(239, 68, 68),
            Location = new Point(16, y),
            Size = new Size(388, 20)
        };
        pnl.Controls.Add(_lblLoginError);
        y += 26;

        _btnLogin = new Button
        {
            Text = "Log In",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.Black,
            BackColor = Color.FromArgb(204, 255, 0),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(388, 44),
            Location = new Point(16, y),
            Cursor = Cursors.Hand
        };
        _btnLogin.FlatAppearance.BorderSize = 0;
        _btnLogin.Click += (s, e) => DoLogin();
        pnl.Controls.Add(_btnLogin);
        y += 54;

        pnl.Controls.Add(new Label
        {
            Text = "Don't have an account? Click \"Create Account\" above.",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(16, y),
            AutoSize = true
        });

        return pnl;
    }

    private Panel BuildRegisterPanel()
    {
        var pnl = new Panel { Size = new Size(420, 410), BackColor = Color.FromArgb(17, 18, 32) };
        pnl.Paint += PanelBorderPaint;
        int y = 20;

        AddFormLabel(pnl, "Full Name", ref y);
        _txtRegName = AddTextBox(pnl, ref y);
        _txtRegName.PlaceholderText = "Your full name";

        AddFormLabel(pnl, "Email", ref y);
        _txtRegEmail = AddTextBox(pnl, ref y);
        _txtRegEmail.PlaceholderText = "you@example.com";

        AddFormLabel(pnl, "Username  (3+ characters)", ref y);
        _txtRegUsername = AddTextBox(pnl, ref y);
        _txtRegUsername.PlaceholderText = "Choose a unique username";

        AddFormLabel(pnl, "Password  (6+ characters)", ref y);
        _txtRegPass = AddTextBox(pnl, ref y, isPassword: true);
        _txtRegPass.PlaceholderText = "Create a password";

        AddFormLabel(pnl, "Confirm Password", ref y);
        _txtRegPassConfirm = AddTextBox(pnl, ref y, isPassword: true);
        _txtRegPassConfirm.PlaceholderText = "Re-enter your password";

        AddFormLabel(pnl, "Fitness Goal", ref y);
        _cmbRegGoal = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(16, y),
            Size = new Size(388, 28),
            Font = new Font("Segoe UI", 9.5f),
            BackColor = Color.FromArgb(26, 30, 48),
            ForeColor = Color.FromArgb(226, 232, 240)
        };
        _cmbRegGoal.Items.AddRange(new object[] { "Lose Weight", "Build Muscle", "Stay Fit", "Boost Cardio" });
        _cmbRegGoal.SelectedIndex = 0;
        pnl.Controls.Add(_cmbRegGoal);
        y += 36;

        _lblRegError = new Label
        {
            Text = string.Empty,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(239, 68, 68),
            Location = new Point(16, y),
            Size = new Size(388, 20)
        };
        pnl.Controls.Add(_lblRegError);
        y += 24;

        _btnRegister = new Button
        {
            Text = "Create Account",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.Black,
            BackColor = Color.FromArgb(204, 255, 0),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(388, 44),
            Location = new Point(16, y),
            Cursor = Cursors.Hand
        };
        _btnRegister.FlatAppearance.BorderSize = 0;
        _btnRegister.Click += (s, e) => DoRegister();
        pnl.Controls.Add(_btnRegister);

        return pnl;
    }

    // ── Auth actions ──────────────────────────────────────────────────────────

    private void DoLogin()
    {
        _lblLoginError.Text = string.Empty;
        string id = _txtLoginId.Text.Trim();
        string pass = _txtLoginPass.Text;

        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(pass))
        {
            _lblLoginError.Text = "Please fill in both fields.";
            return;
        }

        _btnLogin.Enabled = false;
        _btnLogin.Text = "Logging in…";

        var (success, message, _) = _auth.LogIn(id, pass);
        if (!success)
        {
            _lblLoginError.Text = message;
            _btnLogin.Enabled = true;
            _btnLogin.Text = "Log In";
            return;
        }

        Hide();
        _onAuthenticated();
    }

    private void DoRegister()
    {
        _lblRegError.Text = string.Empty;

        string name = _txtRegName.Text.Trim();
        string email = _txtRegEmail.Text.Trim();
        string username = _txtRegUsername.Text.Trim();
        string pass = _txtRegPass.Text;
        string passConfirm = _txtRegPassConfirm.Text;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(pass))
        {
            _lblRegError.Text = "All fields are required.";
            return;
        }
        if (pass != passConfirm)
        {
            _lblRegError.Text = "Passwords do not match.";
            return;
        }

        _btnRegister.Enabled = false;
        _btnRegister.Text = "Creating…";

        string goalStr = _cmbRegGoal.SelectedIndex switch
        {
            0 => "LoseWeight",
            1 => "BuildMuscle",
            2 => "StayFit",
            3 => "BoostCardio",
            _ => "LoseWeight"
        };

        var (success, message, _) = _auth.SignUp(name, email, username, pass, goalStr, "Beginner");
        if (!success)
        {
            _lblRegError.Text = message;
            _btnRegister.Enabled = true;
            _btnRegister.Text = "Create Account";
            return;
        }

        Hide();
        _onAuthenticated();
    }

    // ── Tab switching ─────────────────────────────────────────────────────────

    private void SwitchTab(bool login)
    {
        _pnlLoginTab.Visible = login;
        _pnlRegisterTab.Visible = !login;

        _btnTabLogin.BackColor = login ? Color.FromArgb(204, 255, 0) : Color.FromArgb(17, 18, 32);
        _btnTabLogin.ForeColor = login ? Color.Black : Color.FromArgb(123, 126, 153);
        _btnTabRegister.BackColor = login ? Color.FromArgb(17, 18, 32) : Color.FromArgb(204, 255, 0);
        _btnTabRegister.ForeColor = login ? Color.FromArgb(123, 126, 153) : Color.Black;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Button CreateTabButton(string text, int x, bool active) => new()
    {
        Text = text,
        Font = new Font("Segoe UI", 10f, FontStyle.Bold),
        ForeColor = active ? Color.Black : Color.FromArgb(123, 126, 153),
        BackColor = active ? Color.FromArgb(204, 255, 0) : Color.FromArgb(17, 18, 32),
        FlatStyle = FlatStyle.Flat,
        Size = new Size(210, 44),
        Location = new Point(x, 0),
        Cursor = Cursors.Hand,
        FlatAppearance = { BorderSize = 0 }
    };

    private static void AddFormLabel(Panel pnl, string text, ref int y)
    {
        pnl.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(16, y),
            AutoSize = true
        });
        y += 20;
    }

    private static TextBox AddTextBox(Panel pnl, ref int y, bool isPassword = false)
    {
        var txt = new TextBox
        {
            Font = new Font("Segoe UI", 9.5f),
            BackColor = Color.FromArgb(26, 30, 48),
            ForeColor = Color.FromArgb(226, 232, 240),
            BorderStyle = BorderStyle.FixedSingle,
            Location = new Point(16, y),
            Size = new Size(388, 28)
        };
        if (isPassword) txt.PasswordChar = '●';
        pnl.Controls.Add(txt);
        y += 38;
        return txt;
    }

    private static void PanelBorderPaint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel p) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(36, 38, 64), 1);
        e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
    }

    private void DragForm_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ReleaseCapture();
}
