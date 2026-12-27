using System;
using System.Collections.Generic;
using System.Text;

namespace IotDeviceMonitor;

public interface ILogger
{
    void Log(string message);
}

// The whole application writes to one log file.
public sealed class FileLogger : ILogger
{
    private static readonly FileLogger instance = new();
    private const string FilePath = "activity.txt";
    private FileLogger() { }
    public static FileLogger Instance => instance;

    public void Log(string message)
    {
        try
        {
            File.AppendAllText(FilePath,$"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging problem must not crash the program.
            Console.WriteLine($"Warning: could not write to the log. {ex.Message}");
        }
    }
}