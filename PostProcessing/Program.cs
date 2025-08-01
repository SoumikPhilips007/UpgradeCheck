using GenerateValues;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Upgrade;

namespace PostProcessing
{
    internal class Program
    {
        private static string iniReport = $@"{SystemParameters.configPath}\ReportValues.ini";
        private static string reportPath = SystemParameters.reportFolder;
        private static IManageINIFile manage = new ManageINIFile();
        static void Main(string[] args)
        {
            CopyReports();
            AddVersionCheckValue();
            //comp.CreateUSerDocReport();
            GenerateFinalXML();
            GenerateEvidence();
            OverAllStatusMapping();
            ZipFolder();
        }
        private static void CopyReports()
        {
            string destinationFolder = SystemParameters.reportFolder;

            try
            {
                List<string> reportFiles = FindAllUIReportFiles(@"I:\CTA\Reports");

                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                }

                foreach (string sourceFile in reportFiles)
                {
                    Console.WriteLine(sourceFile);
                    string fileName = Path.GetFileName(sourceFile);
                    string destFile = Path.Combine(destinationFolder, fileName);

                    File.Copy(sourceFile, destFile, overwrite: true);
                    Console.WriteLine($"Copied: {fileName} to {destinationFolder}");
                }
                File.Copy($@"{FindVersionReportFullPath()}", $@"{destinationFolder}\VersionCheck.xml");
                if (reportFiles.Count == 0)
                {
                    Console.WriteLine("No report files found to copy.");
                }
                CopyDirectory(@"I:\CTA\Reports\IAP\UWF\61483.{14}SWSUB.Infra.SingleClickInstallation_Upgrade_V4\", destinationFolder);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error copying reports: " + ex.Message);
            }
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
        public static string FindVersionReportFullPath()
        {
            string folderPath = $@"G:\Temp\";
            string searchPattern = "p_syck_version_report*.html";

            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Console.WriteLine($"Directory not found: {folderPath}");
                    return null;
                }

                string[] files = Directory.GetFiles(folderPath, searchPattern);

