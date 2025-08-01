using GenerateValues;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Upgrade;

namespace GenerateValues
{
    [XmlRoot("TestReport")]
    public class TestReport
    {
        public TestSuite TestSuite { get; set; }
        public SystemConfiguration SystemConfiguration { get; set; }
        public string Filename { get; set; }
    }

    public class TestSuite
    {
        public string TestSuiteName { get; set; }
        public string Iteration { get; set; }
        public bool IsFinished { get; set; }
        public Sections Sections { get; set; } = new Sections();
        public List<TestGroup> TestGroups { get; set; } = new List<TestGroup>();
    }

    public class Sections
    {
        [XmlElement("TestSection")]
        public List<TestSection> Items { get; set; } = new List<TestSection>();
    }

    public class TestSection
    {
        public string TestId { get; set; }
        public string Name { get; set; }
        public string ExpectedResult { get; set; }
        public string ActualResult { get; set; }
        public Evidence Evidence { get; set; } = new Evidence();

        [XmlArray("TestGroups")]
        [XmlArrayItem("TestGroup")]
        public List<TestGroup> TestGroups { get; set; } = new List<TestGroup>();
    }

    public class Evidence
    {
        [XmlElement("string")]
        public List<string> ScreenshotPaths { get; set; } = new List<string>();
    }

    public class TestGroup
    {
        public string TestGroupName { get; set; }
        public TestStepDetails TestStepDetails { get; set; } = new TestStepDetails();
    }

    public class TestStepDetails
    {
        [XmlElement("TestStep")]
        public List<TestStep> TestSteps { get; set; } = new List<TestStep>();
    }

    public class TestStep
    {
        public string TimeStamp { get; set; }
        public string TestID { get; set; }
        public string StepName { get; set; }
        public string ExpectedResult { get; set; }
        public string ActualResult { get; set; }
        public string TestStepStatus { get; set; }
        public string TimeTakenforOperation { get; set; }
        public string EvidenceInfo { get; set; }
    }

