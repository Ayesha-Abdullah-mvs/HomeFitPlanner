namespace HomeFitPlanner.UI;

static class Program
{
    /// <summary>
    /// Entry point. Runs a login→main→login cycle using a custom ApplicationContext
    /// so the app never exits until the user explicitly closes the LoginForm.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AppContext());
    }
}

/// <summary>
/// Manages the login ↔ main form lifecycle.
/// LoginForm is kept alive as the root form for the entire session.
/// When the user authenticates, it hides and shows MainForm.
/// When the user signs out, MainForm closes and LoginForm shows again.
/// The app only exits when LoginForm itself is closed (✕ button).
/// </summary>
internal class AppContext : ApplicationContext
{
    private readonly LoginForm _loginForm;

    public AppContext()
    {
        _loginForm = new LoginForm(OnAuthenticated);
        MainForm = _loginForm;
        _loginForm.Show();
    }

    private void OnAuthenticated()
    {
        // Hide login, open main app
        _loginForm.Hide();

        var mainForm = new MainForm(OnSignedOut);
        mainForm.Show();
    }

    private void OnSignedOut()
    {
        // Reset login form fields and show it again
        _loginForm.ResetAndShow();
    }
}
