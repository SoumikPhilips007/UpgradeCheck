using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Upgrade;
using static System.Net.Mime.MediaTypeNames;

namespace InitialScreenshot
{
    internal class Program
    {
         // 👈 Required for clipboard access
        private static string reportFolder = SystemParameters.reportFolder;
        [STAThread]
        static void Main()
        {
            Directory.CreateDirectory($@"{reportFolder}\Veri 1\"); // Ensure the directory exists
            string savePath1 = $@"{reportFolder}\InstallationSuccessful.png";
            Directory.CreateDirectory($@"{reportFolder}\Veri 3\");
            string savePath2 = $@"{reportFolder}\Veri 3\IPConfig.png";
            SingleScreenshotCapture(savePath1);
            Thread.Sleep(5000);
            Process cmd = new Process();
            cmd.StartInfo.FileName = "cmd.exe";
            cmd.StartInfo.Arguments = "/k ipconfig"; // /k keeps the window open
            cmd.Start();

            Thread.Sleep(2000);
            SingleScreenshotCapture(savePath2);
            cmd.Close();
        }

        public static void SingleScreenshotCapture(string savePath)
        {
            try
            {
                // Simulate PrintScreen keypress (with delay between down & up)
                keybd_event(VK_SNAPSHOT, 0, 0, 0);
                Thread.Sleep(100); // Let the OS process the key
                keybd_event(VK_SNAPSHOT, 0, KEYEVENTF_KEYUP, 0);

                // Wait for the clipboard to populate
                Thread.Sleep(1500);

                if (Clipboard.ContainsImage())
                {
                    System.Drawing.Image screenshot = Clipboard.GetImage();

                    string directory = Path.GetDirectoryName(savePath);
                    if (!Directory.Exists(directory))
                        Directory.CreateDirectory(directory);

                    screenshot.Save(savePath, ImageFormat.Png);
                    Console.WriteLine($"✔ Screenshot saved: {savePath}");
                }
                else
                {
                    Console.WriteLine("✖ Clipboard does not contain an image. Try manually pressing PrtSc first to test.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error: " + ex.Message);
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

        private const byte VK_SNAPSHOT = 0x2C;
        private const uint KEYEVENTF_KEYUP = 0x0002;
    }
}
