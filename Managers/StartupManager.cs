using System;
using System.IO;
using Microsoft.Win32;

namespace FolderManager.Managers;

/// <summary>
/// Helper class for managing Windows Registry Run on Startup.
/// </summary>
public static class StartupManager
{
    private const string AppName = "FolderManagerSuite";
    private static readonly string ExePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FolderManager.exe");

    public static bool IsStartupEnabled()
    {
        try
        {
            using var rk = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false);
            if (rk != null)
            {
                var value = rk.GetValue(AppName) as string;
                return value != null && value.Equals(ExePath, StringComparison.OrdinalIgnoreCase);
            }
        }
        catch { }
        return false;
    }

    public static void SetStartup(bool enable)
    {
        try
        {
            using var rk = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
            if (rk != null)
            {
                if (enable)
                {
                    rk.SetValue(AppName, ExePath);
                }
                else
                {
                    rk.DeleteValue(AppName, false);
                }
            }
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show(
                $"Could not change startup settings: {ex.Message}",
                "Registry Error",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
        }
    }
}
