using System;
using System.IO;

namespace GenericScraperWinForms
{
    public interface ILogger
    {
        void Info(string msg);
        void Warn(string msg);
        void Error(string msg);
    }

    public sealed class FileLogger : ILogger
    {
        private readonly string _logFile;

        public FileLogger(string logsDir)
        {
            Directory.CreateDirectory(logsDir);
            _logFile = Path.Combine(logsDir, $"log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        }

        public void Info(string msg) => Write("INFO", msg);
        public void Warn(string msg) => Write("WARN", msg);
        public void Error(string msg) => Write("ERROR", msg);

        private void Write(string level, string msg)
        {
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {msg}";
            File.AppendAllText(_logFile, line + Environment.NewLine);
        }
    }
}