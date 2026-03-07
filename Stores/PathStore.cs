using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace FolderManager.Stores;

/// <summary>
/// Handles saving and loading selected folder paths from paths.json.
/// Uses environment variables to persist portably across different PCs.
/// </summary>
public static class PathStore
{
    private static readonly string FilePath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "paths.json");

    public static List<string> Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                var defaults = GetDefaultPaths();
                Save(defaults);
                return Expand(defaults);
            }
            
            var json = File.ReadAllText(FilePath);
            var rawList = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            return Expand(rawList);
        }
        catch
        {
            return Expand(GetDefaultPaths());
        }
    }

    public static void Save(IEnumerable<string> paths)
    {
        // Load existing paths first to merge (so we don't overwrite manual additions)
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

        // Merge incoming paths with existing ones (expanding first to ensure distinct checking works properly)
        var newExpanded = Expand(paths);
        var existingExpanded = Expand(existing);
        
        var combined = existingExpanded.Concat(newExpanded)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // Use the smart encoder we built in AppsStore
        var encoded = AppsStore.Encode(combined);
        var json = JsonSerializer.Serialize(encoded, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }
    
    /// <summary>
    /// Seeds common folders if no JSON exists.
    /// </summary>
    private static List<string> GetDefaultPaths()
    {
        return new List<string> 
        {
            @"%USERPROFILE%\Documents",
            @"%USERPROFILE%\Desktop",
            @"%USERPROFILE%\Downloads"
        };
    }

    private static List<string> Expand(IEnumerable<string> paths)
    {
        return AppsStore.Expand(paths);
    }
}
