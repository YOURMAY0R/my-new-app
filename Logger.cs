using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp
{
    class Logger
    {
        private readonly string logDirectory;

        public Logger()
        {
            // Determine the %LOCALAPPDATA% directory for the current user
            string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            // Use the namespace (YourApp) as the folder name
            logDirectory = Path.Combine(localAppDataPath, "AdminClient", "Logs");

            // Ensure the Logs directory exists
            Directory.CreateDirectory(logDirectory);
        }

        private string GetLogFilePath()
        {
            // Generate the daily log file name
            string date = DateTime.Now.ToString("yyyyMMdd");
            return Path.Combine(logDirectory, $"{date}-error-logs.log");
        }
        public void Log(object logData, bool isError = false, string stackTrace = null)
        {
            try
            {
                // Get the current log file path
                string logFilePath = GetLogFilePath();

                // Start building the log entry with timestamp
                string logEntry = "";

                // If it's an error, first add "Error Encountered."
                if (isError)
                {
                    logEntry += $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Error Encountered.{Environment.NewLine}";
                }

                // If logData is a string, add it with timestamp for each line
                if (logData is string logString)
                {
                    // Split logData into lines and add timestamp to each
                    logEntry += string.Join(Environment.NewLine, logString
                        .Split(new[] { Environment.NewLine }, StringSplitOptions.None)
                        .Select(line => $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {line}"));
                }
                else
                {
                    // For objects, log each property on a new line with timestamp
                    var logDetails = string.Join(Environment.NewLine, logData.GetType()
                        .GetProperties()
                        .Select(p => $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {p.Name}: {p.GetValue(logData)}"));
                    logEntry += logDetails;
                }

                // If a stack trace is provided, format it properly with timestamp before each line
                if (!string.IsNullOrEmpty(stackTrace))
                {
                    // Add the "Stack Trace:" line with timestamp
                    logEntry += $"{Environment.NewLine}{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Stack Trace:";

                    // Split stack trace into individual lines and add timestamp before each line
                    string formattedStackTrace = string.Join(Environment.NewLine, stackTrace
                        .Split(new[] { Environment.NewLine }, StringSplitOptions.None)
                        .Select(line => $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {line}"));

                    logEntry += $"{Environment.NewLine}{formattedStackTrace}{Environment.NewLine}";
                }

                // Append the log entry to the file with extra space after each line
                File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to log file: {ex.Message}");
            }
        }
    }
}
