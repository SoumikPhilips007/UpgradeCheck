using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Upgrade;

namespace GenerateValues
{
    internal class Helper
    {
        private static string iniLogPath = SystemParameters.iniLogFilePath;
        private static readonly object _logLock = new object();
        public static void CopyInstallationLogFile()
        {
            try
            {
                File.Copy(Upgrade.SystemParameters.installLogFilePath, $@"{Upgrade.SystemParameters.reportFolder}\install.log");
            }
            catch
            {
                Console.WriteLine("Error copying installation log file. Please check the file path.");
            }
        }
        public static void WriteLog(string logPath, string message)
        {
            const int maxRetries = 3;
            const int totalWaitTimeMs = 5000;
            int retryCount = 0;
            int delayPerRetry = totalWaitTimeMs / maxRetries;

            while (retryCount < maxRetries)
            {
                try
                {
                    lock (_logLock)
                    {
                        using (StreamWriter writer = new StreamWriter(logPath, true))
                        {
                            writer.WriteLine($"{DateTime.Now}: {message}");
                        }
                    }
                    break; // Success, exit the loop
                }
                catch (Exception ex)
                {
                    retryCount++;
                    if (retryCount >= maxRetries)
                    {
                        Console.WriteLine($"Logging failed after {maxRetries} attempts. Last error: {ex.Message}. For File {logPath}");
                    }
                    else
                    {
                        Thread.Sleep(delayPerRetry); // Wait before retrying
                    }
                }
            }
        }
        public static string GetConfigurationFolderLocation()
        {
            string filePath = @"FileComparison.csv";
            if (!File.Exists(filePath))
            {
                WriteLog(iniLogPath, $"File not found: {filePath}");
                return string.Empty;
            }
            string firstFile = ReadTwoColumnCsv(filePath)[1][0];
            WriteLog(iniLogPath, $"First file path: {firstFile}");
            string[] folders = firstFile.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            string final = "";
            foreach (string part in folders)
            {
                if (part != "configuration")
                {
                    final += part + "\\";
                }
                else
                {
                    break;
                }
            }
            return final + "configuration";
        }
        public static List<string[]> ReadTwoColumnCsv(string filePath)
        {
            var result = new List<string[]>();

            try
            {
                var lines = File.ReadLines(filePath).Skip(1);
                // Skip the header line
                foreach (var line in File.ReadLines(filePath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(',');

                    if (parts.Length >= 2)
                    {
                        result.Add(new[] { parts[0].Trim(), parts[1].Trim() });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading CSV: " + ex.Message);
            }

            return result;
        }
        public static string GetCurrentIpConfig()
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ipconfig",
                    Arguments = "/all",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
            return process.StandardOutput.ReadToEnd();
        }
        public static string GetValue(string text, string pattern)
        {
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : "Not Found";
        }
    }
}
