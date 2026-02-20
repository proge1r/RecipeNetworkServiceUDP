using System;
using System.IO;

namespace RecipeServer.Services
{
    public static class Logger
    {
        private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "server_log.txt");

        public static void Log(string message)
        {
            string? directory = Path.GetDirectoryName(LogPath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            File.AppendAllText(LogPath, logEntry + Environment.NewLine);

            System.Diagnostics.Debug.WriteLine(logEntry);
        }
    }
}