using System.Diagnostics;
using System.Windows;
using Microsoft.Win32;

namespace StreakGunzLauncher;

public partial class MainWindow : Window
{
    private string? _gameExe;
    private const string WebsiteUrl = "https://www.streakgunz.com"; // Confirm before production.
    private const string DiscordUrl = ""; // Insert the official invite URL.

    public MainWindow()
    {
        InitializeComponent();
        _gameExe = LoadSavedGamePath();
    }

    private static string? LoadSavedGamePath()
    {
        try { return System.IO.File.Exists("launcher.config") ? System.IO.File.ReadAllText("launcher.config").Trim() : null; }
        catch { return null; }
    }

    private void SaveGamePath(string path)
    {
        _gameExe = path;
        System.IO.File.WriteAllText("launcher.config", path);
    }

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_gameExe) || !System.IO.File.Exists(_gameExe))
        {
            MessageBox.Show("Select your GunZ.exe file first in OPTIONS.", "STREAK GUNZ", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            if (Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(_gameExe)).Length > 0)
            {
                MessageBox.Show("GunZ is already running.", "STREAK GUNZ"); return;
            }
            Process.Start(new ProcessStartInfo { FileName = _gameExe, Arguments = "/fromlauncher", WorkingDirectory = System.IO.Path.GetDirectoryName(_gameExe)!, UseShellExecute = true });
        }
        catch (Exception ex) { MessageBox.Show($"Could not start GunZ:\n{ex.Message}", "STREAK GUNZ", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Options_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = "Select GunZ.exe", Filter = "GunZ executable|Gunz.exe|Executable files|*.exe" };
        if (dialog.ShowDialog() == true) { SaveGamePath(dialog.FileName); MessageBox.Show("Game path saved.", "STREAK GUNZ"); }
    }
    private void Website_Click(object sender, RoutedEventArgs e) => OpenUrl(WebsiteUrl);
    private void Discord_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(DiscordUrl)) MessageBox.Show("Add the official STREAK GUNZ Discord invite URL in MainWindow.xaml.cs.", "STREAK GUNZ");
        else OpenUrl(DiscordUrl);
    }
    private static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Could not open link"); }
    }
    private void Home_Click(object sender, RoutedEventArgs e) { }
    private void Language_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Language selector will be added in the next development stage.", "STREAK GUNZ");
    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
