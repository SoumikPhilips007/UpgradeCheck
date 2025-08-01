using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Upgrade
{
    public class SystemParameters
    {
        public static string baseLocation = @"I:\UpgradeFiles\";
        public static string iniFilePath = $@"{baseLocation}\Config\UpgradeValues.ini";
        public static string iniFilePathForReport = $@"{baseLocation}\Config\ReportValues.ini";
        public static string iniLogFilePath = $@"{baseLocation}\Logs\INICreationLogs.txt";
        public static string folderCsvPath = $@"{baseLocation}\\FolderComparison.csv";
        public static string fileCsvPath = $@"{baseLocation}\FileComparison.csv";
        public static string comparisonReportPath = $@"{baseLocation}\\Logs\\ComparisonReport.html";
        public static string consolidatedFileReportPath = $@"{baseLocation}\\Logs\\ComparisonReportFiles.html";
        public static string consolidatedFolderReportPath = $@"{baseLocation}\\Logs\\ComparisonReportFolder.html";
        public static string iPReportPath = $@"{reportFolder}\IPReport.xml";
        public static string logPath = $@"{baseLocation}\\Logs\\ComparisonLog.txt";
        public static string versionCheckHTML = $@"I:\software_version\versions.txt";
        public static string versionReportPath = $@"{baseLocation}\\Logs\\VersionReport.html";
        public static string reportFolder = $@"{baseLocation}\Report\";
        public static string baseConfigurationPath = $@"D:\Configuration\configuration";
        public static string installLogFilePath = $@"{baseLocation}\Logs\install.log";
        public static string installationReportPathForTimeCalculation = $@"I:\log\install.log";
        public static string versionCheckTxtLocation = $@"I:\software_version\versions.txt";
        public static string configPath = $@"{baseLocation}\Config\";
    }
}