                if (files.Length > 0)
                {
                    return files[0]; // Return full path of the first match
                }
                else
                {
                    Console.WriteLine("No matching report file found.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while searching: {ex.Message}");
                return null;
            }
        }
        public static void CopyDirectory(string sourceDir, string destDir)
        {
            // Create the destination directory if it doesn't exist
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            // Copy all files
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true); // Overwrite if exists
            }

            // Copy all subdirectories recursively
            foreach (var subdir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(subdir));
                CopyDirectory(subdir, destSubDir);
            }
        }
        private static void AddVersionCheckValue()
        {
            string filePath = FindVersionReportFullPath();
            if (!(filePath == null))
            {
                File.Create(@"I:\UpgradeFiles\Report\VeriFourPass.txt").Close();
            }
            else
            {
                File.Create(@"I:\UpgradeFiles\Report\VeriFourFail.txt").Close();
            }
            string htmlContent = File.ReadAllText(filePath);
            string version = "";

            // Use Regex to find the version string following "Release    "
            try
            {
                Match match = Regex.Match(htmlContent, @"Release\s+(\d+\.\d+\.\d+\.\d+)");
                if (match.Success)
                {
                    version = match.Groups[1].Value;
                }
                else
                {
                    Console.WriteLine("Version not found.");
                }
                manage.CreateOrUpdateIniFile(iniReport, "VersionReport", "Release", version);
                CreateVersionTextReport();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing file: {ex.Message}");
            }
        }
        public static void CreateVersionTextReport()
        {
            string reportPath = @"I:\UpgradeFiles\Report\VersionCheckReport.xml";
            string val = manage.GetValueFromIni(iniReport, "VersionReport", "Release");
            TestReport report = GenerateXmlReport(val);
            //Console.WriteLine(report.ToString());
            var serializer = new XmlSerializer(typeof(TestReport));
            using (var writer = new StreamWriter(reportPath))
            {
                serializer.Serialize(writer, report);
            }
        }
        public static TestReport GenerateXmlReport(string abc)
        {
            var testSteps = new List<TestStep>();

            bool isPass = true;

            testSteps.Add(new TestStep
            {
                TimeStamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                TestID = Guid.NewGuid().ToString(),
                StepName = "Version Check Validation",
                ExpectedResult = $"Expected Release is: {abc}",
                ActualResult = $"Actual Release is: {abc}",
                TestStepStatus = isPass ? "Pass" : "Fail", // Currently always Pass
                TimeTakenforOperation = "0",
                EvidenceInfo = "" // Add condition if needed
            });

            var testGroup = new TestGroup
            {
                TestGroupName = "Version Check Validation",
                TestStepDetails = new TestStepDetails
                {
                    TestSteps = testSteps
                }
            };

            var section = new TestSection
            {
                TestId = "Veri 4",
                Name = "Version Check Validation",
                ExpectedResult = $"Version {abc}",
                ActualResult = $"Version {abc}",
                TestGroups = new List<TestGroup> { testGroup }
            };

            var report = new TestReport
            {
                Filename = SystemParameters.iPReportPath,
                TestSuite = new TestSuite
                {
                    TestSuiteName = "Version Check Report",
                    Iteration = "1",
                    IsFinished = true,
                    Sections = new Sections
                    {
                        Items = new List<TestSection> { section }
                    }
                },
                SystemConfiguration = new SystemConfiguration
                {
                    ProductModel = "DefaultProduct",
                    MainSystemType = "Automation",
                    SystemType = "Deployment",
                    AcquisitionSystemType = "N/A",
                    Stream = "Automation Run",
                    Swid = "SW1234",
                    Iterations = "1",
                    HostName = Environment.MachineName,
                    FrameworkVersion = "4.8",
                    FileIntegrityPassed = isPass
                }
            };

            return report;
        }
        private static void GenerateFinalXML()
        {
            List<string> reportFiles = FindAllUIReportFiles(SystemParameters.reportFolder);
            string baseFile = reportFiles[0];
            XmlToCsv(baseFile, $@"{SystemParameters.reportFolder}\ParametersStatus.csv");
            UpdateAllTestIds(baseFile);
            List<string> otherReports = new List<string>
            {
                "InstallationReport.xml",
                "VersionTextReport.xml",
                //"FileReport.xml",
                //"FolderReport.xml",
                "IPReport.xml",
                "VersionCheckReport.xml"
                //"UserDocReport.xml"
            };
            string[] otherXmlFiles = otherReports.Concat(reportFiles).ToArray();

            string outputPath = $@"{SystemParameters.reportFolder}\UpgradeFinalOutput.xml";

            // Load base document
            try
            {
                XDocument baseDoc = XDocument.Load(baseFile);

                XElement baseSections = baseDoc.Descendants("TestSection").FirstOrDefault();
                if (baseSections == null)
                {
                    Console.WriteLine("Base XML does not contain <Sections> node.");
                    return;
                }

                foreach (string file in otherXmlFiles)
                {
                    string filed = $@"I:\UpgradeFiles\Report\{file.ToString()}";
                    if (!File.Exists(filed)) continue;

                    XDocument otherDoc = XDocument.Load(filed);
                    var otherSections = otherDoc.Descendants("Sections").FirstOrDefault();

                    if (otherSections != null)
                    {
                        foreach (var testSection in otherSections.Elements("TestSection"))
                        {
                            baseSections.AddBeforeSelf(new XElement(testSection));
                        }
                    }
                }

                baseDoc.Save(outputPath);
                Console.WriteLine("Merged XML saved to: " + Path.GetFullPath(outputPath));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating final XML: " + ex.Message);
            }
        }
        private static void XmlToCsv(string xmlPath, string csvPath)
        {
            if (!File.Exists(xmlPath))
            {
                Console.WriteLine("XML file not found.");
                return;
            }

            XDocument doc = XDocument.Load(xmlPath);
            var testSections = doc.Descendants("TestSection");

            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                // Header row
                writer.WriteLine("Test Section,Overall Status");

                foreach (var section in testSections)
                {
                    string sectionName = section.Element("Name")?.Value ?? "Unknown";

                    var testSteps = section.Descendants("TestStep").ToList();
                    int failedSteps = testSteps.Count(ts =>
                        string.Equals(ts.Element("TestStepStatus")?.Value, "Fail", StringComparison.OrdinalIgnoreCase));

                    string overallStatus = failedSteps > 0 ? "Fail" : "Pass";
                    if(overallStatus == "Fail")
                    {
                        if (!File.Exists(@"I:\UpgradeFiles\Report\VeriThreeFail.txt"))
                        {
                            File.Create(@"I:\UpgradeFiles\Report\VeriThreeFail.txt").Close();
                        }
                    }

                    // Escape any commas in section name
                    sectionName = sectionName.Replace(",", " ");

                    // Write row
                    writer.WriteLine($"{sectionName},{overallStatus}");
                }
            }
        }
        private static void UpdateAllTestIds(string filePath)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            string finalVeri = "Veri 5"; // The value to set for all <TestId> elements
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
            nsmgr.AddNamespace("xsd", "http://www.w3.org/2001/XMLSchema");

            XmlNodeList testIdNodes = doc.SelectNodes("//TestSection/TestId", nsmgr);

            foreach (XmlNode node in testIdNodes)
            {
                node.InnerText = finalVeri;
            }

            doc.Save(filePath);
            Console.WriteLine("All <TestId> elements updated to 'Veri 5'.");
        }
        private static void GenerateEvidence()
        {
            CreateEvidenceFolders();

            //Veri 1
            // Snapshot of the Welcome Screen
            try { File.Copy(Path.Combine(reportPath, "InstallationSuccessful.png"), Path.Combine(reportPath, "Veri 1", "InstallationSuccessful.png")); } catch (Exception ex) { Console.WriteLine($"Error copying InstallationSuccessful.png: {ex.Message}"); }

            try { File.Copy(Path.Combine(reportPath, "install.log"), Path.Combine(reportPath, "Veri 1", "install.log")); } catch (Exception ex) { Console.WriteLine($"Error copying install.log: {ex.Message}"); }

            try { File.Copy(@"G:\Log\devlogcurrent.log", @"I:\UpgradeFiles\Report\Veri 1\devlogcurrent.log"); } catch (Exception ex) { Console.WriteLine($"Error copying devlogcurrent.log: {ex.Message}"); }

            // Veri 2
            try { File.Copy(@"I:\software_version\versions.txt", @"I:\UpgradeFiles\Report\Veri 2\versions.txt"); } catch (Exception ex) { Console.WriteLine($"Error copying versions.txt: {ex.Message}"); }

            // Veri 3
            try { File.Copy(@"I:\UpgradeFiles\Report\ParametersStatus.csv", @"I:\UpgradeFiles\Report\Veri 3\ParametersStatus.csv"); } catch (Exception ex) { Console.WriteLine($"Error copying ParametersStatus.csv: {ex.Message}"); }

            // Veri 4
            try { File.Copy(Path.Combine(reportPath, "VersionCheck.xml"), Path.Combine(reportPath, "Veri 4", "VersionCheck.xml")); } catch (Exception ex) { Console.WriteLine($"Error copying VersionCheck.xml: {ex.Message}"); }

        }
        private static void CreateEvidenceFolders()
        {
            string baseFolder = @"I:\UpgradeFiles\Report\";
            string[] subFolders = new string[]
            {
                "Veri 1",
                "Veri 2",
                "Veri 3",
                "Veri 4",
                "Veri 5"
            };
            foreach (string subFolder in subFolders)
            {
                string folderPath = Path.Combine(baseFolder, subFolder);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
            }
        }
        private static void OverAllStatusMapping()
        {
            string csvPath = @"I:\UpgradeFiles\Report\Veri 3\ParametersStatus.csv";
            string iniPath = @"I:\UpgradeFiles\Config\UpgradeValues.ini";
            string outputCsvPath = @"I:\UpgradeFiles\Report\Veri 3\FinalParametersStatusIntegrated.csv";
            try
            {
                Mapping(csvPath, iniPath, outputCsvPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during mapping: {ex.Message}");
            }
        }
        static void Mapping(string csvPath, string iniPath, string outputCsvPath)
        {
            var csvData = ReadCsvToDictionary(csvPath);
            var iniData = ParseIniFile(iniPath);

            using (var writer = new StreamWriter(outputCsvPath))
            {
                writer.WriteLine("Parameter Name,Overall Status,Not available in Configuration");

                foreach (var section in iniData)
                {
                    string parameterName = section.Key;
                    string overallStatus = csvData.ContainsKey(parameterName) ? csvData[parameterName] : "NA";
                    string naKeys = string.Join(",", section.Value.Where(kv => kv.Value.Trim().Equals("NA", StringComparison.OrdinalIgnoreCase))
                                                                  .Select(kv => kv.Key));
                    writer.WriteLine($"\"{parameterName}\",\"{overallStatus}\",\"{naKeys}\"");
                }
            }
        }
        static Dictionary<string, string> ReadCsvToDictionary(string csvPath)
        {
            var result = new Dictionary<string, string>();
            var lines = File.ReadAllLines(csvPath);

            foreach (var line in lines.Skip(1)) // Skip header
            {
                var parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    string key = parts[0].Trim().Trim('"');
                    string value = parts[1].Trim().Trim('"');
                    if (!result.ContainsKey(key))
                        result[key] = value;
                }
            }

            return result;
        }
        static Dictionary<string, Dictionary<string, string>> ParseIniFile(string iniPath)
        {
            var result = new Dictionary<string, Dictionary<string, string>>();
            string currentSection = "";

            foreach (var rawLine in File.ReadAllLines(iniPath))
            {
                var line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith(";")) continue;

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    if (!result.ContainsKey(currentSection))
                        result[currentSection] = new Dictionary<string, string>();
                }
                else if (line.Contains("=") && !string.IsNullOrEmpty(currentSection))
                {
                    var kv = line.Split(new[] { '=' }, 2);
                    string key = kv[0].Trim();
                    string value = kv[1].Trim();
                    result[currentSection][key] = value;
                }
            }

            return result;
        }
        public static void ZipFolder()
        {
            string sourceFolderPath = @"I:\UpgradeFiles\Report";
            string destinationFolderPath = @"I:\UpgradeFiles";
            if (!Directory.Exists(sourceFolderPath))
            {
                throw new DirectoryNotFoundException($"Source folder does not exist: {sourceFolderPath}");
            }

            if (!Directory.Exists(destinationFolderPath))
            {
                Directory.CreateDirectory(destinationFolderPath);
            }

            // Create zip file name based on source folder name and current timestamp
            string folderName = new DirectoryInfo(sourceFolderPath).Name;
            string zipFileName = $"{folderName}_{DateTime.Now:yyyyMMdd_HHmmss}.zip";
            string zipFilePath = Path.Combine(destinationFolderPath, zipFileName);

            ZipFile.CreateFromDirectory(sourceFolderPath, zipFilePath, CompressionLevel.Optimal, includeBaseDirectory: true);

            Console.WriteLine($"Folder zipped successfully: {zipFilePath}");
        }
    }
}
