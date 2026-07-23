using System;
using System.IO;

namespace SamsungSmsReader
{
    public class Logger
    {
        private readonly string _path;

        public Logger(string filePath)
        {
            _path = filePath;
            
            // Clear previous log file
            if (File.Exists(_path))
                File.Delete(_path);
        }

        public void WriteLine(string msg)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string logLine = $"[{timestamp}] {msg}";

            // Write to console
            Console.WriteLine(msg);

            // Write to file
            try
            {
                File.AppendAllText(_path, logLine + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write to log: {ex.Message}");
            }
        }
    }
}
