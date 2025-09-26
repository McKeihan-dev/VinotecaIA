using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace VinotecaIA.Shared.Helpers
{
    public static class LogHelper
    {
        private static string? _logDirectory;
        private static IConfiguration? _configuration;

        public static void Configure(IConfiguration configuration)
        {
            _configuration = configuration;
            _logDirectory = _configuration["Logging:LogDirectory"] ?? "Logs";
        }

        public static void Log(string logType, string className, string methodName, Exception ex)
        {
            if (_logDirectory == null)
            {
                // Default if not configured
                _logDirectory = "Logs";
            }

            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }

            string fileName = $"{_configuration["Logging:LogFilePrefix"]}{DateTime.Now:yyyyMMdd}{_configuration["Logging:LogFileExtension"]}";
            string logPath = Path.Combine(_logDirectory, fileName);

            var logMessage = $"{_configuration["Logging:LogFormat"]}";
            logMessage = logMessage.Replace("{type}", logType.ToUpper());
            logMessage = logMessage.Replace("{class}", className.ToUpper());
            logMessage = logMessage.Replace("{method}", methodName.ToUpper());
            logMessage = logMessage.Replace("{message}", ex.ToString());
            logMessage += "\n";

            File.AppendAllText(logPath, logMessage);
        }
    }
}