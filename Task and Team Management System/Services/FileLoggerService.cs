using System.Text.Json;

namespace Task_and_Team_Management_System.Services
{
    public class FileLoggerService : IFileLoggerService
    {
        private readonly string _logDirectory;
        private readonly object _lockObject = new object();

        public FileLoggerService(IConfiguration configuration)
        {
            _logDirectory = configuration["Logging:FileLogger:Directory"] ?? "Logs";
            Directory.CreateDirectory(_logDirectory);
        }

        public async Task LogInformationAsync(string message, object? data = null)
        {
            await WriteLogAsync("INFO", message, null, data);
        }

        public async Task LogWarningAsync(string message, object? data = null)
        {
            await WriteLogAsync("WARN", message, null, data);
        }

        public async Task LogErrorAsync(string message, Exception? exception = null, object? data = null)
        {
            await WriteLogAsync("ERROR", message, exception, data);
        }

        public async Task LogDebugAsync(string message, object? data = null)
        {
            await WriteLogAsync("DEBUG", message, null, data);
        }

        private async Task WriteLogAsync(string level, string message, Exception? exception = null, object? data = null)
        {
            var logEntry = new
            {
                Timestamp = DateTime.UtcNow,
                Level = level,
                Message = message,
                Exception = exception?.ToString(),
                Data = data,
                MachineName = Environment.MachineName,
                ThreadId = Environment.CurrentManagedThreadId
            };

            var logFileName = Path.Combine(_logDirectory, $"log_{DateTime.UtcNow:yyyy-MM-dd}.json");
            var logJson = JsonSerializer.Serialize(logEntry, new JsonSerializerOptions { WriteIndented = true });

            try
            {
                lock (_lockObject)
                {
                    File.AppendAllTextAsync(logFileName, logJson + Environment.NewLine).Wait();
                }
            }
            catch
            {
                // Fallback to console if file logging fails
                Console.WriteLine($"[{level}] {message}");
            }
        }
    }
}
