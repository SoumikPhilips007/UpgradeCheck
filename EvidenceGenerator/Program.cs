using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Upgrade;

namespace EvidenceGenerator
{
    internal class Program
    {
        private static string reportFolder = SystemParameters.reportFolder;
        static void Main()
        {
            List<string> reportFiles = FindAllUIReportFiles(reportFolder);
            string xmlPath = reportFiles[0];
            var evidenceDictionary = GetEvidenceDictionary(xmlPath);
            CreateEvidence(evidenceDictionary);
        }
        static void CreateEvidence(Dictionary<string, List<string>> dict)
        {
            foreach (var kvp in dict)
            {
                string section = kvp.Key;
                string folderPath1 = $@"{reportFolder}\Veri 3\" + section;
                string folderPath2 = $@"{reportFolder}\Veri 5\" + section;
                Directory.CreateDirectory(folderPath1);
                Directory.CreateDirectory(folderPath2);
                var files = kvp.Value;
                foreach (var file in files)
                {
                    if (File.Exists(file))
                    {
                        File.Copy(file, Path.Combine(folderPath1, Path.GetFileName(file)), true);
                        File.Copy(file, Path.Combine(folderPath2, Path.GetFileName(file)), true);
                    }
                }
            }
        }
        static Dictionary<string, List<string>> GetEvidenceDictionary(string xmlPath)
        {
            var result = new Dictionary<string, List<string>>();

            if (!File.Exists(xmlPath))
            {
                Console.WriteLine("File not found.");
                return result;
            }

            XDocument doc = XDocument.Load(xmlPath);

            var testSections = doc.Descendants("TestSection");

            foreach (var section in testSections)
            {
                var name = section.Element("Name")?.Value?.Trim();
                if (string.IsNullOrEmpty(name))
                    continue;

                var evidencePaths = new List<string>();

                // Get <Evidence><string>...</string></Evidence>
                evidencePaths.AddRange(section.Descendants("Evidence")
                                              .Descendants("string")
                                              .Select(e => e.Value.Trim()));

                // Get all <EvidenceInfo> from within this section
                evidencePaths.AddRange(section.Descendants("EvidenceInfo")
                                              .Select(e => e.Value.Trim()));

                // Add to dictionary
                if (!result.ContainsKey(name))
                    result[name] = new List<string>();

                result[name].AddRange(evidencePaths);
            }

            // Optional: remove duplicates
            foreach (var key in result.Keys.ToList())
                result[key] = result[key].Distinct().ToList();

            return result;
        }
        public static List<string> FindAllUIReportFiles(string directoryPath)
        {
            string filePrefix = "TestReport_IAP_UWF";
            string fileSuffix = "SIV.xml";

            try
            {
                string[] allFiles = Directory.GetFiles(directoryPath);

                List<string> reportPaths = allFiles
                    .Where(file =>
                    {
                        string fileName = Path.GetFileName(file);
                        return fileName.StartsWith(filePrefix) && fileName.EndsWith(fileSuffix);
                    })
                    .ToList();

                if (reportPaths.Count > 0)
                {
                    foreach (var file in reportPaths)
                    {
                        Console.WriteLine("Found file: " + file);
                    }

                    return reportPaths;
                }
                else
                {
                    Console.WriteLine($"No files found starting with '{filePrefix}' and ending with '{fileSuffix}'");
                    return new List<string>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
                return new List<string>();
            }
        }
    }
}
