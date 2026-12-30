using System.Text.Json;
using DarsUnlocker.Models;

namespace DarsUnlocker.Services;

public sealed class SettingsService
{
    private readonly string _directory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DarsUnlocker");
    private string SettingsPath => Path.Combine(_directory, "tools.json");

    public List<ToolEntry> Load()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return Defaults();
            return JsonSerializer.Deserialize<List<ToolEntry>>(File.ReadAllText(SettingsPath)) ?? Defaults();
        }
        catch
        {
            return Defaults();
        }
    }

    public void Save(IEnumerable<ToolEntry> tools)
    {
        Directory.CreateDirectory(_directory);
        var json = JsonSerializer.Serialize(tools, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SettingsPath, json);
    }

    private static List<ToolEntry> Defaults() =>
    [
        new() { DisplayName = "UnlockTool" },
        new() { DisplayName = "TSM PRO" },
        new() { DisplayName = "DFT PRO" },
        new() { DisplayName = "ADB", ExecutablePath = "adb.exe" },
        new() { DisplayName = "Fastboot", ExecutablePath = "fastboot.exe" }
    ];
}
