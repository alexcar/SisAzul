namespace SisAzul.Infrastructure.Singletons;

public sealed class LoggerSingleton
{
    private static readonly Lazy<LoggerSingleton> _instance
        = new(() => new LoggerSingleton(), isThreadSafe: true);

    public static LoggerSingleton Instance => _instance.Value;

    private readonly object _lock = new();
    private readonly string _logFilePath;

    private LoggerSingleton()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "logs");
        
        Directory.CreateDirectory(folder);
        _logFilePath = Path.Combine(folder, $"sisazul-{DateTime.UtcNow:yyyyMMdd}.log");
    }

    public void LogInfo(string message) => Log("INFO", message);
    public void LogError(string message, Exception? ex = null) => 
        Log("ERROR", $"{message}{(ex is null ? "" : $" | {ex}")}");

    private void Log(string level, string message)
    {
        var line = $"{DateTime.UtcNow:O} [{level}] {message}";
        
        lock (_lock)
        {
            File.AppendAllLines(_logFilePath, new[] { line });
        }
    }
}
