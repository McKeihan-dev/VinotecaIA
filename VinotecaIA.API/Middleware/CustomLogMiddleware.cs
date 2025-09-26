using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace VinotecaIA.API.Middleware
{
    public class CustomLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public CustomLogMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // El middleware no hace nada en cada request, solo permite acceso a la configuración
            await _next(context);
        }

        public static void Log(IConfiguration configuration, string logType, string className, string methodName, Exception ex)
        {
            var logDirectory = configuration["CustomLog:LogDirectory"] ?? "Logs";
            var logFilePrefix = configuration["CustomLog:LogFilePrefix"] ?? "VinotecaIA_";
            var logFileExtension = configuration["CustomLog:LogFileExtension"] ?? ".log";
            var logFormat = configuration["CustomLog:LogFormat"] ?? "{type} :: {class} :: {method} :: {message}";

            if (!Directory.Exists(logDirectory))
                Directory.CreateDirectory(logDirectory);

            string fileName = $"{logFilePrefix}{DateTime.Now:yyyyMMdd}{logFileExtension}";
            string logPath = Path.Combine(logDirectory, fileName);

            string logMessage = logFormat
                .Replace("{type}", logType.ToUpper())
                .Replace("{class}", className.ToUpper())
                .Replace("{method}", methodName.ToUpper())
                .Replace("{message}", ex.ToString());

            File.AppendAllText(logPath, logMessage + Environment.NewLine);
        }
    }
}