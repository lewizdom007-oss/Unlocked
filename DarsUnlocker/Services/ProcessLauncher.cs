using System.Diagnostics;
using DarsUnlocker.Models;

namespace DarsUnlocker.Services;

public static class ProcessLauncher
{
    public static Process? Start(ToolEntry tool)
    {
        if (string.IsNullOrWhiteSpace(tool.ExecutablePath))
            throw new InvalidOperationException($"Path untuk {tool.DisplayName} belum diatur.");

        var path = tool.ExecutablePath.Trim().Trim('"');
        string fileName;
        string workingDirectory;

        if (Path.IsPathRooted(path))
        {
            fileName = Path.GetFullPath(path);
            if (!File.Exists(fileName))
                throw new FileNotFoundException("File executable tidak ditemukan.", fileName);
            workingDirectory = Path.GetDirectoryName(fileName)!;
        }
        else
        {
            fileName = path;
            workingDirectory = Environment.CurrentDirectory;
        }

        return Process.Start(new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = tool.Arguments ?? "",
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = false
        });
    }
}
