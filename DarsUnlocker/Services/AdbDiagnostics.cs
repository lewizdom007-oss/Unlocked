using System.Diagnostics;

namespace DarsUnlocker.Services;

public static class AdbDiagnostics
{
    public static async Task<string> GetDevicesAsync(string adbPath, CancellationToken cancellationToken = default)
    {
        var path = string.IsNullOrWhiteSpace(adbPath) ? "adb.exe" : adbPath.Trim().Trim('"');
        var start = new ProcessStartInfo
        {
            FileName = path,
            Arguments = "devices -l",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = start };
        process.Start();
        var stdoutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderrTask = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        var stdout = await stdoutTask;
        var stderr = await stderrTask;
        return $"ADB exit code: {process.ExitCode}{Environment.NewLine}{stdout}{(string.IsNullOrWhiteSpace(stderr) ? "" : Environment.NewLine + stderr)}";
    }
}