    public class SystemConfiguration
    {
        public string ProductModel { get; set; }
        public string MainSystemType { get; set; }
        public string SystemType { get; set; }
        public string AcquisitionSystemType { get; set; }
        public string Stream { get; set; }
        public string Swid { get; set; }
        public string Iterations { get; set; }
        public string HostName { get; set; }
        public string FrameworkVersion { get; set; }
        public bool FileIntegrityPassed { get; set; }
    }
    internal class Comparison
    {
        static IManageINIFile manage = new ManageINIFile();
        private static string configurationFolderLocation = Helper.GetConfigurationFolderLocation();
        public static string ipFilePath = $@"{configurationFolderLocation}\ipconfig.txt";
        public void CompareFilesAndFolders()
        {
            //FileComparison();
            //FolderComparison();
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
            string baseFolder1 = $@"{SystemParameters.baseConfigurationPath}\";
            string basefolder2 = @"G:\";
            if (!Directory.Exists($@"{SystemParameters.reportFolder}\Veri 3\"))
            {
                Directory.CreateDirectory($@"{SystemParameters.reportFolder}\Veri 3\");
            }
            string outputCsv = $@"{SystemParameters.reportFolder}\Veri 3\ComparisonStatus.csv";
            CompareAndGenerateReport(baseFolder1, basefolder2, configList, outputCsv);
        }
        static void CompareAndGenerateReport(string baseFolder1, string defaultBaseFolder2, List<string> names, string outputCsv)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Name,Available in Configuration,Available in G Drive,Status");

            foreach (var name in names)
            {
                string customBaseFolder2 = defaultBaseFolder2;

                if (string.Equals(name, "sids.xml", StringComparison.OrdinalIgnoreCase))
                {
                    customBaseFolder2 = @"C:\Program Files (x86)\PMS\PSC\ServiceConfiguration\SIDS";
                }

                string pathIn1 = FindFirstMatchRecursive(baseFolder1, name);
                string pathIn2 = FindFirstMatchRecursive(customBaseFolder2, name);

                bool foundIn1 = !string.IsNullOrEmpty(pathIn1);
                bool foundIn2 = !string.IsNullOrEmpty(pathIn2);

                string availability1 = foundIn1 ? "Available" : "Not Available";
                string availability2 = foundIn2 ? "Available" : "Not Available";

                string status = "NA";

                if (foundIn1 && !foundIn2)
                {
                    status = "Fail";
                    CreateFailStatus();
                }
                else if (!foundIn1 && foundIn2)
                {
                    status = "NA";
                }
                else if (foundIn1 && foundIn2)
                {
                    bool isFile1 = File.Exists(pathIn1);
                    bool isFile2 = File.Exists(pathIn2);
                    bool isFolder1 = Directory.Exists(pathIn1);
                    bool isFolder2 = Directory.Exists(pathIn2);

                    string extension = Path.GetExtension(pathIn1).ToLower();

                    if (isFile1 && isFile2)
                    {
                        if (extension == ".dat" || extension == ".mrd" || extension == ".key")
                        {
                            status = "Pass"; // .dat & .mrd & .key file comparison skipped
                        }
                        else
                        {
                            string newStat = FilesAreEqual(pathIn1, pathIn2) ? "Pass" : "Fail";
                            status = newStat;
                            if (newStat == "Fail")
                            {
                                CreateFailStatus();
                            }
                        }
                    }
                    else if (isFolder1 && isFolder2)
                    {
                        status = "Pass"; // Folders: only check presence
                    }
                    else
                    {
                        status = "Fail"; // One is file, one is folder → mismatch
                        CreateFailStatus();
                    }
                }

                sb.AppendLine($"{name},{availability1},{availability2},{status}");
            }

            File.WriteAllText(outputCsv, sb.ToString());
        }
        static void CreateFailStatus()
        {
            if(File.Exists(@"I:\UpgradeFiles\Report\VeriThreeFail.txt"))
            {
                File.Create(@"I:\UpgradeFiles\Report\VeriThreeFail.txt").Close();
            }
        }
        static string FindFirstMatchRecursive(string rootFolder, string targetName)
        {
            try
            {
                // Check current folder first
                foreach (var entry in Directory.EnumerateFileSystemEntries(rootFolder))
                {
                    if (string.Equals(Path.GetFileName(entry), targetName, StringComparison.OrdinalIgnoreCase))
                        return entry;
                }

                // Now recursively search subdirectories
                foreach (var dir in Directory.EnumerateDirectories(rootFolder))
                {
                    try
                    {
                        var match = FindFirstMatchRecursive(dir, targetName);
                        if (!string.IsNullOrEmpty(match))
                            return match;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Skip folders like System Volume Information, Recycle Bin, etc.
                        continue;
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Top-level access error
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while searching in '{rootFolder}': {ex.Message}");
            }

            return null;
        }

        static bool FilesAreEqual(string filePath1, string filePath2)
        {
            const int bufferSize = 1024 * 1024;

            using (var fs1 = new FileStream(filePath1, FileMode.Open, FileAccess.Read))
            using (var fs2 = new FileStream(filePath2, FileMode.Open, FileAccess.Read))
            {
                if (fs1.Length != fs2.Length)
                    return false;

                byte[] buffer1 = new byte[bufferSize];
                byte[] buffer2 = new byte[bufferSize];

                int bytesRead1;
                int bytesRead2;

                while ((bytesRead1 = fs1.Read(buffer1, 0, bufferSize)) > 0)
                {
                    bytesRead2 = fs2.Read(buffer2, 0, bufferSize);
                    if (bytesRead1 != bytesRead2)
                        return false;

                    for (int i = 0; i < bytesRead1; i++)
                    {
                        if (buffer1[i] != buffer2[i])
                            return false;
                    }
                }
            }

            return true;
        }



        /*
         * Ip Comparison Starts here
         * 
         */

        public void IPCompare()
        {
            Console.WriteLine("IP Start");
            string referencePath = ipFilePath;
            //string reportPath = SystemParameters.iPReportPath;
            string reportPath = $@"I:\UpgradeFiles\Report\IPReport.xml";

            string referenceText = File.ReadAllText(referencePath);
            string currentText = Helper.GetCurrentIpConfig();

            string expectedHost = Helper.GetValue(referenceText, @"Host Name.*?:\s*(\S+)");
            string actualHost = Helper.GetValue(currentText, @"Host Name.*?:\s*(\S+)");

            string expectedIPv4 = Helper.GetValue(referenceText, @"Hospital Connection[\s\S]+?IPv4 Address.*?:\s*([\d\.]+)");
            string actualIPv4 = Helper.GetValue(currentText, @"Hospital Connection[\s\S]+?IPv4 Address.*?:\s*([\d\.]+)");

            Console.WriteLine();
            Console.WriteLine($"Expected Host: {expectedHost}");
            Console.WriteLine($"Actual Host: {actualHost}");
            try
            {
                TestReport report = GenerateXmlReport(expectedHost, actualHost, expectedIPv4, actualIPv4);
                Console.WriteLine(report.ToString());
                var serializer = new XmlSerializer(typeof(TestReport));
                using (var writer = new StreamWriter(reportPath))
                {
                    serializer.Serialize(writer, report);
                }
                Console.WriteLine("IP End");
            }
            catch
            {
                Console.WriteLine("Error generating IP report.");
            }
        }
        private TestReport GenerateXmlReport(string expectedHost, string actualHost, string expectedIPv4, string actualIPv4)
        {
            var testSteps = new List<TestStep>();

            bool overallPass = true;

            void AddStep(string label, string expected, string actual)
            {
                bool match = expected == actual;
                overallPass &= match;
                if (overallPass == true)
                {
                    File.Create(@"I:\UpgradeFiles\Report\VeriThreePass.txt").Close();
                }
                else
                {
                    File.Create(@"I:\UpgradeFiles\Report\VeriThreeFail.txt").Close();
                }
                testSteps.Add(new TestStep
                {
                    TimeStamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                    TestID = Guid.NewGuid().ToString(),
                    StepName = label,
                    ExpectedResult = expected,
                    ActualResult = actual,
                    TestStepStatus = match ? "Pass" : "Fail",
                    TimeTakenforOperation = "0",
                    EvidenceInfo = match ? "" : "Mismatch"
                });
            }

            //AddStep("Host Name Comparison", expectedHost, actualHost);
            //AddStep("IPv4 Address Comparison", expectedIPv4, actualIPv4);
            AddStep("Host Name & IPv4 Comparison", $"Host Name: {expectedHost} IPv4: {expectedIPv4}", $"Host Name: {actualHost} IPv4: {actualIPv4}");

            var testGroup = new TestGroup
            {
                TestGroupName = "IP Configuration Comparison",
                TestStepDetails = new TestStepDetails { TestSteps = testSteps }
            };

            var section = new TestSection
            {
                TestId = "Veri 3",
                Name = "Compare IP Configuration",
                ExpectedResult = $"Host name {expectedHost} and IPv4 address {expectedIPv4} should match expected config",
                ActualResult = overallPass ? $"All match Host name {actualHost} and IPv4 address {actualIPv4}" : $"Mismatch found Host name {actualHost} and IPv4 address {actualIPv4}",
                TestGroups = new List<TestGroup> { testGroup }
            };

            var report = new TestReport
            {
                Filename = SystemParameters.iPReportPath,
                TestSuite = new TestSuite
                {
                    TestSuiteName = "IP Comparison Suite",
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
                    SystemType = "Network",
                    AcquisitionSystemType = "N/A",
                    Stream = "Automation Run",
                    Swid = "SW1234",
                    Iterations = "1",
                    HostName = Environment.MachineName,
                    FrameworkVersion = "4.8",
                    FileIntegrityPassed = overallPass
                }
            };

            return report;
        }

        /*
         * Installation Report starts here
         */
        public void CreateInstallationReport()
        {
            string reportPath = @"I:\UpgradeFiles\Report\InstallationReport.xml";
            string iniReport = @"I:\UpgradeFiles\Config\ReportValues.ini";
            string time = manage.GetValueFromIni(iniReport, "Installation Time", "UpgradeTime");
            string ssLocation = manage.GetValueFromIni(iniReport, "Screenshots", "Installation Complete");
            try
            {
                TestReport report = GenerateXmlReport(time, ssLocation);
                //Console.WriteLine(report.ToString());
                var serializer = new XmlSerializer(typeof(TestReport));
                using (var writer = new StreamWriter(reportPath))
                {
                    serializer.Serialize(writer, report);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating installation report: " + ex.Message);
            }
        }
        private static TestReport GenerateXmlReport(string time, string ssLocation)
        {
            var testSteps = new List<TestStep>();
            bool overallPass = true;

            // Parse time (HH:mm:ss) and compare with 8 hours
            TimeSpan timeTaken;
            bool isTimeParsed = TimeSpan.TryParse(time, out timeTaken);
            bool isPass = isTimeParsed && timeTaken < TimeSpan.FromHours(8);
            overallPass &= isPass;

            if (overallPass == true)
            {
                File.Create(@"I:\UpgradeFiles\Report\VeriOnePass.txt").Close();
            }
            else
            {
                File.Create(@"I:\UpgradeFiles\Report\VeriOneFail.txt").Close();
            }

            // Add test step
            testSteps.Add(new TestStep
            {
                TimeStamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                TestID = Guid.NewGuid().ToString(),
                StepName = "Installation time check",
                ExpectedResult = "Less than 8 hours",
                ActualResult = time,
                TestStepStatus = isPass ? "Pass" : "Fail",
                TimeTakenforOperation = "0",
                EvidenceInfo = ssLocation
            });

            var testGroup = new TestGroup
            {
                TestGroupName = "Installation Validation",
                TestStepDetails = new TestStepDetails
                {
                    TestSteps = testSteps
                }
            };

            var section = new TestSection
            {
                TestId = "Veri 1",
                Name = "Validate Installation Duration",
                ExpectedResult = "Installation should complete in less than 8 hours",
                ActualResult = isPass ? "Time within expected range" : "Time exceeds limit",
                TestGroups = new List<TestGroup> { testGroup }
            };

            var report = new TestReport
            {
                Filename = SystemParameters.iPReportPath, // You must define this or set it elsewhere
                TestSuite = new TestSuite
                {
                    TestSuiteName = "Installation Time Check Suite",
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
                    FileIntegrityPassed = overallPass
                }
            };

            return report;
        }
        public void CreateVersionTextReport()
        {
            string reportPath = @"I:\UpgradeFiles\Report\VersionTextReport.xml";
            string val = ManageINIFile.versionTxtValue;
            try
            {
                TestReport report = GenerateXmlReportValue(val);
                //Console.WriteLine(report.ToString());
                var serializer = new XmlSerializer(typeof(TestReport));
                using (var writer = new StreamWriter(reportPath))
                {
                    serializer.Serialize(writer, report);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating version text report: " + ex.Message);
            }
        }
        public static TestReport GenerateXmlReportValue(string abc)
        {
            var testSteps = new List<TestStep>();

            bool isPass = File.Exists(SystemParameters.versionCheckHTML); // Optional logic if you want to evaluate pass/fail based on abc value

            if (isPass == true)
            {
                File.Create(@"I:\UpgradeFiles\Report\VeriTwoPass.txt").Close();
            }
            else
            {
                File.Create(@"I:\UpgradeFiles\Report\VeriTwoFail.txt").Close();
            }
            testSteps.Add(new TestStep
            {
                TimeStamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                TestID = Guid.NewGuid().ToString(),
                StepName = "Version Text Value",
                ExpectedResult = "version.txt values",
                ActualResult = abc,
                TestStepStatus = isPass ? "Pass" : "Fail", // Currently always Pass
                TimeTakenforOperation = "0",
                EvidenceInfo = "" // Add condition if needed
            });

            var testGroup = new TestGroup
            {
                TestGroupName = "Installation Validation",
                TestStepDetails = new TestStepDetails
                {
                    TestSteps = testSteps
                }
            };

            var section = new TestSection
            {
                TestId = "Veri 2",
                Name = "Validate Version Text",
                ExpectedResult = "version.txt values",
                ActualResult = abc,
                TestGroups = new List<TestGroup> { testGroup }
            };

            var report = new TestReport
            {
                Filename = SystemParameters.iPReportPath,
                TestSuite = new TestSuite
                {
                    TestSuiteName = "Version Text",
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
    }
}
