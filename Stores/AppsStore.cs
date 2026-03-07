using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace FolderManager.Stores;

/// <summary>
/// Handles saving and loading app executable paths from apps.json.
/// Uses environment variables to persist paths portably across different PCs.
/// </summary>
public static class AppsStore
{
    private static readonly string FilePath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "apps.json");

    public static List<string> Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                var defaults = GetDefaultApps();
                Save(defaults);
                return Expand(defaults);
            }
            
            var json = File.ReadAllText(FilePath);
            var rawList = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            
            // If the file was empty or corrupted, fall back to seeds
            if (rawList.Count == 0)
            {
                var defaults = GetDefaultApps();
                Save(defaults);
                return Expand(defaults);
            }

            return Expand(rawList);
        }
        catch
        {
            return Expand(GetDefaultApps());
        }
    }

    public static void Save(IEnumerable<string> apps)
    {
        var existing = new List<string>();
        if (File.Exists(FilePath))
        {
            try
            {
                var jsonExisting = File.ReadAllText(FilePath);
                var rawExisting = JsonSerializer.Deserialize<List<string>>(jsonExisting);
                if (rawExisting != null) existing = rawExisting;
            }
            catch { }
        }

        var newExpanded = Expand(apps);
        var existingExpanded = Expand(existing);

        var combined = existingExpanded.Concat(newExpanded)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var encoded = Encode(combined);
        var json = JsonSerializer.Serialize(encoded, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    /// <summary>
    /// Seeds the JSON with standard apps found on the current PC layout.
    /// Saved as portable ENV vars.
    /// </summary>
    private static List<string> GetDefaultApps()
    {
        var apps = new List<string>();
        
        string[] candidates = {
            @"%LOCALAPPDATA%\Programs\Antigravity\Antigravity.exe",
            @"%LOCALAPPDATA%\Programs\Windsurf\Windsurf.exe",
            @"%LOCALAPPDATA%\Programs\Microsoft VS Code\Code.exe",
            @"%PROGRAMFILES%\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe",
            @"%PROGRAMFILES%\Microsoft Visual Studio\2022\Professional\Common7\IDE\devenv.exe",
            @"%PROGRAMFILES%\Microsoft Visual Studio\2022\Enterprise\Common7\IDE\devenv.exe",
            // The user had Visual Studio\18\ - keeping it as a candidate just in case
            @"%PROGRAMFILES%\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.exe", 
            @"notepad.exe"
        };

        foreach (var c in candidates)
        {
            var expanded = Environment.ExpandEnvironmentVariables(c);
            if (File.Exists(expanded) || c == @"notepad.exe")
            {
                // Add the unexpanded portable pattern (%LOCALAPPDATA%\...) so it saves portably
                apps.Add(c);
            }
        }
        
        if (apps.Count == 0) apps.Add("notepad.exe");
        
        return apps.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static List<string> Expand(IEnumerable<string> paths)
    {
        return paths.Select(Environment.ExpandEnvironmentVariables).ToList();
    }

    public static List<string> Encode(IEnumerable<string> paths)
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

        var encodedList = new List<string>();
        foreach (var p in paths)
        {
            var path = p;
            
            // Note: Replace in order of longest generic path first to prevent %USERPROFILE% shadowing %LOCALAPPDATA%
            if (path.StartsWith(localAppData, StringComparison.OrdinalIgnoreCase))
                path = @"%LOCALAPPDATA%" + path.Substring(localAppData.Length);
            else if (path.StartsWith(appData, StringComparison.OrdinalIgnoreCase))
                path = @"%APPDATA%" + path.Substring(appData.Length);
            else if (path.StartsWith(userProfile, StringComparison.OrdinalIgnoreCase))
                path = @"%USERPROFILE%" + path.Substring(userProfile.Length);
            else if (path.StartsWith(programFilesX86, StringComparison.OrdinalIgnoreCase))
                path = @"%PROGRAMFILES(X86)%" + path.Substring(programFilesX86.Length);
            else if (path.StartsWith(programFiles, StringComparison.OrdinalIgnoreCase))
                path = @"%PROGRAMFILES%" + path.Substring(programFiles.Length);
            
            encodedList.Add(path);
        }
        return encodedList;
    }
}
