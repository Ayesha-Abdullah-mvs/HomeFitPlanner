namespace HomeFitPlanner.UI;

static class Program
{
    /// <summary>
    /// Application entry point.
    /// Shows the Login / Register screen first.
    /// MainForm only opens after successful authentication.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}
