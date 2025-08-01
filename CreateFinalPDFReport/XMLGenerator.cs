using Microsoft.Win32;
using GenerateValues;
using System;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Lifetime;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Upgrade;

namespace CreateFinalPDFReport
{
    internal class XMLGenerator
    {
        public static void CreateFinalXMLReport()
        {
            string xmlContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
        <TestReport xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
        	<TestSuite>
        		<TestSuiteName>Test #61483-{{14}}SWSUB.Infra.SingleClickInstallation_Upgrade_V4</TestSuiteName>
        		<Iteration>1</Iteration>
        		<IsFinished>true</IsFinished>
        		<Sections>
        			<TestSection>
        				<TestId>Veri 1</TestId>
        				<Name> Extract the current release ASW ISO into the ASW_USB. Extract the current release UD ISO into the UD_USB. Ensure that the configuration of the previous release is available as per the attached checklist. Copy the saved configuration from the shared location to Miscellaneous_USB. (See SWSUB.Infra.ReleaseSW.Configuration.Archive for information on the shared location) and the applicable license file Open a DOS command box and run ‘ipconfig’ and hostname. Note down the current IP address and the hostname for this WorkStation. Note:Userdoc is applicable from R57 releases Connect the Extracted ASW_USB into the system. Switch On the system and enter into boot mode by pressing F9 key. Select the ASW_USB Now Connect the UD_USB(where applicable UserDoc package is extracted ) and Miscellaneous_USB (Which Contains the Saved Configuration and the applicable license file. Click on Install Now on 'Software Installation and Recovery Window' Now Browse and Select the Configuration file from the Miscellaneous_USB in the software preparation window. Select the applicable Manufactory location,CE status and Legislative area Click on Install Now  
                        </Name>
                        <ExpectedResult>Preparation shall be done successfully. Note down the start of installation time. Progress of the installation shall be displayed.   Installation shall be started and shall be completed. Installation was successful message shall be displayed and the System shall reboot automatically after installation.              Confirm that the Upgrade operation did not exceed 8 hours. Objective Evidence:Attach the snapshot of log file wth the software installation time. 
                        </ExpectedResult>
                        <ActualResult>{VeriOneActual()}</ActualResult>
                        <Evidence>
                            {VeriOneEvidenceList()}
                        </Evidence>
                        <TestGroups>
                            <TestGroup>
                                <TestGroupName>Extract the current release ASW ISO into the ASW_USB. Extract the current release UD ISO into the UD_USB. Ensure that the configuration of the previous release is available as per the attached checklist. Copy the saved configuration from the shared location to Miscellaneous_USB. (See SWSUB.Infra.ReleaseSW.Configuration.Archive for information on the shared location) and the applicable license file Open a DOS command box and run ‘ipconfig’ and hostname. Note down the current IP address and the hostname for this WorkStation. Note:Userdoc is applicable from R57 releases Connect the Extracted ASW_USB into the system. Switch On the system and enter into boot mode by pressing F9 key. Select the ASW_USB Now Connect the UD_USB(where applicable UserDoc package is extracted ) and Miscellaneous_USB (Which Contains the Saved Configuration and the applicable license file. Click on Install Now on 'Software Installation and Recovery Window' Now Browse and Select the Configuration file from the Miscellaneous_USB in the software preparation window. Select the applicable Manufactory location,CE status and Legislative area Click on Install Now</TestGroupName>
                                <TestStepDetails>
                                    <TestStep>
                                        <TimeStamp>{GetCurrentDateTimeString()}</TimeStamp>
                                        <TestID> Veri 1 </TestID>
                                        <StepName> Click on Install Now </StepName>
                                        <ExpectedResult> 
                                                    Preparation shall be done successfully.
                                                    Note down the start of installation time.
                                                    Progress of the installation shall be displayed.
                                                    Installation shall be started and shall be completed.
                                                    Installation was successful message shall be displayed and the System shall reboot automatically after installation.              
                                                    Confirm that the Upgrade operation did not exceed 8 hours.
                                                    Objective Evidence:Attach the snapshot of log file wth the software installation time.
                                        </ExpectedResult>
                                        <ActualResult>{VeriOneActual()}</ActualResult>
                                        <TestStepStatus>{VeriOneStepResult()}</TestStepStatus>
                                        <TimeTakenforOperation> 0 </TimeTakenforOperation>
                                        <EvidenceInfo>{VeriOneEvidenceSingle()}</EvidenceInfo>
                                    </TestStep>
                                </TestStepDetails>
                            </TestGroup>
                        </TestGroups>
                    </TestSection>
                    <TestSection>
                        <TestId> Veri 2 </TestId>
                        <Name> Login as MRService and Verify the Notificaiton and verify the Version.txt under I:\Software_Version </Name>
                        <ExpectedResult> Software Upgrade Successful Notification shall be displayed.
                                        SW Version shall be correct(as current software release under test) in version.txt
                                        Objective Evidence: Attach the snapshot of Notification and Version.txt
                        </ExpectedResult>
                        <ActualResult>{VeriTwoActual()}</ActualResult>
                        <Evidence>{VeriTwoEvidenceList()}</Evidence >
                        <TestGroups>
                            <TestGroup>
                                <TestGroupName> Login as MRService and Verify the Notificaiton and verify the Version.txt under I:\Software_Version </TestGroupName>
                                <TestStepDetails>
                                    <TestStep>
                                        <TimeStamp>{GetCurrentDateTimeString()}</TimeStamp>
                                        <TestID> Veri 2 </TestID>
                                        <StepName> Login as MRService and Verify the Notificaiton and verify the Version.txt under I:\Software_Version </StepName>
                                        <ExpectedResult> Software Upgrade Successful Notification shall be displayed.
                                        SW Version shall be correct(as current software release under test) in version.txt
                                        Objective Evidence: Attach the snapshot of Notification and Version.txt </ExpectedResult>
                                        <ActualResult>{VeriTwoActual()}</ActualResult>
                                        <TestStepStatus>{VeriTwoStepResult()}</TestStepStatus>
                                        <TimeTakenforOperation> 0 </TimeTakenforOperation>
                                        <EvidenceInfo>{VeriTwoEvidenceSingle()}</EvidenceInfo>
                                    </TestStep>
                                </TestStepDetails>
                            </TestGroup>
                        </TestGroups>
                    </TestSection>
                    <TestSection>
                        <TestId> Veri 3 </TestId>
                        <Name>Oncethe  installation is done successfully, Check for the availability of parameters mentioned in Prep 1 after upgrade
                                                Prep-1 
                                                        Extract the current release ASW ISO into the ASW_USB.Extract the current release UD ISO  into the UD_USB. Ensure that the 
                                                        configuration of the previous release is available as per the attached checklist. Copy the saved configuration from the shared 
                                                        location to  Miscellaneous_USB. (See SWSUB.Infra.ReleaseSW.Configuration.Archive for information on the shared location) and 
                                                        the applicable  license file Open a DOS command box and run ‘ipconfig’ and hostname. Note down the current IP address and the 
                                                        hostname for this WorkStation. Note:Userdoc is applicable from R57 releases</Name>
                        <ExpectedResult> All parameters which existed in the configuration shall be available after upgrade and the IP of the system shall be retained.
                                        Objective Evidence:Attach the snapshot of the parameters retained before and after import.
                        </ExpectedResult>
                        <ActualResult>{VeriThreeActual()}</ActualResult>
                        <Evidence>{VeriThreeEvidenceList()}</Evidence>
                        <TestGroups>
                            <TestGroup>
                                <TestGroupName> Oncethe  installation is done successfully, Check for the availability of parameters mentioned in Prep 1 after upgrade
                                                Prep-1 
                                                        Extract the current release ASW ISO into the ASW_USB.Extract the current release UD ISO  into the UD_USB. Ensure that the 
                                                        configuration of the previous release is available as per the attached checklist. Copy the saved configuration from the shared 
                                                        location to  Miscellaneous_USB. (See SWSUB.Infra.ReleaseSW.Configuration.Archive for information on the shared location) and 
                                                        the applicable  license file Open a DOS command box and run ‘ipconfig’ and hostname. Note down the current IP address and the 
                                                        hostname for this WorkStation. Note:Userdoc is applicable from R57 releases
                                </TestGroupName>
                                <TestStepDetails>
                                    <TestStep>
                                        <TimeStamp>{GetCurrentDateTimeString()}</TimeStamp>
                                        <TestID> Veri 3 </TestID>
                                        <StepName> Oncethe  installation is done successfully, Check for the availability of parameters mentioned in Prep 1 after upgrade </StepName>
                                        <ExpectedResult> All parameters which existed in the configuration shall be available after upgrade and the IP of the system shall be retained.
                                                        Objective Evidence:Attach the snapshot of the parameters retained before and after import.
                                        </ExpectedResult>
                                        <ActualResult>{VeriThreeActual()}</ActualResult>
                                        <TestStepStatus>{VeriThreeStepResult()}</TestStepStatus>
                                        <TimeTakenforOperation> 0 </TimeTakenforOperation>
                                        <EvidenceInfo>{VeriThreeEvidenceSingle()}</EvidenceInfo>
                                    </TestStep>
                                </TestStepDetails>
                            </TestGroup>
                        </TestGroups>
                    </TestSection>
                    <TestSection>
                        <TestId> Veri 4 </TestId>
                        <Name> Launch the Version check report</Name>
                        <ExpectedResult> Release number of the current software under test should be correctly displayed in version check report.
                                        Objective Evidence:Attach the snapshot of Version check report.
                        </ExpectedResult>
                        <ActualResult>{VeriFourActual()}</ActualResult>
                        <Evidence>{VeriFourEvidenceList()}</Evidence>
                        <TestGroups>
                            <TestGroup>
                                <TestGroupName> Launch the Version check report</TestGroupName>
                                <TestStepDetails>
                                    <TestStep>
                                        <TimeStamp>{GetCurrentDateTimeString()}</TimeStamp>
                                        <TestID> Veri 4 </TestID>
                                        <StepName> Launch the Version check report</StepName>
                                        <ExpectedResult> Release number of the current software under test should be correctly displayed in version check report.
                                        Objective Evidence:Attach the snapshot of Version check report.</ExpectedResult>
                                        <ActualResult>{VeriFourActual()}</ActualResult>
                                        <TestStepStatus>{VeriFourStepResult()}</TestStepStatus>
                                        <TimeTakenforOperation> 0 </TimeTakenforOperation>
                                        <EvidenceInfo>{VeriFourEvidenceSingle()}</EvidenceInfo>
                                    </TestStep>
                                </TestStepDetails>
                            </TestGroup>
                        </TestGroups>
                    </TestSection>
                    <TestSection>
                        <TestId> Veri 5 </TestId>
                        <Name> Register a patient add examcard and Perform a scan. 
                              Perform Postprocessing steps,Print on the system
                              Launch the User documentation.  
                        </Name>
                        <ExpectedResult> Scan,postprocessing and Print shall be completed successfully.
                                        User shall be able to open User document(IFU, TD, Addenum, IHE, DCS) successfully.
                                        Objective Evidence:Attach the snapshot of completed scan, postprocessing, print and the User doc is opened without any error.
                        </ExpectedResult>
                        <ActualResult>{VeriFiveActual()}</ActualResult>
                        <Evidence>{VeriFiveEvidenceList()}</Evidence>
                        <TestGroups>
                            <TestGroup>
                                <TestGroupName> Register a patient add examcard and Perform a scan. 
                              Perform Postprocessing steps,Print on the system
                              Launch the User documentation. </TestGroupName>
                                <TestStepDetails>
                                    <TestStep>
                                        <TimeStamp>{GetCurrentDateTimeString()}</TimeStamp>
                                        <TestID> Veri 5 </TestID>
                                        <StepName> Register a patient add examcard and Perform a scan. 
                                                  Perform Postprocessing steps,Print on the system
                                                  Launch the User documentation.</StepName>
                                        <ExpectedResult> Scan,postprocessing and Print shall be completed successfully.
                                        User shall be able to open User document(IFU, TD, Addenum, IHE, DCS) successfully.
                                        Objective Evidence:Attach the snapshot of completed scan, postprocessing, print and the User doc is opened without any error.</ExpectedResult>
                                        <ActualResult>{VeriFiveActual()}</ActualResult>
                                        <TestStepStatus>{VeriFiveStepResult()}</TestStepStatus>
                                        <TimeTakenforOperation> 0 </TimeTakenforOperation>
                                        <EvidenceInfo>{VeriFiveEvidenceSingle()}</EvidenceInfo>
                                    </TestStep>
                                </TestStepDetails>
                            </TestGroup>
                        </TestGroups>
                    </TestSection>
                </Sections>
                <TestGroups/>
            </TestSuite>
            {GetSystemConfiguration()}
            <Filename> I:\UpgradeFiles\Report\SWSUB.Infra.SingleClickInstallation_Upgrade_V4.xml</Filename>
        </TestReport> ";
            string reportFilePath = $@"{reportFolder}\SWSUB.Infra.SingleClickInstallation_Upgrade_V4.xml";
            File.WriteAllText(reportFilePath, xmlContent);
            Console.WriteLine($"XML Report created at: {reportFilePath}");
        }
        
        static string reportFolder = SystemParameters.reportFolder;
        static string VeriOneActual()
        {
            if(VeriOneStepResult().Equals("Pass"))
            {
                IManageINIFile manage = new ManageINIFile();
                return $"Installation is Successful. Upgrade operation took time of {manage.GetValueFromIni(@"I:\UpgradeFiles\Config\ReportValues.ini", "Installation Time", "UpgradeTime")}. Logs are added with the Report";
            }
            else
            {
                return "Installation failed or did not complete successfully.";
            }
        }
        static string VeriOneEvidenceList()
        {
            return @"<string>I:\UpgradeFiles\Report\InstallationSuccessful.png</string>";
        }
        static string VeriOneEvidenceSingle()
        {
            return @"I:\UpgradeFiles\Report\InstallationSuccessful.png";
        }
        static string VeriOneStepResult()
        {
            if (File.Exists($@"{reportFolder}\VeriOneFail.txt"))
            {
                return "Fail";
            }
            return "Pass";
        }
        static string VeriTwoActual()
        {
            if (VeriTwoStepResult().Equals("Pass"))
            {
                return "Software Upgrade Successful. SW Version is Correct.version.txt is added with the Report";
            }
            else
            {
                return "Software Uprade Completed with some issue. Please look at the detailed logs in Report";
            }
        }
        static string VeriTwoEvidenceList()
        {
            return @"<string>I:\UpgradeFiles\Report\InstallationSuccessful.png</string>";
        }
        static string VeriTwoEvidenceSingle()
        {
            return @"I:\UpgradeFiles\Report\InstallationSuccessful.png";
        }
        static string VeriTwoStepResult()
        {
            if (File.Exists($@"{reportFolder}\VeriTwoFail.txt"))
            {
                return "Fail";
            }
            return "Pass";
        }
        static string VeriThreeActual()
        {
            if (VeriThreeStepResult().Equals("Pass"))
            {
                return "All Parameters Passed. Logs are attached with the Report";
            }
            else
            {
                return "One or more parameter checks failed. Please see the detailed logs in the Report";
            }
        }
        static string VeriThreeEvidenceList()
        {
            string folderPath = $@"{reportFolder}";
            string filePath = Directory.GetFiles(folderPath, "TestReport_IAP_UWF*.SIV.xml", SearchOption.AllDirectories)
                .ToList()[0];
            string parameters = GetAllButLastTestSectionEvidence(filePath);
            string[] configs = Directory.GetFiles(@"I:\UpgradeFiles\Report\Veri 3\ConigScreenshots");
            string configValues = "";
            string ipConfigSS = $"<string>{reportFolder}IPConfig.png</string>";
            foreach (string config in configs)
            {
                if(config.Contains(".txt"))
                {
                    continue; // Skip text files
                }
                configValues += $"<string>{config}</string>\n";
            }
            return parameters + configValues + ipConfigSS;
        }
        static string VeriThreeEvidenceSingle()
        {
            return "Evidence for Veri 1 single";
        }
        static string VeriThreeStepResult()
        {
            string folderPath = $@"{reportFolder}";
            string filePath = Directory.GetFiles(folderPath, "TestReport_IAP_UWF*.SIV.xml", SearchOption.AllDirectories)
                .ToList()[0];
            if (File.Exists($@"{reportFolder}\VeriThreeFail.txt") || AreAllButLastTestSectionsPassed(filePath))
            {
                return "Fail";
            }
            return "Pass";
        }
        static string VeriFourActual()
        {
            if (VeriFourStepResult().Equals("Pass"))
            {
                return "Release Number is correct in the Version Check Report. Version Check Report is attached with the report";
            }
            else
            {
                return "Release Number is NOT correct or the Version Check Report did not generate";
            }
        }
        static string VeriFourEvidenceList()
        {
            return "<string>Evidence for Veri 1</string>";
        }
        static string VeriFourEvidenceSingle()
        {
            return "Evidence for Veri 1 single";
        }
        static string VeriFourStepResult()
        {
            if (File.Exists($@"{reportFolder}\VeriFourFail.txt"))
            {
                return "Fail";
            }
            return "Pass";
        }
        static string VeriFiveActual()
        {
            if (VeriFiveStepResult().Equals("Pass"))
            {
                return "Scan,postprocessing and Print shall be completed successfully. User Docs are validated. Logs are attached with the report";
            }
            else
            {
                return "System Health Check or User Doc Validation Failed. Please see the detailed logs.";
            }
        }
        static string VeriFiveEvidenceList()
        {
            string folderPath = $@"{reportFolder}";
            string filePath = Directory.GetFiles(folderPath, "TestReport_IAP_UWF*.SIV.xml", SearchOption.AllDirectories)
                .ToList()[0];
            return GetLastTestSectionEvidenceAsString(filePath);
        }
        static string VeriFiveEvidenceSingle()
        {
            return "Evidence for Veri 1 single";
        }
        static string VeriFiveStepResult()
        {
            string folderPath = $@"{reportFolder}";
            string filePath = Directory.GetFiles(folderPath, "TestReport_IAP_UWF*.SIV.xml", SearchOption.AllDirectories)
                .ToList()[0];
            if (File.Exists($@"{reportFolder}\VeriFiveFail.txt") || !IsLastTestSectionPassed(filePath))
            {
                return "Fail";
            }
            return "Pass";
        }
        static string GetSystemConfiguration()
        {
            string xmlFilePath = $@"{reportFolder}\UpgradeFinalOutput.xml";
            if (!File.Exists(xmlFilePath))
            {
                Console.WriteLine("File not found.");
                return null;
            }
            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);
                XElement systemConfig = doc.Descendants("SystemConfiguration").FirstOrDefault();
                return systemConfig.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading XML: " + ex.Message);
                return null;
            }
        }
        static string GetLastTestSectionEvidenceAsString(string xmlFilePath)
        {
            if (!File.Exists(xmlFilePath))
                return string.Empty;

            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);
                XNamespace ns = doc.Root.Name.Namespace;

