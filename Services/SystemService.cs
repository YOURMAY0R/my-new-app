using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Timers;

public interface ISystemService
{
    /// <summary>
    /// Restarts the application.
    /// </summary>
    void Restart();

    event EventHandler<string> TimeUpdated;
    void Start();
    void Stop();
}

public class SystemService : ISystemService
{
    private readonly Timer _timer;

    public event EventHandler<string> TimeUpdated;

    public SystemService()
    {
        _timer = new Timer(1000); // 1-second updates
        _timer.Elapsed += (s, e) =>
        {
            var formatted = DateTime.Now.ToString("MMMM dd, yyyy hh:mm:ss tt");
            TimeUpdated?.Invoke(this, formatted);
        };
    }

    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();

    public void Restart()
    {
        try
        {
            string exePath;

            // Check if running as a compiled exe
            if (AppDomain.CurrentDomain.FriendlyName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                exePath = Assembly.GetEntryAssembly().Location;

                // Start new instance of the compiled exe
                Process.Start(new ProcessStartInfo
                {
                    FileName = exePath,
                    UseShellExecute = true
                });
            }
            else
            {
                // Debug/Visual Studio mode: run DLL without showing console
                string dllPath = Assembly.GetEntryAssembly().Location;

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = $"\"{dllPath}\"",
                    UseShellExecute = false,    // must be false to redirect output
                    CreateNoWindow = true,      // hides the console window
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                Process.Start(startInfo);
            }

            // Shutdown current application cleanly
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to restart application: {ex.Message}", "Restart Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
