using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace GenerateValues
{
    internal class Program
    {
        static IManageINIFile iniFileManager = new ManageINIFile();
        static Comparison comp = new Comparison();
        static void Main(string[] args)
        {
            CreateUpgradeFolders();
            Helper.CopyInstallationLogFile();
            iniFileManager.CreateIniFileForUIChecks();
            iniFileManager.CreateIniFileForReport();
            comp.CompareFilesAndFolders();
            comp.IPCompare();
            //comp.CreateInstallationReport();
            //comp.CreateVersionTextReport();
        }
        static void CreateUpgradeFolders()
        {
            string basePath = @"I:\UpgradeFiles\";
            string[] folders = { "Config", "Report", "Log", "Logs" };

            try
            {
                foreach (string folder in folders)
                {
                    string fullPath = Path.Combine(basePath, folder);
                    if (!Directory.Exists(fullPath))
                    {
                        Directory.CreateDirectory(fullPath);
                        Console.WriteLine("Created: " + fullPath);
                    }
                    else
                    {
                        Console.WriteLine("Already exists: " + fullPath);
                    }
                }

                Console.WriteLine("All folders processed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
