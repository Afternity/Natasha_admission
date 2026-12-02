using System.Windows;

namespace SportApp;

public partial class App : Application
{
    internal static bool IsDemoMode { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        IsDemoMode = e.Args.Contains("--demo", StringComparer.OrdinalIgnoreCase);
        base.OnStartup(e);
    }
}
