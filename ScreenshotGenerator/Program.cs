using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Upgrade;
using static System.Net.Mime.MediaTypeNames;
using Image = System.Drawing.Image;

namespace ScreenshotGenerator
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            List<string> paths = GetAvailableConfigurations(SystemParameters.baseConfigurationPath, @"G:\");
            string outputDirectory = $@"{SystemParameters.reportFolder}\Veri 3\ConigScreenshots";
            string outputLogs = $@"{SystemParameters.reportFolder}\Veri 3\ConigScreenshots\ConfigLogs.txt";
            string loggingData = "";
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }
            if (!File.Exists(outputLogs))
            {
                File.Create(outputLogs).Close();
            }
            foreach (string path in paths)
            {
                if (!File.Exists(path) && !Directory.Exists(path))
                {
                    Console.WriteLine("Invalid path: " + path);
                    loggingData += $"Invalid path: {path}\n";
                    continue;
                }
                try
                {
                    if (File.Exists(path))
                    {
                        // Highlight the file in Explorer
                        Process.Start("explorer.exe", $"/select,\"{path}\"");
                    }
                    else if (Directory.Exists(path))
                    {
                        // Open the folder
                        Process.Start("explorer.exe", $"\"{path}\"");
                    }
                    else
                    {
                        File.AppendAllText(outputLogs, $"Invalid path: {path}\n");
                    }

                    // Wait for File Explorer to load
                    Thread.Sleep(3000);

                    // Simulate PrtSc
                    keybd_event(VK_SNAPSHOT, 0, 0, 0);
                    keybd_event(VK_SNAPSHOT, 0, KEYEVENTF_KEYUP, 0);

                    // Wait for image to reach clipboard
                    Thread.Sleep(1000);

                    if (Clipboard.ContainsImage())
                    {
                        Image screenshot = Clipboard.GetImage();

                        if (!Directory.Exists(outputDirectory))
                            Directory.CreateDirectory(outputDirectory);

                        string name = Path.GetFileName(path).Replace(".", "_").Replace(" ", "_");
                        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
                        string outputPath = Path.Combine(outputDirectory, $"{name}_{timestamp}.png");

                        screenshot.Save(outputPath, ImageFormat.Png);
                        Console.WriteLine($"✔ Screenshot saved: {outputPath}");
                    }
                    else
                    {
                        Console.WriteLine("✖ Clipboard does not contain image.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                }

                // Small delay before next
                Thread.Sleep(1000);

            }
            File.AppendAllText(outputLogs, loggingData);
        }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

        private const byte VK_SNAPSHOT = 0x2C;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        public static List<string> GetAvailableConfigurations(string path1, string path2)
        {
            List<string> configList = new List<string>
            {
            // R5 Specific Configuration 
                "hw_tuned.dat",
                "coil_tuned.dat",
                "patsup_tuned.dat",
                "patcom_tuned.dat",
                "persistent_magnetstate.dat",
                "mpghw_shim.dat",
                "smart",
                "protocol.xml",
                "PrintPresets",
                "multiprotocol.xml",
                "hcimagemodeprotocol.xml",
                "VolumePresets",
                "v_rtfmri_package_profile.xml",
                "v_ftrack_package_profile.xml",
                "v_pictureplus_package_profile.xml",
                "UserSpectroScripts.xml",
                "presets.xml",
                "release.key",
                "servicedb_version.ini",
                "sids.xml",
                "Pars.his",
                "stt_statistics.txt",
                "stt.mrd",
                "ContrastAgentRepository.xml",
                "contrastingredients.xml",
                "ContrastPresets.xml",
                "contrastsagents.xml",
                "systemstate.xml",
                "ArchiveNetworkSettings.xml",
                "monitoring",
                "p_xpe_monitorsettings.ini",
                "mpps.apf",
                "hospital_connection.txt",
                "fieldservicestate.xml",
                "p_evmm_infra_setupregistry.xml",
                "p_evmm_setupregistry.xml",

                // R12 specific extra Configuration
                "Protocols",
                "BatchPreset.xml",
                "Fmri.xml",
                "Pictureplus.xml",
                "MRPermeability.xml",
                "STT_MAGNET.txt",
                "Connectivity.xml",
                "fieldservicestate.xml",
                "p_cfg_scannerhwrepository.xml",
                "p_cfg_coilsrepository.xml"
            };

            HashSet<string> foundPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string root in new[] { path1, path2 })
            {
                if (!Directory.Exists(root)) continue;

                try
                {
                    foreach (string match in SafeSearch(root, configList))
                    {
                        foundPaths.Add(match);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Top-level error in '{root}': {ex.Message}");
                }
            }

            return foundPaths.ToList();
        }

        private static List<string> SafeSearch(string rootPath, List<string> targets)
        {
            List<string> foundItems = new List<string>();
            Queue<string> dirs = new Queue<string>();
            dirs.Enqueue(rootPath);

            bool sidsXmlRequested = targets.Any(t => t.Equals("sids.xml", StringComparison.OrdinalIgnoreCase));
            bool sidsXmlFoundInRoot = false;

            while (dirs.Count > 0)
            {
                string currentDir = dirs.Dequeue();

                // Search directories
                try
                {
                    foreach (var dir in Directory.GetDirectories(currentDir))
                    {
                        if (targets.Any(t => t.Equals(Path.GetFileName(dir), StringComparison.OrdinalIgnoreCase)))
                        {
                            foundItems.Add(dir);
                        }

                        dirs.Enqueue(dir);
                    }
                }
                catch { /* Skip inaccessible directory */ }

                // Search files
                try
                {
                    foreach (var file in Directory.GetFiles(currentDir))
                    {
                        string fileName = Path.GetFileName(file);
                        if (targets.Any(t => t.Equals(fileName, StringComparison.OrdinalIgnoreCase)))
                        {
                            foundItems.Add(file);

                            if (fileName.Equals("sids.xml", StringComparison.OrdinalIgnoreCase)
                                //&& rootPath.Equals(Path.GetPathRoot(file), StringComparison.OrdinalIgnoreCase)
                                    )
                            {
                                sidsXmlFoundInRoot = true;
                            }
                        }
                    }
                }
                catch { /* Skip inaccessible files */ }
            }

            // If sids.xml was requested and found in rootPath, check additional path
            if (sidsXmlRequested && sidsXmlFoundInRoot)
            {
                string extraPath = @"C:\Program Files (x86)\PMS\PSC\ServiceConfiguration\SIDS\sids.xml";
                string extraPath2 = $@"{SystemParameters.baseConfigurationPath}\psc\sids.xml";
                if (File.Exists(extraPath))
                {
                    foundItems.Add(extraPath);
                }
                if (File.Exists(extraPath2))
                {
                    foundItems.Add(extraPath2);
                }
            }

            return foundItems;
        }


        //private static List<string> SafeSearch(string rootPath, List<string> targets)
        //{
        //    List<string> foundItems = new List<string>();
        //    Queue<string> dirs = new Queue<string>();
        //    dirs.Enqueue(rootPath);

        //    while (dirs.Count > 0)
        //    {
        //        string currentDir = dirs.Dequeue();

        //        // Search directories
        //        try
        //        {
        //            foreach (var dir in Directory.GetDirectories(currentDir))
        //            {
        //                if (targets.Any(t => t.Equals(Path.GetFileName(dir), StringComparison.OrdinalIgnoreCase)))
        //                {
        //                    foundItems.Add(dir);
        //                }

        //                dirs.Enqueue(dir);
        //            }
        //        }
        //        catch { /* Skip inaccessible directory */ }

        //        // Search files
        //        try
        //        {
        //            foreach (var file in Directory.GetFiles(currentDir))
        //            {
        //                if (targets.Any(t => t.Equals(Path.GetFileName(file), StringComparison.OrdinalIgnoreCase)))
        //                {
        //                    foundItems.Add(file);
        //                }
        //            }
        //        }
        //        catch { /* Skip inaccessible files */ }
        //    }

        //    return foundItems;
        //}
    }
}