                var lastTestSection = doc.Descendants(ns + "TestSection").LastOrDefault();
                if (lastTestSection == null)
                    return string.Empty;

                var evidenceElements = lastTestSection.Element(ns + "Evidence")?.Elements(ns + "string");
                if (evidenceElements == null)
                    return string.Empty;

                return string.Join(Environment.NewLine, evidenceElements.Select(e => e.ToString(SaveOptions.DisableFormatting)));
            }
            catch
            {
                return string.Empty;
            }
        }
        static string GetAllButLastTestSectionEvidence(string xmlFilePath)
        {
            if (!File.Exists(xmlFilePath))
                return string.Empty;

            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);
                XNamespace ns = doc.Root.Name.Namespace;

                var allTestSections = doc.Descendants(ns + "TestSection").ToList();

                // Exclude the last TestSection
                if (allTestSections.Count <= 1)
                    return string.Empty;

                var evidenceStrings = allTestSections
                    .Take(allTestSections.Count - 1)
                    .SelectMany(section =>
                        section.Element(ns + "Evidence")?.Elements(ns + "string") ?? Enumerable.Empty<XElement>()
                    )
                    .Select(e => e.ToString(SaveOptions.DisableFormatting));

                return string.Join(Environment.NewLine, evidenceStrings);
            }
            catch
            {
                return string.Empty;
            }
        }
        static bool IsLastTestSectionPassed(string xmlFilePath)
        {
            if (!File.Exists(xmlFilePath))
                return false;

            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);

                // Get all TestSection elements regardless of namespace
                var testSections = doc.Descendants().Where(e => e.Name.LocalName == "TestSection").ToList();
                if (testSections.Count == 0)
                    return false;

                var lastTestSection = testSections.Last();

                // Check all TestStepStatus values inside the last TestSection
                var hasFail = lastTestSection
                    .Descendants()
                    .Where(e => e.Name.LocalName == "TestStepStatus")
                    .Any(e => string.Equals(e.Value.Trim(), "Fail", StringComparison.OrdinalIgnoreCase));

                return !hasFail;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }
        static bool AreAllButLastTestSectionsPassed(string xmlFilePath)
        {
            if (!File.Exists(xmlFilePath))
                return false;

            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);

                var allTestSections = doc.Descendants()
                    .Where(e => e.Name.LocalName == "TestSection")
                    .ToList();

                if (allTestSections.Count <= 1)
                    return true; // No sections to check except last

                // Skip the last TestSection
                var sectionsToCheck = allTestSections.Take(allTestSections.Count - 1);

                // Check if any TestStepStatus == Fail in any section (except last)
                foreach (var section in sectionsToCheck)
                {
                    var hasFail = section
                        .Descendants()
                        .Where(e => e.Name.LocalName == "TestStepStatus")
                        .Any(e => string.Equals(e.Value.Trim(), "Fail", StringComparison.OrdinalIgnoreCase));

                    if (hasFail)
                        return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }
        static string GetCurrentDateTimeString()
        {
            return DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
        }
    }
}
