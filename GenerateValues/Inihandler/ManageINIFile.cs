using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Upgrade;
using static System.Net.Mime.MediaTypeNames;

namespace GenerateValues
{
    public class ManageINIFile : IManageINIFile
    {
        public static string baseFolderPath = SystemParameters.baseConfigurationPath;
        private static string iniLogFilePath = SystemParameters.iniLogFilePath;
        private static string iniFilePath = SystemParameters.iniFilePath;
        private static string iniFilePathReport = SystemParameters.iniFilePathForReport;
        private static string bmpPath = $@"{SystemParameters.reportFolder}\InstallationSuccessful.png";
        private static string installLogFilePath = SystemParameters.installationReportPathForTimeCalculation;
        public static string versionTxtValue = "";
        public static string versionCheckTXT = SystemParameters.versionCheckTxtLocation;
        public void CreateIniFileForUIChecks()
        {
            try
            {
                CreateAutoVoiceConfigValue();
                CreateExamCardName();
                CreateSerialAndProductID();
                CreateSystemType();
                CreateVolumeViewPreset();
                CreatePicturePlusPreset();
                CreateSpectroViewPreset();
                CreateFmriPreset();
                CreatePermiabilityPreset();
                CreatePrintSettingsPreset();
                CreateContrastPreset();
                CreateImageOrientationValues();
                CreateRISConfigValue();
                CreateSmartDBConfigValues();
                CreateCoilConfigValue();
                CreateSystemParameterValues();
                CreateDVDBurnerConfigValue();
                CreateScannerHardwareConfigValue();
                CreateDICOMConfigurationThisSystemConfigValue();
                CreateCentralProtocolManagementConfigValues();
                CreateDicomPRinterConfigValues();
                CreateCSIPConfigValues();
                CreateHSConnectConfigValues();
                CreateAuditTrail();
                CreateEAlertsConfigValues();
                CreateCEFlagConfigR5();
                CreateEAlertsEmailConfigValues();
            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, "Error in CreateIniFile: " + ex.Message);
            }
        }

        

        /*
         * This Section is for getting the values from Autovoice
         */
        private void CreateAutoVoiceConfigValue()
        {
            string fileName = @"AutoVoiceSettingsUIModel.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            string tagName = "SelectedRecoveryDuration";
            string folderName = FindFolder("Recordings", baseFolderPath);

            try
            {
                // Check if the file exists
                if (!File.Exists(filePath))
                {
                    Helper.WriteLog(iniLogFilePath, $"File not found: {filePath}");
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Duration", "NA");
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Language", "NA");
                    return;
                }
                string value = GetXmlValue(filePath, tagName);
                if (value == null)
                {
                    Helper.WriteLog(iniLogFilePath, $"Tag '{tagName}' not found in file: {filePath}");
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Duration", "NA");
                    return;
                }
                if (value.Length > 0)
                {
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Duration", value);
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Duration", "NA");
                }

                string value2 = "";
                value2 = GetFrequentInstructionLanguages(folderName);
                if (value2.Length > 0)
                {
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Language", value2);
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Language", "NA");
                }
                //CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Language", value2);
            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, "Error in CreateAutoVoiceConfigValue: " + ex.Message);
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AutoVoice", "Duration")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Duration", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AutoVoice", "Language")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "AutoVoice", "Language", "NA");
                }
            }
        }
        private string GetXmlValue(string filePath, string elementPath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Helper.WriteLog(iniLogFilePath, "XML file does not exist: " + filePath);
                    return null;
                }

                XElement root = XElement.Load(filePath);
                string value = root.Element(elementPath)?.Value;

                if (value == null)
                    Helper.WriteLog(iniLogFilePath, $"Element '{elementPath}' not found in XML file: {filePath}");
                else
                    Helper.WriteLog(iniLogFilePath, $"Found value '{value}' for element '{elementPath}'");

                return value;
            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, "Error reading XML value: " + ex.Message);
                return null;
            }
        }
        private string GetFrequentInstructionLanguages(string folderPath)
        {
            Dictionary<string, string> languageMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
        { "afr", "Afrikaans" }, { "amh", "Amharic" }, { "ara", "Arabic" }, { "arg", "Aragonese" },
        { "asm", "Assamese" }, { "aze", "Azerbaijani" }, { "ben", "Bengali" }, { "bos", "Bosnian" },
        { "bul", "Bulgarian" }, { "cat", "Catalan" }, { "ces", "Czech" }, { "cze", "Czech" },
        { "cmn", "Mandarin Chinese" }, { "chs", "Chinese (Mandarin)" }, { "cym", "Welsh" },
        { "dan", "Danish" }, { "deu", "German" }, { "ell", "Greek" }, { "eng", "English (UK)" },
        { "ena", "English (Australia)" }, { "enu", "English (US)" }, { "epo", "Spanish (ES)" },
        { "est", "Estonian" }, { "eus", "Basque" }, { "fas", "Persian" }, { "fin", "Finnish" },
        { "fra", "French" }, { "gla", "Scottish Gaelic" }, { "gle", "Irish" }, { "glg", "Galician" },
        { "grc", "Greek (Ancient)" }, { "grn", "Guarani" }, { "guj", "Gujarati" }, { "heb", "Hebrew" },
        { "hin", "Hindi" }, { "hrv", "Croatian" }, { "hun", "Hungarian" }, { "hye", "Armenian" },
        { "ina", "Interlingua" }, { "ind", "Indonesian" }, { "isl", "Icelandic" }, { "ita", "Italian" },
        { "jbo", "Lojban" }, { "jpn", "Japanese" }, { "kal", "Greenlandic" }, { "kan", "Kannada" },
        { "kat", "Georgian" }, { "kir", "Kirghiz" }, { "kor", "Korean" }, { "kur", "Kurdish" },
        { "lat", "Latin" }, { "lav", "Latvian" }, { "lfn", "Lingua Franca Nova" }, { "lit", "Lithuanian" },
        { "mal", "Malayalam" }, { "mar", "Marathi" }, { "mkd", "Macedonian" }, { "mlt", "Maltese" },
        { "msa", "Malay" }, { "mya", "Burmese" }, { "nah", "Nahuatl" }, { "nep", "Nepali" },
        { "nld", "Dutch" }, { "nlf", "Dutch (Flemish)" }, { "nor", "Norwegian" }, { "ori", "Oriya" },
        { "orm", "Oromo" }, { "pan", "Panjabi" }, { "pap", "Papiamento" }, { "pol", "Polish" },
        { "por", "Portuguese (Brazilian)" }, { "ron", "Romanian" }, { "rom", "Romanian" }, { "rus", "Russian" },
        { "sin", "Sinhala" }, { "slk", "Slovak" }, { "slv", "Slovenian" }, { "spa", "Spanish (Latin America)" },
        { "esp", "Spanish (ES)" }, { "sqi", "Albanian" }, { "srp", "Serbian" }, { "swa", "Swahili" },
        { "swe", "Swedish" }, { "sve", "Swedish" }, { "tam", "Tamil" }, { "tat", "Tatar" },
        { "tel", "Telugu" }, { "tha", "Thai" }, { "tsn", "Tswana" }, { "tur", "Turkish" },
        { "ukr", "Ukrainian" }, { "urd", "Urdu" }, { "vie", "Vietnamese" }, { "yue", "Chinese (Cantonese)" },
        { "zho", "Chinese" }
        };
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Directory does not exist: {folderPath}");

            var folders = Directory.GetDirectories(folderPath, "*", SearchOption.TopDirectoryOnly)
                                   .Select(Path.GetFileName)
                                   .Where(name => !string.IsNullOrWhiteSpace(name));

            List<string> mappedList = new List<string>();

            foreach (string folderName in folders)
            {
                if (languageMap.TryGetValue(folderName, out string language))
                    mappedList.Add(language);
                else
                    mappedList.Add(folderName); // Keep original if not found
            }

            return string.Join(",", mappedList);
        }
        //private string GetFrequentInstructionLanguages(string xmlFilePath)
        //{
        //    // Mapping from code to real language name
        //    Dictionary<string, string> languageMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        //    {
        //        { "afr", "Afrikaans" }, { "amh", "Amharic" }, { "ara", "Arabic" }, { "arg", "Aragonese" },
        //        { "asm", "Assamese" }, { "aze", "Azerbaijani" }, { "ben", "Bengali" }, { "bos", "Bosnian" },
        //        { "bul", "Bulgarian" }, { "cat", "Catalan" }, { "ces", "Czech" }, { "cze", "Czech" },
        //        { "cmn", "Mandarin Chinese" }, { "chs", "Chinese (Mandarin)" }, { "cym", "Welsh" },
        //        { "dan", "Danish" }, { "deu", "German" }, { "ell", "Greek" }, { "eng", "English (UK)" },
        //        { "ena", "English (Australia)" }, { "enu", "English (US)" }, { "epo", "Spanish (ES)" },
        //        { "est", "Estonian" }, { "eus", "Basque" }, { "fas", "Persian" }, { "fin", "Finnish" },
        //        { "fra", "French" }, { "gla", "Scottish Gaelic" }, { "gle", "Irish" }, { "glg", "Galician" },
        //        { "grc", "Greek (Ancient)" }, { "grn", "Guarani" }, { "guj", "Gujarati" }, { "heb", "Hebrew" },
        //        { "hin", "Hindi" }, { "hrv", "Croatian" }, { "hun", "Hungarian" }, { "hye", "Armenian" },
        //        { "ina", "Interlingua" }, { "ind", "Indonesian" }, { "isl", "Icelandic" }, { "ita", "Italian" },
        //        { "jbo", "Lojban" }, { "jpn", "Japanese" }, { "kal", "Greenlandic" }, { "kan", "Kannada" },
        //        { "kat", "Georgian" }, { "kir", "Kirghiz" }, { "kor", "Korean" }, { "kur", "Kurdish" },
        //        { "lat", "Latin" }, { "lav", "Latvian" }, { "lfn", "Lingua Franca Nova" }, { "lit", "Lithuanian" },
        //        { "mal", "Malayalam" }, { "mar", "Marathi" }, { "mkd", "Macedonian" }, { "mlt", "Maltese" },
        //        { "msa", "Malay" }, { "mya", "Burmese" }, { "nah", "Nahuatl" }, { "nep", "Nepali" },
        //        { "nld", "Dutch" }, { "nlf", "Dutch (Flemish)" }, { "nor", "Norwegian" }, { "ori", "Oriya" },
        //        { "orm", "Oromo" }, { "pan", "Panjabi" }, { "pap", "Papiamento" }, { "pol", "Polish" },
        //        { "por", "Portuguese (Brazilian)" }, { "ron", "Romanian" }, { "rom", "Romanian" }, { "rus", "Russian" },
        //        { "sin", "Sinhala" }, { "slk", "Slovak" }, { "slv", "Slovenian" }, { "spa", "Spanish (Latin America)" },
        //        { "esp", "Spanish (ES)" }, { "sqi", "Albanian" }, { "srp", "Serbian" }, { "swa", "Swahili" },
        //        { "swe", "Swedish" }, { "sve", "Swedish" }, { "tam", "Tamil" }, { "tat", "Tatar" },
        //        { "tel", "Telugu" }, { "tha", "Thai" }, { "tsn", "Tswana" }, { "tur", "Turkish" },
        //        { "ukr", "Ukrainian" }, { "urd", "Urdu" }, { "vie", "Vietnamese" }, { "yue", "Chinese (Cantonese)" },
        //        { "zho", "Chinese" }
        //    };

        //    try
        //    {
        //        XDocument doc = XDocument.Load(xmlFilePath);

        //        var languageNames = doc.Descendants("FrequentInstructionSet")
        //            .Select(e => e.Attribute("Name")?.Value)
        //            .Where(code => !string.IsNullOrWhiteSpace(code))
        //            .Select(code => languageMap.TryGetValue(code, out string name) ? name : code)
        //            .Distinct()
        //            .OrderBy(name => name)
        //            .ToList();

        //        return string.Join(",", languageNames);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error reading XML: " + ex.Message);
        //        return string.Empty;
        //    }
        //}

        /*
         * ====================================================
         * Autovoice Ends Here
         * ====================================================
         */


        /*
         * This Section is for getting the values from Examcard Name
         */

        private void CreateExamCardName()
        {
            try
            {
                string value = GetXprotAndExamCardBaseNamesFromAnySavedFolders(baseFolderPath);
                if (value.Length > 0)
                {
                    CreateOrUpdateIniFile(iniFilePath, "ExamCardManager", "ExamCardName", value);
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "ExamCardManager", "ExamCardName", "NA");
                }

            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error processing ExamCard names.");
                if (GetValueFromIni(iniFilePath, "ExamCardManager", "ExamCardName") == null)
                {
                    CreateOrUpdateIniFile(iniFilePath, "ExamCardManager", "ExamCardName", "NA");
                }
            }

        }
        private static string GetXprotAndExamCardBaseNamesFromAnySavedFolders(string baseFolderPath)
        {
            if (string.IsNullOrWhiteSpace(baseFolderPath) || !Directory.Exists(baseFolderPath))
                throw new DirectoryNotFoundException("Base folder not found: " + baseFolderPath);

            var baseNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Find all scanprotocols.pdb_backup*.xpdb folders recursively
            var xpdbFolders = Directory.GetDirectories(baseFolderPath, "*", SearchOption.AllDirectories)
                .Where(folder =>
                {
                    var name = Path.GetFileName(folder);
                    return name.StartsWith("scanprotocols.pdb_backup", StringComparison.OrdinalIgnoreCase);
                });

            foreach (var xpdbFolder in xpdbFolders)
            {
                // Look for any "saved" folder inside this xpdb folder (recursive)
                var savedFolders = Directory.GetDirectories(xpdbFolder, "*", SearchOption.AllDirectories)
                    .Where(dir => Path.GetFileName(dir).Equals("saved", StringComparison.OrdinalIgnoreCase));

                foreach (var savedFolder in savedFolders)
                {
                    var xprotFiles = Directory.GetFiles(savedFolder, "*.xprot", SearchOption.AllDirectories);
                    var examCardFiles = Directory.GetFiles(savedFolder, "*.ExamCard", SearchOption.AllDirectories);

                    foreach (var file in xprotFiles.Concat(examCardFiles))
                    {
                        string baseName = Path.GetFileNameWithoutExtension(file);
                        baseNames.Add(baseName);
                    }
                }
            }

            return string.Join(",", baseNames);
        }

        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreateSerialAndProductID()
        {
            string fileName = @"sids.xml";
            // string xmlFilePath = $@"{configurationFolderLocation}\psc\sids.xml";
            string xmlFilePath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(xmlFilePath))
            {
                Helper.WriteLog(iniLogFilePath, $"File not found: {xmlFilePath}");
                CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "System Reference Number (SRN)", "NA");
                CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "Product ID", "NA");
                return;
            }
            string[] result;
            try
            {
                XElement root = XElement.Load(xmlFilePath);
                XElement systemConfig = root.Element("SystemConfiguration");

                if (systemConfig != null)
                {
                    string serialNumber = systemConfig.Attribute("SerialNumber")?.Value ?? "NA";
                    string productID = systemConfig.Attribute("ProductID")?.Value ?? "NA";

                    result = new string[] { serialNumber, productID };
                    if (string.IsNullOrEmpty(result[0]))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "System Reference Number (SRN)", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "System Reference Number (SRN)", RemoveLeadingZeros(result[0]));
                    }
                    if (string.IsNullOrEmpty(result[1]))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "Product ID", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "Product ID", (result[1]));
                    }

                }
                else
                {
                    Helper.WriteLog(iniLogFilePath, "SystemConfiguration element not found in XML file.");
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "ProductID and SRN", "System Reference Number (SRN)")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "System Reference Number (SRN)", "NA");
                    }
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "ProductID and SRN", "Product ID")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "Product ID", "NA");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading XML: {ex.Message}");
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "ProductID and SRN", "System Reference Number (SRN)")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "System Reference Number (SRN)", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "ProductID and SRN", "Product ID")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "ProductID and SRN", "Product ID", "NA");
                }
                return;
            }
        }
        private string RemoveLeadingZeros(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            return input.TrimStart('0');
        }

        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreateSystemType()
        {
            //string filePath = $@"{configurationFolderLocation}\site\p_cfg_scannerhwrepository.xml";
            string fileName = "p_cfg_scannerhwrepository.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            string fileName2 = "p_evmm_setupregistry.xml";
            string filePath2 = FindFile(fileName2, baseFolderPath);
            string[] tagNames = { "MainSystemType", "SystemType", "ProductModel", "IECVersion", "ManufacturingLocation", "LegislativeArea", "CeStatus" };
            string[] tagNames2 = { "MainSystemType", "SystemType", "ProductModel", "IECVersion", "ManufacturingLocation", "LegislativeArea", "CeStatus" };
            //List<string> tagValues = new List<string>();
            string[] labels = { "Main System Type", "System Type", "Product Model", "IEC Configuration", "Manufacturing Location", "Legislative Area", "CE Flag" };
            string[] labels2 = { "Main System Type", "System Type", "Product Model", "IEC Configuration", "Manufacturing Location", "Legislative Area", "CE Flag" };

            try
            {
                if (!File.Exists(filePath) && !File.Exists(filePath2))
                {
                    Helper.WriteLog(iniLogFilePath, "File Not Found");
                    for (int i = 0; i < tagNames.Length; i++)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Type", labels[i], "NA");
                    }
                    return;
                }

                if (File.Exists(filePath))
                {
                    XElement root = XElement.Load(filePath);

                    for (int i = 0; i < tagNames.Length; i++)
                    {
                        string value = GetAttributeValue(root, tagNames[i]);
                        //tagValues.Add(value);
                        if (string.IsNullOrEmpty(value))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "System Type", labels[i], "NA");
                        }
                        else
                        {
                            CreateOrUpdateIniFile(iniFilePath, "System Type", labels[i], value.Trim('"')); // removes extra quotes
                        }
                        value = "";
                    }
                    return;
                }
                if (File.Exists(filePath2))
                {
                    XElement root = XElement.Load(filePath2);
                    for (int i = 0; i < tagNames.Length; i++)
                    {
                        string value = GetAttributeValueR5(root, tagNames2[i]);
                        //tagValues.Add(value);
                        if (string.IsNullOrEmpty(value))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "System Type", labels2[i], "NA");
                        }
                        else
                        {
                            CreateOrUpdateIniFile(iniFilePath, "System Type", labels2[i], value.Trim('"')); // removes extra quotes
                        }
                        value = "";
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, $"System Type Could not be written. {ex.Message}");
                for (int i = 0; i < tagNames.Length; i++)
                {
                    if (GetValueFromIni(iniFilePath, "System Type", labels[i]) == null)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Type", labels[i], "NA");
                    }
                }
                return;
            }
        }

        private string GetAttributeValueR5(XElement doc, string attributeName)
        {

            var element = doc.Descendants("Attribute")
                .FirstOrDefault(a => (string)a.Attribute("Name") == attributeName);

            return element != null ? element.Value.Trim('"') : string.Empty;
        }

        private static string GetAttributeValue(XElement root, string tagName)
        {

            var attributeElement = root
                .Descendants("Attribute")
                .FirstOrDefault(x => (string)x.Attribute("Name") == tagName);

            if (attributeElement != null)
            {
                return attributeElement.Value.Trim('"'); // removes extra quotes
            }
            return null;
        }

        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateVolumeViewPreset()
        {
            string fileName = @"BatchPreset.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            string folderNameR5 = @"VolumePresets";
            string folderPathR5 = FindFolder(folderNameR5, baseFolderPath);
            if (!File.Exists(filePath) && Directory.Exists(folderPathR5) == false)
            {
                Helper.WriteLog(iniLogFilePath, "VolumePresets file does not exist: " + filePath);
                CreateOrUpdateIniFile(iniFilePath, "Volume View", "Preset Name", "NA");
                return;
            }
            try
            {
                if (File.Exists(filePath))
                {
                    string fileContent = File.ReadAllText(filePath);
                    var value = string.Join(",", GetAllPresetNamesForVolumeView(fileContent));
                    if (string.IsNullOrEmpty(value))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "Volume View", "Preset Name", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "Volume View", "Preset Name", value);
                    }
                }
                else if (Directory.Exists(folderPathR5))
                {
                    string value = GetComposeNamesFromFolder(folderPathR5);
                    if (string.IsNullOrEmpty(value))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "Volume View", "Preset Name", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "Volume View", "Preset Name", value);
                    }
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error processing Volume View presets.");
                if (GetValueFromIni(iniFilePath, "Volume View", "Preset Name") == null)
                {
                    CreateOrUpdateIniFile(iniFilePath, "Volume View", "Preset Name", "NA");
                }
                return;
            }
        }
        private string GetComposeNamesFromFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");

            var xmlFiles = Directory.GetFiles(folderPath, "*.xml", SearchOption.TopDirectoryOnly);
            var composeNames = new List<string>();

            foreach (var file in xmlFiles)
            {
                try
                {
                    XDocument doc = XDocument.Load(file);
                    var nameElement = doc.Descendants("Name").FirstOrDefault();

                    if (nameElement != null)
                    {
                        composeNames.Add(nameElement.Value.Trim());
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading file {file}: {ex.Message}");
                    // Optional: continue reading others even if one fails
                }
            }

            return string.Join(",", composeNames);
        }
        private IEnumerable<string> GetAllPresetNamesForVolumeView(string configXml)
        {
            var presetNames = new List<string>();

            try
            {
                var configDoc = XDocument.Parse(configXml);

                // Extract the inner XML string from the "value" attribute of all Entry elements
                var values = configDoc.Root?
                    .Elements("Entry")
                    .Select(e => e.Attribute("value")?.Value)
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .ToList();

                if (values == null || values.Count == 0)
                    return presetNames;

                foreach (var value in values)
                {
                    // Clean BOM
                    var cleanedValue = value.Trim('\uFEFF');

                    // Parse inner XML
                    var innerDoc = XDocument.Parse(cleanedValue);

                    XNamespace ns = "Philips.Platform.Viewing";

                    // There might be multiple BatchPreset elements, so select all PresetName elements
                    var names = innerDoc
                        .Root?
                        .Elements(ns + "BatchPreset")
                        .Select(bp => bp.Element(ns + "PresetName")?.Value)
                        .Where(name => !string.IsNullOrEmpty(name));

                    if (names != null)
                        presetNames.AddRange(names);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing XML: {ex.Message}");
            }

            return presetNames;
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreatePicturePlusPreset()
        {
            //string filePath = $@"{configurationFolderLocation}\site\\PicturePlusPresets\Pictureplus.xml";
            string fileName = "Pictureplus.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            string fileName2 = @"v_pictureplus_package_profile.xml";
            string filePath2 = FindFile(fileName2, baseFolderPath);
            if (!File.Exists(filePath) && !File.Exists(filePath2))
            {
                Helper.WriteLog(iniLogFilePath, "PicturePlusPresets file does not exist: " + filePath);
                CreateOrUpdateIniFile(iniFilePath, "PicturePlus", "Preset Name", "NA");
                return;
            }
            if (File.Exists(filePath))
            {
                try
                {
                    string value = ExtractPresetNames(filePath);
                    if (string.IsNullOrEmpty(value))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PicturePlus", "Preset Name", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PicturePlus", "Preset Name", value);
                    }
                    return;
                }
                catch (Exception ex)
                {
                    Helper.WriteLog(iniLogFilePath, $"Error processing preset names: {ex.Message}");
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PicturePlus", "Preset Name")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PicturePlus", "Preset Name", "NA");
                    }
                    return;
                }
            }
            if (File.Exists(filePath2))
            {
                try
                {
                    string value = ExtractPresetNamesR5(filePath2);
                    if (string.IsNullOrEmpty(value))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PicturePlus", "Preset Name", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PicturePlus", "Preset Name", value);
                    }
                    return;
                }
                catch (Exception ex)
                {
                    Helper.WriteLog(iniLogFilePath, $"Error processing preset names: {ex.Message}");
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PicturePlus", "Preset Name")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PicturePlus", "Preset Name", "NA");
                    }
                    return;
                }
            }
        }
        private string ExtractPresetNamesR5(string filePath)
        {
            XDocument doc = XDocument.Load(filePath);

            var names = doc.Descendants("DataObject")
                .Where(d => (string)d.Attribute("ObjectType") == "Preset")
                .SelectMany(d => d.Elements("Attribute"))
                .Where(a => (string)a.Attribute("Name") == "Name")
                .Select(a => a.Value.Trim('"')) // Remove surrounding quotes
                .ToList();

            return string.Join(",", names);
        }
        private string ExtractPresetNames(string filePath)
        {
            // Load outer XML
            XDocument outerXml = XDocument.Load(filePath);

            // Get the inner XML string from Entry element
            var innerXmlEncoded = outerXml.Descendants("Entry")
                .Where(e => (string)e.Attribute("key") == "PicturePlusPresets")
                .Select(e => (string)e.Attribute("value"))
                .FirstOrDefault();

            if (string.IsNullOrWhiteSpace(innerXmlEncoded))
                return "";

            // Clean the inner XML by removing potential BOM and leading quotes
            innerXmlEncoded = innerXmlEncoded.Trim('\"', '\uFEFF');

            // Parse the inner XML
            XDocument innerDoc = XDocument.Parse(innerXmlEncoded);

            // Handle namespaces
            XNamespace ns = "Philips.Platform.DataModels.PersistentModels";

            // Extract all <PresetName> values
            var presetNames = innerDoc.Descendants(ns + "PresetName")
                                      .Select(e => e.Value.Trim())
                                      .ToList();

            return string.Join(",", presetNames);
        }

        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreateSpectroViewPreset()
        {
            //string folderPath = $@"{configurationFolderLocation}\site\\spectro";
            string folderName = "spectro";
            string folderPath = FindFolder(folderName, baseFolderPath);
            string value = "";
            if (Directory.Exists(folderPath) == false)
            {
                Helper.WriteLog(iniLogFilePath, "Spectroview folder does not exist: " + folderPath);
                CreateOrUpdateIniFile(iniFilePath, "Spectroview", "Preset Name", "NA");
                return;
            }

            try
            {
                string[] allPresetNames = GetPicturePlusPresetNamesFromFolder(folderPath);
                value = string.Join(",", allPresetNames.Where(name => !string.IsNullOrWhiteSpace(name)));
                if (string.IsNullOrEmpty(value))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Spectroview", "Preset Name", "NA");
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "Spectroview", "Preset Name", value);
                }
                return;
            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, $"Error processing preset names: {ex.Message}");
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "Spectroview", "Preset Name")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Spectroview", "Preset Name", "NA");
                }
                return;
            }
        }
        private string[] GetPicturePlusPresetNamesFromFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");

            var allPresetNames = new List<string>();

            // You can filter by extension, e.g. *.xml, or just all files
            var files = Directory.GetFiles(folderPath, "*.xml", SearchOption.TopDirectoryOnly);

            foreach (var file in files)
            {
                try
                {
                    //string fileContent = File.ReadAllText(file);
                    var names = GetAllPresetXmlValues(file);
                    allPresetNames.Add(names);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to process file {file}: {ex.Message}");
                }
            }

            return allPresetNames.ToArray();
        }
        private string GetAllPresetXmlValues(string filePath)
        {

            if (!File.Exists(filePath))
            {
                Console.WriteLine("File not found.");
                return null;
            }

            string fileContent = File.ReadAllText(filePath);

            // Find all <script name="...">
            MatchCollection matches = Regex.Matches(fileContent, @"<script\s+name\s*=\s*""([^""]+)""", RegexOptions.IgnoreCase);

            if (matches.Count > 0)
            {
                var scriptNames = matches.Cast<Match>()
                                         .Select(m => m.Groups[1].Value)
                                         .ToList();

                string result = string.Join(",", scriptNames);

                Console.WriteLine("Comma-separated script names:");
                Console.WriteLine(result);
                return result;
            }
            else
            {
                Console.WriteLine("No <script name=\"...\"> found in the file.");
                return null;
            }
        }

        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreateFmriPreset()
        {
            string fileName = "Fmri.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            string fileName2 = "v_rtfmri_package_profile.xml";
            string filePath2 = FindFile(fileName2, baseFolderPath);
            string value = "";
            if (!File.Exists(filePath) && !File.Exists(filePath2))
            {
                CreateOrUpdateIniFile(iniFilePath, "IViewBOLD", "Preset Name", "NA");
                return;
            }
            if (File.Exists(filePath))
            {
                try
                {
                    value = GetIviewBoldValues(filePath);
                    if (string.IsNullOrEmpty(value))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "IViewBOLD", "Preset Name", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "IViewBOLD", "Preset Name", value);
                    }
                }
                catch (Exception ex)
                {
                    Helper.WriteLog(iniLogFilePath, $"Error processing preset names: {ex.Message}");
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "IViewBOLD", "Preset Name")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "IViewBOLD", "Preset Name", "NA");
                    }
                }
                return;
            }
            if (File.Exists(filePath2))
            {
                try
                {
                    value = GetIviewBoldValuesR5(filePath2);
                    if (string.IsNullOrEmpty(value))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "IViewBOLD", "Preset Name", "NA");
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "IViewBOLD", "Preset Name", value);
                    }
                }
                catch (Exception ex)
                {
                    Helper.WriteLog(iniLogFilePath, $"Error processing preset names: {ex.Message}");
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "IViewBOLD", "Preset Name")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "IViewBOLD", "Preset Name", "NA");
                    }
                }
                return;
            }
        }
        private string GetIviewBoldValues(string xmlPath)
        {
            XDocument doc = XDocument.Load(xmlPath);

            // Get all <ParadigmPreference> elements and extract their <Name> child
            List<string> names = doc.Descendants()
                                    .Where(e => e.Name.LocalName == "ParadigmPreference")
                                    .Select(e => e.Element(e.Name.Namespace + "Name")?.Value)
                                    .Where(name => !string.IsNullOrWhiteSpace(name))
                                    .ToList();

            return string.Join(",", names);
        }

        private string GetIviewBoldValuesR5(string xmlFilePath)
        {
            /*string fileName = "Fmri.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            string fileName2 = "v_rtfmri_package_profile.xml";
            string filePath2 = FindFile(fileName2, baseFolderPath);*/
            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);

                var paradigmNames = doc.Descendants("Attribute")
                    .Where(attr => (string)attr.Attribute("Name") == "ParadigmName")
                    .Select(attr => attr.Value.Trim('"').Trim())
                    .ToList();

                return string.Join(",", paradigmNames);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading XML: " + ex.Message);
                return string.Empty;
            }
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreatePermiabilityPreset()
        {
            //string folderPath = $@"{configurationFolderLocation}\site\PermeabilityPresets";
            string folderName = "PermeabilityPresets";
            string folderPath = FindFolder(folderName, baseFolderPath);
            if (!Directory.Exists(folderPath))
            {
                Helper.WriteLog(iniLogFilePath, "PermeabilityPresets folder does not exist: " + folderPath);
                CreateOrUpdateIniFile(iniFilePath, "Permeability", "Preset Name", "NA");
                return;
            }
            string value = "";
            try
            {
                string[] allPresetNames = GetAllPermeabilityPresetNamesFromFolder(folderPath);
                value = string.Join(",", allPresetNames.Where(name => !string.IsNullOrWhiteSpace(name)));
                if (string.IsNullOrEmpty(value))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Permeability", "Preset Name", "NA");
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "Permeability", "Preset Name", value);
                }
                CreateOrUpdateIniFile(iniFilePath, "Permeability", "Preset Count", allPresetNames.Length.ToString());
            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, $"Error processing preset names: {ex.Message}");
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "Permeability", "Preset Name")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Permeability", "Preset Name", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "Permeability", "Preset Count")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Permeability", "Preset Name", "NA");
                }
                return;
            }
        }
        private string[] GetAllPermeabilityPresetNamesFromFolder(string folderPath)
        {
            var allNames = new List<string>();
            var files = Directory.GetFiles(folderPath, "*.xml");

            foreach (var file in files)
            {
                try
                {
                    string content = File.ReadAllText(file);
                    var names = ExtractPermeabilityPresetNames(content);
                    allNames.AddRange(names);
                }
                catch
                {
                    // Optionally log file-level errors
                }
            }

            return allNames.ToArray();
        }
        private List<string> ExtractPermeabilityPresetNames(string xmlContent)
        {
            var names = new List<string>();

            try
            {
                var doc = XDocument.Parse(xmlContent);
                var presets = doc.Descendants("PermeabilityPreset");

                foreach (var preset in presets)
                {
                    var nameElement = preset.Element("Name");
                    if (nameElement != null && !string.IsNullOrWhiteSpace(nameElement.Value))
                    {
                        names.Add(nameElement.Value.Trim());
                    }
                }
            }
            catch
            {
                // Optionally handle malformed XML
            }

            return names;
        }

        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreatePrintSettingsPreset()
        {
            //string folderPath = $@"{configurationFolderLocation}\site\PrintPresets";
            string folderName = "PrintPresets";
            string folderPath = FindFolder(folderName, baseFolderPath);
            string fileName = @"protocol.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            if (!Directory.Exists(folderPath) && !File.Exists(filePath))
            {
                Helper.WriteLog(iniLogFilePath, "PrintPresets folder does not exist and protocol.xml file not found");
                CreateOrUpdateIniFile(iniFilePath, "PrintPresets", "Preset Name", "NA");
                return;
            }
            List<string> results = new List<string>();
            if (Directory.Exists(folderPath))
            {
                foreach (var file in Directory.GetFiles(folderPath, "*.xml"))
                {
                    try
                    {
                        results.Add(GetPrintProtocolName(file));
                        string value = string.Join("|", results.Where(name => !string.IsNullOrWhiteSpace(name)));
                        if (string.IsNullOrEmpty(value))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "PrintPresets", "Preset Name", "NA");
                        }
                        else
                        {
                            CreateOrUpdateIniFile(iniFilePath, "PrintPresets", "Preset Name", value);
                        }
                        return;
                    }
                    catch (Exception ex)
                    {
                        Helper.WriteLog(iniLogFilePath, $"Error parsing {file}: {ex.Message}");
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PrintPresets", "Preset Name")))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "PrintPresets", "Preset Name", "NA");
                        }
                        return;
                    }
                }
            }
            if (File.Exists(filePath))
            {
                try
                {
                    string value = GetCustomProtocolNames(filePath);
                    if (value.Length > 0)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrintPresets", "Preset Name", value);
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrintPresets", "Preset Name", "NA");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing {filePath}: {ex.Message}");
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PrintPresets", "Preset Name")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrintPresets", "Preset Name", "NA");
                    }
                    return;
                }
            }
        }
        private string GetCustomProtocolNames(string filePath)
        {
            if (!File.Exists(filePath))
                return "NA";

            try
            {
                string xmlContent = File.ReadAllText(filePath);

                var doc = XDocument.Parse(xmlContent);

                var names = doc.Descendants("Protocol")
                               .Select(p => p.Element("Name")?.Value?.Trim())
                               .Where(name => !string.IsNullOrEmpty(name))
                               .Select(name => $"Not Specified,{name}");

                return string.Join("|", names);
            }
            catch
            {
                return "NA";
            }
        }
        private string GetPrintProtocolName(string xmlFilePath)
        {
            XDocument doc = XDocument.Load(xmlFilePath);

            var protocolEntry = doc.Descendants("Entry")
                                   .FirstOrDefault(e => (string)e.Attribute("key") == "ProtocolName");
            var protocolCategory = doc.Descendants("Entry")
                                   .FirstOrDefault(e => (string)e.Attribute("key") == "Category");
            if (protocolEntry != null && protocolCategory == null)
            {
                string finalName = $"{ExtractValue(protocolCategory.Attribute("value").ToString())},Not Specified";
                return finalName;
            }
            else
            {
                string finalName = $"{ExtractValue(protocolCategory.Attribute("value").ToString())},{ExtractValue(protocolEntry.Attribute("value").ToString())}";
                return finalName;
            }
        }
        private string ExtractValue(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            int start = input.IndexOf("value=\"", System.StringComparison.OrdinalIgnoreCase);
            if (start == -1)
                return input; // no 'value=' found, return original

            start += "value=\"".Length;
            int end = input.IndexOf('"', start);
            if (end == -1)
                return input; // no ending quote found, return original

            return input.Substring(start, end - start);
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreateContrastPreset()
        {
            //string filePath = $@"{configurationFolderLocation}\site\ContrastPresets.xml";
            string fileName = @"ContrastPresets.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(filePath))
            {
                Helper.WriteLog(iniLogFilePath, "Contrast Presets XML file not found: " + filePath);
                CreateOrUpdateIniFile(iniFilePath, "Contrast", "Preset Name", "NA");
                return;
            }
            string value = "";
            try
            {
                value = GetPresetName(filePath);
                if (string.IsNullOrEmpty(value))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Contrast", "Preset Name", "NA");
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "Contrast", "Preset Name", value);
                }

            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, "Error reading Contrast Presets XML: " + ex.Message);
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "Contrast", "Preset Name")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Contrast", "Preset Name", "NA");
                }
                return;
            }
        }
        private string GetPresetName(string xmlFilePath)
        {
            if (!File.Exists(xmlFilePath))
                return "File not found.";

            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);

                var presetNames = doc.Descendants("Preset")
                                     .Select(p => (string)p.Attribute("Name"))
                                     .Where(name => !string.IsNullOrWhiteSpace(name))
                                     .ToList();

                return string.Join(",", presetNames);
            }
            catch (Exception ex)
            {
                return $"Error parsing XML: {ex.Message}";
            }
        }

        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreateImageOrientationValues()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\presets.xml";
            string fileName = "presets.xml";
            string xmlPath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(xmlPath))
            {
                Helper.WriteLog(iniLogFilePath, "File not found: " + xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "Image Orientation", "Anatomy Name", "NA");
                return;
            }
            XDocument doc = XDocument.Load(xmlPath);

            try
            {
                string[] anatomies = doc.Descendants("Group")
                .Where(g => (string)g.Attribute("Name") == "DefaultNew")
                .Descendants("Anatomy")
                .Select(a => a.Value)
                .ToArray();
                string value = string.Join(",", anatomies.Where(name => !string.IsNullOrWhiteSpace(name)));
                if (string.IsNullOrEmpty(value))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Image Orientation", "Anatomy Name", "NA");
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "Image Orientation", "Anatomy Name", value);
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error reading anatomies from XML: " + xmlPath);
                if (GetValueFromIni(iniFilePath, "Image Orientation", "Anatomy Name") == "")
                {
                    CreateOrUpdateIniFile(iniFilePath, "Image Orientation", "Anatomy Name", "NA");
                }
            }
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateRISConfigValue()
        {
            CreateOrUpdateIniFile(iniFilePath, "RIS", "RIS Code", "NA");
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateSmartDBConfigValues()
        {
            //string basePath = $@"{configurationFolderLocation}\site\smart";
            string folderName = "smart";
            string basePath = FindFolder(folderName, baseFolderPath);
            if (!Directory.Exists(basePath))
            {
                Helper.WriteLog(iniLogFilePath, "SmartDB folder does not exist: " + basePath);
                CreateOrUpdateIniFile(iniFilePath, "SmartDB", "Folder Name", "NA");
                return;
            }
            try
            {
                string[] allFolders = Directory.GetDirectories(basePath)
                        .Select(Path.GetFileName)
                        .ToArray();
                string value = string.Join(",", allFolders.Where(name => !string.IsNullOrWhiteSpace(name)));
                if (string.IsNullOrEmpty(value))
                {
                    CreateOrUpdateIniFile(iniFilePath, "SmartDB", "Folder Name", "NA");
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "SmartDB", "Folder Name", value);
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Failed to read directories from: " + basePath);
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "SmartDB", "Folder Name")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "SmartDB", "Folder Name", "NA");
                }
                return;
            }
        }


        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */

        private void CreateCoilConfigValue()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\p_cfg_coilsrepository.xml";
            string fileName = @"p_cfg_coilsrepository.xml";
            string fileNameforR5 = @"p_evmm_setupregistry.xml";
            string xmlPath = FindFile(fileName, baseFolderPath);
            string xmlPathforR5 = FindFile(fileNameforR5, baseFolderPath);
            string[] allFileName = {
                    "MC-MAI",
                    "Animal",
                    "Breast",
                    "C1",
                    "C3",
                    "C4",
                    "HRTorsoCardiacA",
                    "HRTorsoCardiacP",
                    "Carotid",
                    "E1",
                    "Endo",
                    "Endo-Rectal",
                    "FootAnkleKnee",
                    "Hand-Wrist",
                    "H-Head",
                    "Head",
                    "HIFU-SENSE-3",
                    "HIFU-Pelvis",
                    "HIFUSmallAnimal",
                    "HIFU-Window",
                    "Knee-Foot",
                    "Knee",
                    "LMT-NeoBody8",
                    "LMT-NeoFlex4",
                    "LMT-NeoHead8",
                    "Micro-23",
                    "Micro-47",
                    "Smart Fit MSK L",
                    "Neck-Quad",
                    "NORAS-AntHead4",
                    "NORAS-PosHead4",
                    "R1",
                    "SENSE-Ft/Ankle8",
                    "SENSE-Breast-4",
                    "SENSE-Breast16M",
                    "SENSE-Breast-7",
                    "SENSE-Breast-7M",
                    "SENSE GPFlex8 L",
                    "SENSE-MSK-M-8",
                    "SENSE-Head-6",
                    "SENSE-Head-8",
                    "SENSE-Knee-8",
                    "SENSE-Knee-16",
                    "SENSE-NV-16",
                    "SENSE-NV-8",
                    "SENSE-Ped-BodyC",
                    "SENSE-Ped-HeadS",
                    "SENSE-Shoulder4",
                    "SENSE-Shoulder8",
                    "SENSE-SmallExt8",
                    "SENSE-Spine-15",
                    "SENSE-Wrist-4",
                    "SENSE-Wrist-8",
                    "SENSE-XL-Torso",
                    "SENSEXL2A-Torso",
                    "SENSEXL2P-Torso",
                    "SENSE-FI-L",
                    "SENSE-FI-M",
                    "SFI-R",
                    "SMC-MAI",
                    "SMC-Medrad",
                    "SMC-MRI-D",
                    "SMC-USA-I",
                    "SENSE-Body",
                    "SENSE-Cardiac",
                    "SENSE-Flex-L",
                    "SENSE-Flex-M",
                    "SENSE-Flex-S",
                    "SENSE-Head/Neck",
                    "Syn-Pediatric",
                    "SENSE-PV",
                    "SENSE-Spine",
                    "Test1",
                    "Test2",
                    "Test3",
                    "TMJ-Left",
                    "TMJ-Right",
                    "dStream Interface",
                    "dS Anterior",
                    "Q-Body",
                    "DCP",
                    "dS SmallExtr 16",
                    "dS Flex L",
                    "dS Flex M",
                    "dS Flex S",
                    "dS FootAnkle 16",
                    "dS HiRes HandWrist 16",
                    "HIFU-dStream Interface",
                    "HIFU-SENSE",
                    "Imricor catheters",
                    "Insightec FUS Brain Coil",
                    "dS LMT-NeoHeadSpine 16",
                    "dS LMT-NeoBody 12",
                    "dS LMT-NeoFlex 4",
                    "dS LMT-NeoHead 16",
                    "dS LMT-NeoHead 8",
                    "dS LMT-NeoSpine 8",
                    "dS Micro 23",
                    "dS Micro 47",
                    "MR-OR dS Interface",
                    "dS MSK M",
                    "dS MSK S",
                    "dS HeadNoras 8",
                    "dS Base",
                    "dS Head",
                    "dS HeadNeck",
                    "dS Posterior",
                    "dS FootAnkle 8ch",
                    "dS Breast 16ch",
                    "dS Breast 7ch",
                    "dS Knee 8ch",
                    "dS Knee 16ch",
                    "dS Ped. TorsoCardiac 8ch",
                    "dS Ped. HeadSpine 8ch",
                    "dS Shoulder 8ch",
                    "dS SmallExtr 8ch",
                    "dS Wrist 8ch",
                    "dS Sentinelle Breast 10",
                    "dS Sentinelle Breast 16",
                    "dS Sentinelle Breast 2",
                    "Smart Fit Shoulder",
                    "dS Shoulder 16",
                    "Test1-irf",
                    "dS Research Interface",
                    "Smart Fit TorsoCardiac",
                    "dS TorsoCardiac"
                };
            if (!File.Exists(xmlPath) && !File.Exists(xmlPathforR5))
            {
                Helper.WriteLog(iniLogFilePath, "Coil configuration file not found: " + xmlPath);
                foreach (string file in allFileName)
                {
                    CreateOrUpdateIniFile(iniFilePath, "Coil Administration", file, "NA");
                }
                return;
            }

            if (File.Exists(xmlPath))
            {
                try
                {
                    Dictionary<string, string> coilUINameWithISEnabled = ExtractCoilUINameWithISEnabled(xmlPath);
                    foreach (var coil in coilUINameWithISEnabled)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "Coil Administration", coil.Key, coil.Value);
                    }
                    return;
                }
                catch (Exception ex)
                {
                    Helper.WriteLog(iniLogFilePath, $"{ex.Message}" + xmlPath);
                    foreach (string file in allFileName)
                    {
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "Coil Administration", file)))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "Coil Administration", file, "NA");
                        }
                    }
                }
            }
            else
            {
                try
                {
                    Dictionary<string, string> coilUINameWithISEnabled = ExtractCoilUINameWithISEnabledForR5(xmlPathforR5);
                    foreach (var coil in coilUINameWithISEnabled)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "Coil Administration", coil.Key, coil.Value);
                    }
                }
                catch (Exception ex)
                {
                    Helper.WriteLog(iniLogFilePath, $"{ex.Message}" + xmlPath);
                    foreach (string file in allFileName)
                    {
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "Coil Administration", file)))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "Coil Administration", file, "NA");
                        }
                    }
                }
            }
            foreach (string file in allFileName)
            {
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "Coil Administration", file)))
                {
                    CreateOrUpdateIniFile(iniFilePath, "Coil Administration", file, "NA");
                }
            }
        }

        private Dictionary<string, string> ExtractCoilUINameWithISEnabledForR5(string xmlFilePath)
        {
            XDocument doc = XDocument.Load(xmlFilePath);

            var coils = doc.Descendants("PersistentDataObject")
                .Where(x => (string)x.Attribute("ObjectType") == "Coil");

            Dictionary<string, string> coilDict = new Dictionary<string, string>();

            foreach (var coil in coils)
            {
                string coilUIName = coil.Elements("Attribute")
                    .Where(a => (string)a.Attribute("Name") == "CoilUIName")
                    .Select(a => a.Value.Trim('"'))
                    .FirstOrDefault();

                string coilEnabled = coil.Elements("Attribute")
                    .Where(a => (string)a.Attribute("Name") == "CoilEnabled")
                    .Select(a => a.Value.Trim('"'))
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(coilUIName) && !string.IsNullOrEmpty(coilEnabled))
                {
                    coilDict[coilUIName] = coilEnabled;
                }
            }

            return coilDict;
        }

        static Dictionary<string, string> ExtractCoilUINameWithISEnabled(string xmlPath)
        {
            var doc = XDocument.Load(xmlPath);
            var result = new Dictionary<string, string>();

            var properties = doc.Descendants("PROPERTY");

            foreach (var property in properties)
            {
                var coilUINameAttr = property.Elements("Attribute")
                    .FirstOrDefault(a => (string)a.Attribute("Name") == "CoilUIName");
                var isEnabledAttr = property.Elements("Attribute")
                    .FirstOrDefault(a => (string)a.Attribute("Name") == "ISEnabled");

                if (coilUINameAttr != null)
                {
                    if (isEnabledAttr != null)
                    {
                        var coilName = coilUINameAttr.Value.Trim('"');
                        var isEnabled = isEnabledAttr.Value.Trim('"');
                        result[coilName] = isEnabled.ToLower();
                    }
                    else
                    {
                        var coilName = coilUINameAttr.Value.Trim('"');
                        var isEnabled = isEnabledAttr.Value.Trim('"');
                        result[coilName] = "false";
                    }
                }
            }

            return result;
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateSystemParameterValues()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\p_cfg_scannerhwrepository.xml";
            string fileName = @"p_cfg_scannerhwrepository.xml";
            string xmlPath = FindFile(fileName, baseFolderPath);
            string fileNameForR5 = @"p_evmm_setupregistry.xml";
            string xmlPathForR5 = FindFile(fileNameForR5, baseFolderPath);
            if (!File.Exists(xmlPath) && !File.Exists(xmlPathForR5))
            {
                Helper.WriteLog(iniLogFilePath, "The specified XML file was not found: " + xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Name", "NA");
                CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Department Name", "NA");
                CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Address", "NA");
                CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Video OutType", "NA");
                CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Remote Desktop Sharing Application", "NA");
                CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Mobile System", "NA");
                CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Power Save Mode", "NA");
                return;
            }
            if (File.Exists(xmlPath))
            {
                XDocument doc = XDocument.Load(xmlPath);
                try
                {
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Name", GetAttributeValueByName(doc, "InstitutionName"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Department Name", GetAttributeValueByName(doc, "DepartmentName"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Address", GetAttributeValueByName(doc, "InstitutionAddress"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Video OutType", GetAttributeValueByName(doc, "VideoOutType"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Remote Desktop Sharing Application", GetAttributeValueByName(doc, "RemoteDesktopSharing"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Mobile System", GetAttributeValueByName(doc, "isMobileSystem"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Power Save Mode", GetAttributeValueByName(doc, "HWStandbyMode"));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading System Parameters XML: " + xmlPath);
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "InstitutionName")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Name", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "DepartmentName")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Department Name", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "InstitutionAddress")) || GetAttributeValueByNameR5(doc, "InstitutionAddress") == "NA")
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Address", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "VideoOutType")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Video OutType", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "RemoteDesktopSharing")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Remote Desktop Sharing Application", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "isMobileSystem")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Mobile System", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "HWStandbyMode")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Power Save Mode", "NA");
                    }
                    return;
                }
            }
            if (File.Exists(xmlPathForR5))
            {
                XDocument doc = XDocument.Load(xmlPathForR5);
                try
                {
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Name", GetAttributeValueByNameR5(doc, "InstitutionName"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Department Name", GetAttributeValueByNameR5(doc, "DepartmentName"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Address", GetAttributeValueByNameR5(doc, "InstitutionAddress"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Video OutType", GetAttributeValueByNameR5(doc, "VideoOutType"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Remote Desktop Sharing Application", GetAttributeValueByNameR5(doc, "RemoteDesktopSharing"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Mobile System", GetAttributeValueByNameR5(doc, "isMobileSystem"));
                    CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Power Save Mode", GetAttributeValueByNameR5(doc, "HWStandbyMode"));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading System Parameters XML: " + xmlPathForR5);
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "InstitutionName")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Name", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "DepartmentName")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Department Name", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "InstitutionAddress")) || GetAttributeValueByNameR5(doc, "InstitutionAddress") == "NA")
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Institution Address", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "VideoOutType")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Video OutType", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "RemoteDesktopSharing")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Remote Desktop Sharing Application", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "isMobileSystem")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Mobile System", "NA");
                    }
                    if (string.IsNullOrEmpty(GetAttributeValueByNameR5(doc, "HWStandbyMode")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Parameters", "Power Save Mode", "NA");
                    }
                    return;
                }
            }
        }

        private string GetAttributeValueByNameR5(XDocument doc, string attributeName)
        {

            // List of relevant ROID/ObjectType combinations to search in order
            var targets = new[]
            {
            new { ROID = "D0System", ObjectType = "System" },
            new { ROID = "D0VideoOut", ObjectType = "VideoOut" }
            };

            foreach (var target in targets)
            {
                try
                {
                    var obj = doc.Descendants("PersistentDataObject")
                    .FirstOrDefault(p =>
                        (string)p.Attribute("ROID") == target.ROID &&
                        (string)p.Attribute("ObjectType") == target.ObjectType);

                    if (obj != null)
                    {
                        var attr = obj.Elements("Attribute")
                            .FirstOrDefault(a => (string)a.Attribute("Name") == attributeName);

                        if (attr != null)
                        {
                            return attr.Value.Trim('"');
                        }
                    }
                }
                catch
                {
                    return "NA";
                }
            }

            return "NA"; // not found in any target
        }

        private string GetAttributeValueByName(XDocument xmlFilePath, string attributeName)
        {

            var element = xmlFilePath.Descendants("Attribute")
                             .FirstOrDefault(e => (string)e.Attribute("Name") == attributeName);

            return element != null ? element.Value.Trim('"') : "NA";
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateDVDBurnerConfigValue()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\p_cfg_scannerhwrepository.xml";
            string fileName = @"p_cfg_scannerhwrepository.xml";
            string xmlPath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(xmlPath))
            {
                Helper.WriteLog(iniLogFilePath, "The specified XML file was not found: " + xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "DvdPCAvailable", "NA");
                CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "VerifyAfterBurn", "NA");
                CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "SupportedMediaType", "NA");
                return;
            }
            try
            {
                XDocument doc = XDocument.Load(xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "DvdPCAvailable", GetAttributeValueByName(doc, "DvdPcAvailable"));
                CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "VerifyAfterBurn", GetAttributeValueByName(doc, "VerifyAfterBurn"));
                CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "SupportedMediaType", GetAttributeValueByName(doc, "SupportedMediaTypes"));
            }
            catch (Exception ex)
            {
                XDocument doc = XDocument.Load(xmlPath);
                Helper.WriteLog(iniLogFilePath, "Error reading DVD Burner XML: " + ex.Message);
                if (string.IsNullOrEmpty(GetAttributeValueByName(doc, "DvdPcAvailable")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "DvdPCAvailable", "NA");
                }
                if (string.IsNullOrEmpty(GetAttributeValueByName(doc, "VerifyAfterBurn")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "VerifyAfterBurn", "NA");
                }
                if (string.IsNullOrEmpty(GetAttributeValueByName(doc, "SupportedMediaTypes")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "DVD Burner", "SupportedMediaType", "NA");
                }
                return;
            }
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateScannerHardwareConfigValue()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\p_cfg_scannerhwrepository.xml";
            string fileName = "p_cfg_scannerhwrepository.xml";
            string xmlPath = FindFile(fileName, baseFolderPath);
            string fileNameR5 = @"p_evmm_setupregistry.xml";
            string xmlPathR5 = FindFile(fileNameR5, baseFolderPath);
            if (!File.Exists(xmlPath) && !File.Exists(xmlPathR5))
            {
                Helper.WriteLog(iniLogFilePath, "The specified XML file was not found: " + xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "MN RF Amplifier Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "B1 Field System", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Auxiliary Connector", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Coil Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Switch Box Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Amplifier Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Interface Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Bulk Board Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Frontend Interface", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "1HiRFReceivers", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Cover Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet RMMU Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Display", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "B0 Homogeneity Booster Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Shim System Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "High Order Shim Power Supply", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Acquisition System", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Docking Unit Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Patient Support System", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Patient Interface Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "ECG Module", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "PPU Support", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Smoke Detector", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Compressor", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Body Phantom Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Vital Eye", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of MN transmitters", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Power Supply Unit", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Audio Module", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Fan Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Coolers Cabinet", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Das Cabinet", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Exam Room System Control Unit", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Table Top Extender Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Bluetooth", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Miscellaneous Box Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of 1H transmit (TX) Channels", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Max MN Synergy Channels", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of MN receive (RX) Channels", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of 1H receive (RX) Channels", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Headset", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Music Routing", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Serial Number", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "RF Amplifier Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Respiratory Option", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Automatic Transfer Switch Type", "NA");
                CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "RT Positioning System", "NA");
                return;
            }
            if (File.Exists(xmlPath))
            {
                try
                {
                    XDocument doc = XDocument.Load(xmlPath);
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "MN RF Amplifier Type", GetAttributeValueByName(doc, "MNAmplifierType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "B1 Field System", GetAttributeValueByName(doc, "B1FieldSystem"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Auxiliary Connector", GetAttributeValueByName(doc, "AuxiliaryConnectorTRCoil"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Coil Type", GetAttributeValueByName(doc, "GradientCoilType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Switch Box Type", GetAttributeValueByName(doc, "GradientSwitchType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Amplifier Type", GetAttributeValueByName(doc, "GradientAmplifierType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Interface Type", GetAttributeValueByName(doc, "GradientInterfaceType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Bulk Board Type", GetAttributeValueByName(doc, "BulkBoardType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Frontend Interface", GetAttributeValueByName(doc, "FrontendInterface"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "1HiRFReceivers", GetAttributeValueByName(doc, "HNetworkReceivers"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Cover Type", GetAttributeValueByName(doc, "CoverType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Type", GetAttributeValueByName(doc, "MagnetType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet RMMU Type", GetAttributeValueByName(doc, "RMMUType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Display", GetAttributeValueByName(doc, "MagnetDisplayType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "B0 Homogeneity Booster Type", GetAttributeValueByName(doc, "B0HomogeneityBoosterType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Shim System Type", GetAttributeValueByName(doc, "ShimSystemType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "High Order Shim Power Supply", GetAttributeValueByName(doc, "HighOrderShimPowerSupply"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Acquisition System", GetAttributeValueByName(doc, "AcquisitionSystemType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Docking Unit Type", GetAttributeValueByName(doc, "DockingUnitType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Patient Support System", GetAttributeValueByName(doc, "PatientSupportType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Patient Interface Type", GetAttributeValueByName(doc, "PatientInterfaceType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "ECG Module", GetAttributeValueByName(doc, "ECGType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "PPU Support", GetAttributeValueByName(doc, "PPUType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Smoke Detector", GetAttributeValueByName(doc, "SmokeDetector"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Compressor", GetAttributeValueByName(doc, "Compressor"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Body Phantom Type", GetAttributeValueByName(doc, "BodyPhantomType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Vital Eye", GetAttributeValueByName(doc, "VitalEye"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of MN transmitters", GetAttributeValueByName(doc, "NrOfMNTransmitters"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Power Supply Unit", GetAttributeValueByName(doc, "PowerSupplyUnit"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Audio Module", GetAttributeValueByName(doc, "AudioModule"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Fan Type", GetAttributeValueByName(doc, "FanType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Coolers Cabinet", GetAttributeValueByName(doc, "CoolersCabinet"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Das Cabinet", GetAttributeValueByName(doc, "DasCabinet"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Exam Room System Control Unit", GetAttributeValueByName(doc, "XRUIType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Table Top Extender Type", GetAttributeValueByName(doc, "TableTopExtenderType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Bluetooth", GetAttributeValueByName(doc, "BlueTooth"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Miscellaneous Box", GetAttributeValueByName(doc, "MiscellaneousBoxType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of 1H transmit (TX) Channels", GetAttributeValueByName(doc, "NrOf1HTransmitters"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Max MN Synergy Channels", GetAttributeValueByName(doc, "MaxMNSynergyChannels"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of MN receive (RX) Channels", GetAttributeValueByName(doc, "NrOfMNReceivers"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of 1H receive (RX) Channels", GetAttributeValueByName(doc, "NrOf1HReceivers"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Headset", GetAttributeValueByName(doc, "HeadsetType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Music Routing", GetAttributeValueByName(doc, "MusicRouting"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Serial Number", GetAttributeValueByName(doc, "MagnetRevisionLevel"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "RF Amplifier Type", GetAttributeValueByName(doc, "RFAmplifierType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Respiratory Option", GetAttributeValueByName(doc, "RESPType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Automatic Transfer Switch Type", GetAttributeValueByName(doc, "ATSModel"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "RT Positioning System", GetAttributeValueByName(doc, "RTPSType"));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading Scanner Hardware XML: " + xmlPath);
                    return;
                }
            }
            if (File.Exists(xmlPathR5))
            {
                try
                {
                    XDocument doc = XDocument.Load(xmlPathR5);
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "MN RF Amplifier Type", GetAttributeValueByNameR5Scanner(doc, "MNAmplifierType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "B1 Field System", GetAttributeValueByNameR5Scanner(doc, "B1FieldSystem"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Auxiliary Connector", GetAttributeValueByNameR5Scanner(doc, "AuxiliaryConnectorTRCoil"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Coil Type", GetAttributeValueByNameR5Scanner(doc, "GradientCoilType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Switch Box Type", GetAttributeValueByNameR5Scanner(doc, "GradientSwitchType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Amplifier Type", GetAttributeValueByNameR5Scanner(doc, "GradientAmplifierType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Gradient Interface Type", GetAttributeValueByNameR5Scanner(doc, "GradientInterfaceType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Bulk Board Type", GetAttributeValueByNameR5Scanner(doc, "BulkBoardType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Frontend Interface", GetAttributeValueByNameR5Scanner(doc, "FrontendInterface"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "1HiRFReceivers", GetAttributeValueByNameR5Scanner(doc, "HNetworkReceivers"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Cover Type", GetAttributeValueByNameR5Scanner(doc, "CoverType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Type", GetAttributeValueByNameR5Scanner(doc, "MagnetType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet RMMU Type", GetAttributeValueByNameR5Scanner(doc, "RMMUType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Display", GetAttributeValueByNameR5Scanner(doc, "MagnetDisplayType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "B0 Homogeneity Booster Type", GetAttributeValueByNameR5Scanner(doc, "B0HomogeneityBoosterType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Shim System Type", GetAttributeValueByNameR5Scanner(doc, "ShimSystemType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "High Order Shim Power Supply", GetAttributeValueByNameR5Scanner(doc, "HighOrderShimPowerSupply"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Acquisition System", GetAttributeValueByNameR5Scanner(doc, "AcquisitionSystemType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Docking Unit Type", GetAttributeValueByNameR5Scanner(doc, "DockingUnitType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Patient Support System", GetAttributeValueByNameR5Scanner(doc, "PatientSupportType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Patient Interface Type", GetAttributeValueByNameR5Scanner(doc, "PatientInterfaceType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "ECG Module", GetAttributeValueByNameR5Scanner(doc, "ECGType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "PPU Support", GetAttributeValueByNameR5Scanner(doc, "PPUType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Smoke Detector", GetAttributeValueByNameR5Scanner(doc, "SmokeDetector"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Compressor", GetAttributeValueByNameR5Scanner(doc, "Compressor"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Body Phantom Type", GetAttributeValueByNameR5Scanner(doc, "BodyPhantomType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Vital Eye", GetAttributeValueByNameR5Scanner(doc, "VitalEye"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of MN transmitters", GetAttributeValueByNameR5Scanner(doc, "NrOfMNTransmitters"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Power Supply Unit", GetAttributeValueByNameR5Scanner(doc, "PowerSupplyUnit"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Audio Module", GetAttributeValueByNameR5Scanner(doc, "AudioModule"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Fan Type", GetAttributeValueByNameR5Scanner(doc, "FanType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Coolers Cabinet", GetAttributeValueByNameR5Scanner(doc, "CoolersCabinet"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Das Cabinet", GetAttributeValueByNameR5Scanner(doc, "DasCabinet"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Exam Room System Control Unit", GetAttributeValueByNameR5Scanner(doc, "XRUIType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Table Top Extender Type", GetAttributeValueByNameR5Scanner(doc, "TableTopExtenderType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Bluetooth", GetAttributeValueByNameR5Scanner(doc, "BlueTooth"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Miscellaneous Box", GetAttributeValueByNameR5Scanner(doc, "MiscellaneousBoxType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of 1H transmit (TX) Channels", GetAttributeValueByNameR5Scanner(doc, "NrOf1HTransmitters"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Max MN Synergy Channels", GetAttributeValueByNameR5Scanner(doc, "MaxMNSynergyChannels"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of MN receive (RX) Channels", GetAttributeValueByNameR5Scanner(doc, "NrOfMNReceivers"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Number of 1H receive (RX) Channels", GetAttributeValueByNameR5Scanner(doc, "NrOf1HReceivers"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Headset", GetAttributeValueByNameR5Scanner(doc, "HeadsetType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Music Routing", GetAttributeValueByNameR5Scanner(doc, "MusicRouting"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Magnet Serial Number", GetAttributeValueByNameR5Scanner(doc, "MagnetRevisionLevel"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "RF Amplifier Type", GetAttributeValueByNameR5Scanner(doc, "RFAmplifierType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Respiratory Option", GetAttributeValueByNameR5Scanner(doc, "RESPType"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "Automatic Transfer Switch Type", GetAttributeValueByNameR5Scanner(doc, "ATSModel"));
                    CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "RT Positioning System", GetAttributeValueByNameR5Scanner(doc, "RTPSType"));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading Scanner Hardware XML: " + xmlPathR5);
                    return;
                }
            }
            //CreateOrUpdateIniFile(iniFilePath, "Scanner Hardware", "", GetAttributeValueByName(doc, ""));
        }

        private string GetAttributeValueByNameR5Scanner(XDocument doc, string attributeName)
        {
            var values = doc.Descendants("Attribute")
            .Where(a => (string)a.Attribute("Name") == attributeName)
            .Select(a => a.Value.Trim('"'))
            .Where(v => !string.IsNullOrWhiteSpace(v));
            string final = string.Join(",", values);
            if (string.IsNullOrEmpty(final))
            {
                return "NA";
            }
            return final;
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateDICOMConfigurationThisSystemConfigValue()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\Connectivity.xml";
            string xmlFileName = "Connectivity.xml";
            string xmlPath = FindFile(xmlFileName, baseFolderPath);
            //string altXmlPath = $@"{configurationFolderLocation}\site\ArchiveNetworkSettings.xml";
            string altXmlFileName = "ArchiveNetworkSettings.xml";
            string altXmlPath = FindFile(altXmlFileName, baseFolderPath);
            string xmlFileNameR5 = @"p_evmm_setupregistry.xml";
            string xmlPathR5 = FindFile(xmlFileNameR5, baseFolderPath);
            if (!File.Exists(xmlPath) && !File.Exists(altXmlPath) && !File.Exists(altXmlPath))
            {
                Helper.WriteLog(iniLogFilePath, "DICOM Configuration XML file not found: " + xmlPath + " or " + altXmlPath);
                CreateOrUpdateIniFile(iniFilePath, "DICOMConfiguration", "AE Title", "NA");
                CreateOrUpdateIniFile(iniFilePath, "DICOMConfiguration", "Port Number", "NA");
                return;
            }
            try
            {
                XDocument doc = GetXMLReadbleFormat(xmlPath, altXmlPath);
                CreateOrUpdateIniFile(iniFilePath, "DICOMConfiguration", "AE Title", GetAETitle(doc, "AETitle"));
                string portNumber = "";
                if (GetAETitle(doc, "PortNumber") == null || GetAETitle(doc, "PortNumber").Equals(""))
                {
                    portNumber = "104"; // Default DICOM port number
                }
                CreateOrUpdateIniFile(iniFilePath, "DICOMConfiguration", "Port Number", portNumber);
                List<string> dicomList = new List<string>()
            {
                "iSite",
                "Xcelera",
                "EasyAccess",
                "iSite EMR",
                "RIS",
                "ICM",
                "QBM",
                "RemotePhilipsMR",
                "MPPS",
                "Other",
                "Viewforum",
                "EWS",
                "DynaCAD",
                "EasyWeb",
                "IntelliSpacePortal",
                "IntelliSpacePortal(ISP-RawData)"
            };
                List<string> dicomKeys = ExtractDeviceTemplateAndName(doc);
                Dictionary<string, string> dicomListWithNames = GetConnectionsHumanReadableNames(xmlPath, dicomKeys);
                foreach (var target in dicomListWithNames.Keys)
                {
                    string result = dicomListWithNames[target];
                    if (!string.IsNullOrWhiteSpace(result))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "DICOMConfiguration", target, result);
                    }
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error reading DICOM Configuration XML: " + xmlPath);
            }
        }
        private List<string> ExtractDeviceTemplateAndName(XDocument doc)
        {
            // doc = XDocument.Load(xmlPath);
            XNamespace ns = doc.Root.GetDefaultNamespace(); // In case of namespace

            var entries = doc.Descendants("Entry")
                .Where(e => e.Element("DeviceTemplateId") != null && e.Element("HumanReadableName") != null)
                .Select(e =>
                {
                    string templateId = e.Element("DeviceTemplateId")?.Attribute("value")?.Value ?? "";
                    string name = e.Element("HumanReadableName")?.Attribute("value")?.Value ?? "";

                    string prefix = templateId.Split(':').FirstOrDefault() ?? "";
                    return $"{prefix}${name}";
                })
                .ToList();

            return entries;
        }
        private Dictionary<string, string> GetConnectionsHumanReadableNames(string xmlPath, List<string> inputKeys)
        {
            var doc = XDocument.Load(xmlPath);
            var result = new Dictionary<string, string>();

            var deviceEntries = doc.Descendants("Entry")
                .Where(e => e.Element("DeviceTemplateId") != null && e.Element("HumanReadableName") != null);

            foreach (var entry in deviceEntries)
            {
                string templateId = entry.Element("DeviceTemplateId")?.Attribute("value")?.Value ?? "";
                string readableName = entry.Element("HumanReadableName")?.Attribute("value")?.Value ?? "";
                string combinedKey = $"{templateId.Split(':').FirstOrDefault()}${readableName}";

                if (inputKeys.Contains(combinedKey))
                {
                    var connections = entry.Element("Connections");
                    if (connections != null)
                    {
                        var hrNames = connections.Descendants("Entry")
                            .Select(e => e.Element("HumanReadableName")?.Attribute("value")?.Value)
                            .Where(v => !string.IsNullOrEmpty(v));

                        result[combinedKey] = string.Join(",", hrNames);
                    }
                    else
                    {
                        result[combinedKey] = ""; // No connections found
                    }
                }
            }

            return result;
        }
        private XDocument GetXMLReadbleFormat(string xmlFilePath, string altXmlFilePath)
        {
            XDocument doc;
            try
            {
                doc = XDocument.Load(xmlFilePath);
            }
            catch (FileNotFoundException connectivity)
            {
                try
                {
                    doc = XDocument.Load(altXmlFilePath);
                }
                catch (FileNotFoundException archiveNetworkSettings)
                {
                    Console.WriteLine("The specified XML file was not found.", $"{archiveNetworkSettings.Message} and {connectivity.Message}");
                    return null;
                    //throw new FileNotFoundException("The specified XML file was not found.", archiveNetworkSettings.Message);
                }
            }
            return doc;
        }
        private string GetAETitle(XDocument doc, string target)
        {
            try
            {
                var localServiceProviderEntry = doc.Descendants("Entry")
                    .FirstOrDefault(e => (string)e.Attribute("key") == "LocalServiceProvider");

                if (localServiceProviderEntry == null)
                    return "";

                var connectionEntry = localServiceProviderEntry
                    .Element("Connections")?
                    .Element("Entry");

                if (connectionEntry == null)
                    return "";

                var targetElement = connectionEntry.Element(target);
                return targetElement?.Attribute("value")?.Value ?? "";
            }
            catch
            {
                return "";
            }
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateCentralProtocolManagementConfigValues()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\p_cfg_scannerhwrepository.xml";
            string fileName = "p_cfg_scannerhwrepository.xml";
            string xmlPath = FindFile(fileName, baseFolderPath);
            string fileNameR5 = @"p_evmm_setupregistry.xml";
            string xmlPathR5 = FindFile(fileNameR5, baseFolderPath);
            if (!File.Exists(xmlPath) && !File.Exists(xmlPathR5))
            {
                Helper.WriteLog(iniLogFilePath, "Central Protocol Management configuration file not found: " + xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Central Protocol Management", "NA");
                CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Gateway IP Address", "NA");
                CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Port number", "NA");
                return;
            }
            if (File.Exists(xmlPath))
            {
                try
                {
                    XDocument doc = XDocument.Load(xmlPath);
                    CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Central Protocol Management", GetAttributeValueByName(doc, "CentralProtocolManagement"));
                    string value2 = GetAttributeValueByName(doc, "CPMGatewayIPAddress");
                    if (string.IsNullOrEmpty(value2))
                    {
                        value2 = "NA";
                    }
                    CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Gateway IP Address", value2);
                    CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Port number", GetAttributeValueByName(doc, "CPMPortNumber"));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading Central Protocol Management XML: " + xmlPath);
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "CentralProtocolManagement", "Central Protocol Management")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Central Protocol Management", "NA");
                    }
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "CentralProtocolManagement", "Gateway IP Address")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Gateway IP Address", "NA");
                    }
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "CentralProtocolManagement", "Port number")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Port number", "NA");
                    }
                    return;
                }
            }
            if (File.Exists(xmlPathR5))
            {
                try
                {
                    XDocument doc = XDocument.Load(xmlPathR5);
                    CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Central Protocol Management", GetAttributeValueByNameR5CPM(doc, "CentralProtocolManagement"));
                    CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Gateway IP Address", GetAttributeValueByNameR5CPM(doc, "CPMGatewayIPAddress"));
                    CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Port number", GetAttributeValueByNameR5CPM(doc, "CPMPortNumber"));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading Central Protocol Management XML: " + xmlPath);
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "CentralProtocolManagement", "Central Protocol Management")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Central Protocol Management", "NA");
                    }
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "CentralProtocolManagement", "Gateway IP Address")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Gateway IP Address", "NA");
                    }
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "CentralProtocolManagement", "Port number")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "Port number", "NA");
                    }
                    return;
                }
            }
            // CreateOrUpdateIniFile(iniFilePath, "CentralProtocolManagement", "", GetAttributeValueByName(doc, ""));
        }

        private string GetAttributeValueByNameR5CPM(XDocument doc, string attributeName)
        {
            var cpmObject = doc.Descendants("PersistentDataObject")
            .FirstOrDefault(p =>
                (string)p.Attribute("ROID") == "D0CentralProtocolManagementParameters" &&
                (string)p.Attribute("ObjectType") == "CentralProtocolManagementParameters");

            if (cpmObject != null)
            {
                var attr = cpmObject.Elements("Attribute")
                    .FirstOrDefault(a => (string)a.Attribute("Name") == attributeName);

                if (attr != null)
                {
                    return attr.Value.Trim('"');
                }
            }

            return "NA";
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateDicomPRinterConfigValues()
        {
            //string folderPath = $@"{configurationFolderLocation}\site\dicomprinters";
            string folderName = "dicomprinters";
            string folderPath = FindFolder(folderName, baseFolderPath);
            string xmlPathR5 = @"p_evmm_infra_setupregistry.xml";
            string xmlFilePathR5 = FindFile(xmlPathR5, baseFolderPath);
            if (!Directory.Exists(folderPath) && !File.Exists(xmlFilePathR5))
            {
                Helper.WriteLog(iniLogFilePath, "DICOM Printer configuration folder not found: " + folderPath);
                CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", "NA");
                return;
            }
            if (Directory.Exists(folderPath))
            {
                string valueName = "";
                string valueType = "";
                try
                {
                    string[] allPrinterFiles = Directory.GetFiles(folderPath, "*.xml");
                    foreach (string file in allPrinterFiles)
                    {
                        string printerName = GetPrinterName(file);
                        string printerType = GetPrinterType(file);
                        if (!string.IsNullOrWhiteSpace(printerName))
                        {
                            valueName += printerName + ",";
                            valueType += printerType + ",";
                        }
                    }
                    if (valueName.Length > 0)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", valueName.TrimEnd(','));
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", "NA");
                    }

                    if (valueType.Length > 0)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", valueType.TrimEnd(','));
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", "NA");
                    }
                    // CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", valueName.TrimEnd(','));
                    // CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", valueType.TrimEnd(','));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading DICOM Printer configuration files in folder: " + folderPath);
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PrinterConfiguration", "PrinterName")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", "NA");
                    }
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PrinterConfiguration", "PrinterType")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", "NA");
                    }
                    return;
                }
            }
            if (File.Exists(xmlFilePathR5))
            {
                try
                {
                    List<string> allValue = GetPrinterDescriptionsAndTemplateTypes(xmlFilePathR5);
                    if (allValue[0].Length > 0)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", allValue[0].TrimEnd(','));
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", "NA");
                    }

                    if (allValue[1].Length > 0)
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", allValue[1].TrimEnd(','));
                    }
                    else
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", "NA");
                    }

                    // CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", allValue[0].TrimEnd(','));
                    // CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", allValue[1].TrimEnd(','));
                    return;
                }
                catch
                {
                    Helper.WriteLog(iniLogFilePath, "Error reading DICOM Printer configuration files in folder: " + folderPath);
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PrinterConfiguration", "PrinterName")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterName", "NA");
                    }
                    if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PrinterConfiguration", "PrinterType")))
                    {
                        CreateOrUpdateIniFile(iniFilePath, "PrinterConfiguration", "PrinterType", "NA");
                    }
                    return;
                }
            }
        }
        public static List<string> GetPrinterDescriptionsAndTemplateTypes(string xmlFilePath)
        {
            if (!File.Exists(xmlFilePath))
                throw new FileNotFoundException("XML file not found: " + xmlFilePath);

            var doc = XDocument.Load(xmlFilePath);

            var descList = new List<string>();
            var templateList = new List<string>();

            // Traverse all elements with parent-child awareness
            foreach (var parent in doc.Descendants())
            {
                var children = parent.Elements("Attribute").ToList();

                for (int i = 0; i < children.Count - 1; i++)
                {
                    var current = children[i];
                    var next = children[i + 1];

                    if ((string)current.Attribute("Name") == "RelatedPrinterDescriptionName" &&
                        (string)next.Attribute("Name") == "TemplateType")
                    {
                        string descValue = current.Value.Trim('"');
                        string templateValue = next.Value.Trim('"');

                        descList.Add(descValue);
                        templateList.Add(templateValue);
                    }
                }
            }

            return new List<string>
            {
            string.Join(",", descList.Distinct()),
            string.Join(",", templateList.Distinct())
            };
        }
        private string GetPrinterName(string xmlPath)
        {
            XDocument doc = XDocument.Load(xmlPath);
            if (File.Exists(xmlPath) == false)
            {
                return "";
            }
            var printerName = doc.Descendants("Entry")
                                 .FirstOrDefault(e => (string)e.Attribute("key") == "PrinterName")
                                 ?.Attribute("value")?.Value;

            return printerName ?? "PrinterName not found";
        }
        private string GetPrinterType(string xmlPath)
        {
            XDocument doc = XDocument.Load(xmlPath);
            if (File.Exists(xmlPath) == false)
            {
                return "";
            }
            var printerName = doc.Descendants("Entry")
                                 .FirstOrDefault(e => (string)e.Attribute("key") == "TemplateId")
                                 ?.Attribute("value")?.Value;

            return printerName ?? "PrinterName not found";
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateCSIPConfigValues()
        {
            //string filePath = $@"{configurationFolderLocation}\site\csipconfiguration.xml";
            string fileName = "csipconfiguration.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(filePath))
            {
                Helper.WriteLog(iniLogFilePath, "CSIP configuration file not found: " + filePath);
                CreateOrUpdateIniFile(iniFilePath, "CSIP", "CSIPv2Enabled", "NA");
                return;
            }
            try
            {
                string value = GetCSIPv2EnabledValue(filePath);
                if (!string.IsNullOrEmpty(value))
                {
                    CreateOrUpdateIniFile(iniFilePath, "CSIP", "CSIPv2Enabled", value);
                    return;
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "CSIP", "CSIPv2Enabled", "NA");
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error reading CSIP configuration XML: " + filePath);
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "CSIP", "CSIPv2Enabled")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "CSIP", "CSIPv2Enabled", "NA");
                }
                return;
            }
        }
        static string GetCSIPv2EnabledValue(string xmlPath)
        {
            XDocument doc = XDocument.Load(xmlPath);
            var element = doc.Root.Element("CSIPv2Enabled");
            return element?.Value ?? "Not found";
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateHSConnectConfigValues()
        {
            //string xmlPath = $@"{configurationFolderLocation}\site\HSConnectConfig\ProviderConfiguration\AIProviderConfiguration.xml";
            string fileName = "AIProviderConfiguration.xml";
            string xmlPath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(xmlPath))
            {
                Helper.WriteLog(iniLogFilePath, "HSConnect configuration file not found: " + xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "HSConnect", "ProviderName", "NA");
                return;
            }
            try
            {
                string value = GetAllDisplayNames(xmlPath);
                if (!string.IsNullOrEmpty(value))
                {
                    CreateOrUpdateIniFile(iniFilePath, "HSConnect", "ProviderName", value);
                }
                else
                {
                    CreateOrUpdateIniFile(iniFilePath, "HSConnect", "ProviderName", "NA");
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error reading HSConnect configuration XML: " + xmlPath);
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "HSConnect", "ProviderName")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "HSConnect", "ProviderName", "NA");
                }
                return;
            }
        }

        private static string GetAllDisplayNames(string xmlFilePath)
        {
            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);

                var displayNames = doc
                    .Descendants("Configurations")
                    .Select(config => config.Element("AiProvider")?.Element("DisplayName")?.Value)
                    .Where(name => !string.IsNullOrWhiteSpace(name));

                return string.Join(",", displayNames);
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateAuditTrail()
        {
            //string xmlFilePath = $@"{configurationFolderLocation}\psc\AuditTrailService.xml";
            string fileName = "AuditTrailService.xml";
            string xmlFilePath = FindFile(fileName, baseFolderPath);
            string fileNameR5 = @"p_evmm_infra_setupregistry.xml";
            string xmlFilePathR5 = FindFile(fileNameR5, baseFolderPath);
            if (!File.Exists(xmlFilePath) && !File.Exists(xmlFilePathR5))
            {
                Helper.WriteLog(iniLogFilePath, "Audit Trail configuration file not found: " + xmlFilePath);
                CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "HostNameorIPAddress", "NA");
                CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "NetworkProtocol", "NA");
                CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "PortNumber", "NA");
                return;
            }
            try
            {
                if (File.Exists(xmlFilePath))
                {
                    try
                    {
                        CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "HostNameorIPAddress", GetCentralAuditValue(xmlFilePath, "IPAddress"));
                        CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "NetworkProtocol", GetCentralAuditValue(xmlFilePath, "NetworkProtocol"));
                        CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "PortNumber", GetCentralAuditValue(xmlFilePath, "PortNumber"));
                        return;
                    }
                    catch
                    {
                        Helper.WriteLog(iniLogFilePath, "Error reading Audit Trail configuration XML: " + xmlFilePath);
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AuditTrail", "HostNameorIPAddress")))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "HostNameorIPAddress", "NA");
                        }
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AuditTrail", "NetworkProtocol")))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "NetworkProtocol", "NA");
                        }
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AuditTrail", "PortNumber")))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "PortNumber", "NA");
                        }
                        return;
                    }
                }
                if (File.Exists(xmlFilePathR5))
                {
                    try
                    {
                        XDocument doc = XDocument.Load(xmlFilePathR5);
                        string ipValue = GetCentralAuditValueR5Audit(doc, "CentralAuditRepositoryIPAddress");
                        if (ipValue == null || ipValue == "NA")
                        {
                            ipValue = GetCentralAuditValueR5Audit(doc, "CentralAuditRepositoryIPHostName");
                        }
                        CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "HostNameorIPAddress", ipValue);
                        CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "NetworkProtocol", GetCentralAuditValueR5Audit(doc, "CentralAuditRepositoryNetworkProtocol"));
                        CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "PortNumber", GetCentralAuditValueR5Audit(doc, "CentralAuditRepositoryPortNumber"));
                        return;
                    }
                    catch
                    {
                        Helper.WriteLog(iniLogFilePath, "Error reading Audit Trail configuration XML: " + xmlFilePath);
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AuditTrail", "HostNameorIPAddress")))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "HostNameorIPAddress", "NA");
                        }
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AuditTrail", "NetworkProtocol")))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "NetworkProtocol", "NA");
                        }
                        if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "AuditTrail", "PortNumber")))
                        {
                            CreateOrUpdateIniFile(iniFilePath, "AuditTrail", "PortNumber", "NA");
                        }
                        return;
                    }
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error reading Audit Trail configuration XML: " + xmlFilePath);
            }
        }

        private string GetCentralAuditValueR5Audit(XDocument doc, string attributeName)
        {
            var targets = new[]
        {
            new { ROID = "MRSystem", ObjectType = "System" }
        };

            foreach (var target in targets)
            {
                var obj = doc.Descendants("PersistentDataObject")
                    .FirstOrDefault(p =>
                        (string)p.Attribute("ROID") == target.ROID &&
                        (string)p.Attribute("ObjectType") == target.ObjectType);

                if (obj != null)
                {
                    var attr = obj.Elements("Attribute")
                        .FirstOrDefault(a => (string)a.Attribute("Name") == attributeName);

                    if (attr != null)
                    {
                        return attr.Value.Trim('"');
                    }
                }
            }

            return "NA"; // not found in any target
        }

        private static string GetCentralAuditValue(string xmlFilePath, string valueParameter)
        {
            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);

                var centralAudit = doc
                    .Root?
                    .Elements("Entry")
                    .FirstOrDefault(e => (string)e.Attribute("key") == "CentralAuditRepository");

                if (centralAudit != null)
                {
                    var targetEntry = centralAudit
                        .Elements("Entry")
                        .FirstOrDefault(e => (string)e.Attribute("key") == valueParameter);

                    if (targetEntry != null)
                    {
                        return targetEntry.Attribute("value")?.Value ?? "NA";
                    }
                    else
                    {
                        return "NA";
                    }
                }
                else
                {
                    return "NA";
                }
            }
            catch
            {
                return $"NA";
            }
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateEAlertsConfigValues()
        {
            //string xmlPath = $@"{configurationFolderLocation}\ealert\philips.pmsmr.platform.alertservice_cs.exe.config";
            string fileName = @"philips.pmsmr.platform.alertservice_cs.exe.config";
            string xmlPath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(xmlPath))
            {
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "Enable email alerts?", "NA");
                return;
            }
            try
            {
                Console.WriteLine("Reading EAlerts configuration from: " + xmlPath);
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "Enable email alerts?", GetAppSettingValue(xmlPath, "EAlertenabled"));
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error reading EAlerts configuration XML.");
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "Enable email alerts?")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "Enable email alerts?", "NA");
                }
            }
        }
        private static string GetAppSettingValue(string filePath, string key)
        {
            if (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(key))
                return "NA";

            if (!File.Exists(filePath))
                return "NA";

            try
            {
                XDocument doc = XDocument.Load(filePath);

                var element = doc.Descendants("add")
                                 .FirstOrDefault(e => (string)e.Attribute("key") == key);

                return element?.Attribute("value")?.Value ?? "NA";
            }
            catch
            {
                return $"NA";
            }
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateCEFlagConfigR5()
        {
            string fileName = @"cestatus.txt";
            string filePath = FindFile(fileName, baseFolderPath);
            try
            {
                string value = GetCEStatus(filePath);
                if (GetValueFromIni(iniFilePath, "System Type", "CE Flag") == "NA")
                {
                    if (value == "CE")
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Type", "CE Flag", "CE0344");
                    }
                    if (value == "NCE")
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Type", "CE Flag", "NCE");
                    }
                    else if (value == "NA")
                    {
                        CreateOrUpdateIniFile(iniFilePath, "System Type", "CE Flag", "NA");
                    }
                }
            }
            catch
            {
                Helper.WriteLog(iniLogFilePath, "Error reading CE Status file: " + filePath);
            }
        }
        string GetCEStatus(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found: " + filePath);

            foreach (var line in File.ReadLines(filePath))
            {
                if (line.StartsWith("CE Status"))
                {
                    var parts = line.Split('\t');
                    if (parts.Length > 1)
                        return parts[1].Trim();
                }
            }

            return "NA";
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        private void CreateEAlertsEmailConfigValues()
        {
            string fileName = "email_config.xml";
            string filePath = FindFile(fileName, baseFolderPath);
            if (!File.Exists(filePath))
            {
                Helper.WriteLog(iniLogFilePath, "EAlerts email configuration file not found: " + filePath);
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 1", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 2", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 3", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 4", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 5", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 1", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 2", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 3", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 4", "NA");
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 5", "NA");
                return;
            }
            try
            {
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 1", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 1));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 2", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 2));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 3", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 3));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 4", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 4));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 5", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 5));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 1", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 1));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 2", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 2));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 3", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 3));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 4", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 4));
                CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 5", GetEmailByTypeAndIndex(filePath, "PhilipsEAlert", 5));
            }
            catch
            {
                if(string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 1")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 1", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 2")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 2", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 3")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 3", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 4")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 4", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 5")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "PhilipsEmailEmail Address 5", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 1")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 1", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlertEmail", "CustomerEmailEmail Address 2")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlertEmail", "CustomerEmailEmail Address 2", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 3")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 3", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 4")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 4", "NA");
                }
                if (string.IsNullOrEmpty(GetValueFromIni(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 5")))
                {
                    CreateOrUpdateIniFile(iniFilePath, "PhilipsEAlert", "CustomerEmailEmail Address 5", "NA");
                }
            }
        }
        private string GetEmailByTypeAndIndex(string filePath, string type, int index)
        {
            index = index - 1; // Convert to zero-based index

            if (!File.Exists(filePath))
                return "NA";

            XDocument doc = XDocument.Load(filePath);

            var emailParams = doc.Descendants("EmailParamArray")
                .Where(e => (string)e.Attribute("Type") == type)
                .Elements("EmailParam")
                .Select(e => e.Value)
                .ToList();

            if (index < 0 || index >= emailParams.Count)
                return "NA";

            return emailParams[index];
        }
        /*
         * ====================================================
         * Examcard Ends Here
         * ====================================================
         */
        public static string FindFile(string fileName, string folderPath)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Filename or folder path is null or empty.");

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"The directory '{folderPath}' does not exist.");

            try
            {
                return FindFileRecursive(fileName, folderPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during file search: {ex.Message}");
                return null;
            }
        }
        private static string FindFileRecursive(string fileName, string currentPath)
        {
            try
            {
                // Search files in current directory
                foreach (string file in Directory.EnumerateFiles(currentPath))
                {
                    if (string.Equals(Path.GetFileName(file), fileName, StringComparison.OrdinalIgnoreCase))
                        return file;
                }

                // Recurse into subdirectories
                foreach (string dir in Directory.EnumerateDirectories(currentPath))
                {
                    try
                    {
                        string result = FindFileRecursive(fileName, dir);
                        if (!string.IsNullOrEmpty(result))
                            return result;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Skip protected subdirectory
                        continue;
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Skip current protected directory
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accessing '{currentPath}': {ex.Message}");
            }

            return null;
        }
        public static string FindFolder(string folderName, string rootPath)
        {
            if (string.IsNullOrWhiteSpace(folderName) || string.IsNullOrWhiteSpace(rootPath))
                throw new ArgumentException("Folder name or root path is null or empty.");

            if (!Directory.Exists(rootPath))
                throw new DirectoryNotFoundException($"The directory '{rootPath}' does not exist.");

            try
            {
                return FindFolderRecursive(folderName, rootPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during folder search: {ex.Message}");
                return null;
            }
        }
        private static string FindFolderRecursive(string folderName, string currentPath)
        {
            try
            {
                foreach (string dir in Directory.EnumerateDirectories(currentPath))
                {
                    // Check current directory's name
                    if (string.Equals(Path.GetFileName(dir), folderName, StringComparison.OrdinalIgnoreCase))
                        return dir;

                    // Recursively search in subdirectories
                    string found = FindFolderRecursive(folderName, dir);
                    if (!string.IsNullOrEmpty(found))
                        return found;
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Skip protected directories
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accessing '{currentPath}': {ex.Message}");
            }

            return null;
        }
        /// <summary>
        /// Creates or updates a key-value pair in an INI file.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void CreateOrUpdateIniFile(string filePath, string section, string key, string value)
        {
            var ini = new Dictionary<string, Dictionary<string, string>>();
            string currentSection = "";
            if (string.IsNullOrEmpty(value))
            {
                value = " ";
            }
            try
            {
                if (File.Exists(filePath))
                {
                    foreach (var line in File.ReadAllLines(filePath))
                    {
                        var trimmed = line.Trim();
                        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith(";")) continue;

                        if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                        {
                            currentSection = trimmed.Substring(1, trimmed.Length - 2);
                            if (!ini.ContainsKey(currentSection))
                                ini[currentSection] = new Dictionary<string, string>();
                        }
                        else if (trimmed.Contains("=") && !string.IsNullOrWhiteSpace(currentSection))
                        {
                            var parts = trimmed.Split(new[] { '=' }, 2);
                            ini[currentSection][parts[0].Trim()] = parts[1].Trim();
                        }
                    }
                }

                if (!ini.ContainsKey(section))
                    ini[section] = new Dictionary<string, string>();

                ini[section][key] = value;

                using (var writer = new StreamWriter(filePath))
                {
                    foreach (var sec in ini)
                    {
                        writer.WriteLine("[" + sec.Key + "]");
                        foreach (var kv in sec.Value)
                            writer.WriteLine(kv.Key + "=" + kv.Value);
                        writer.WriteLine();
                    }
                }

                Helper.WriteLog(iniLogFilePath, $"Updated INI: [{section}] {key}={value}");
            }
            catch (Exception ex)
            {
                Helper.WriteLog(iniLogFilePath, "Error writing to INI file: " + ex.Message);
            }
        }

        /// <summary>
        /// Retrieves the value of a specific key from a section in an INI file.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="FileNotFoundException"></exception>
        public string GetValueFromIni(string filePath, string section, string key)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("INI file not found.", filePath);

            string currentSection = "";
            foreach (var line in File.ReadLines(filePath))
            {
                var trimmedLine = line.Trim();
                if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith(";") || trimmedLine.StartsWith("#"))
                    continue;

                if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                {
                    currentSection = trimmedLine.Substring(1, trimmedLine.Length - 2);
                    continue;
                }

                if (string.Equals(currentSection, section, StringComparison.OrdinalIgnoreCase) && trimmedLine.Contains("="))
                {
                    var parts = trimmedLine.Split(new[] { '=' }, 2);
                    if (string.Equals(parts[0].Trim(), key, StringComparison.OrdinalIgnoreCase))
                        return parts[1].Trim();
                }
            }
            return null;
        }

        /// <summary>
        /// Creates an INI file for reporting purposes, including installation time, screenshots, and version check.
        /// </summary>
        public void CreateIniFileForReport()
        {
            try
            {
                CreateOrUpdateIniFile(iniFilePathReport, "Installation Time", "UpgradeTime", UpgradeTimeGenerator());
                Console.WriteLine("Screehot Started.....");
                Thread.Sleep(3000);
                //SingleScreenshotCapture(bmpPath);
                Thread.Sleep(1000);
                CreateOrUpdateIniFile(iniFilePathReport, "Screenshots", "Installation Complete", bmpPath);
                Console.WriteLine("Screenshot Completed");

                versionTxtValue = File.ReadAllText(versionCheckTXT);
                CreateOrUpdateIniFile(iniFilePathReport, "VersionCheck", "Version", versionTxtValue);
            }
            catch
            {
                Console.WriteLine("Error creating ini file for report. Please check the paths and permissions.");
            }
            // CreateOrUpdateIniFile(iniFilePathReport, "Installation Time", "UIConfigCheckTime", UIConfigCheckTimeGenerator());
        }

        private static string UpgradeTimeGenerator()
        {
            // <-- Change filename if needed
            //string outputPath = @"totalTime.txt";

            try
            {
                if (!File.Exists(installLogFilePath))
                {
                    Console.WriteLine("Log file not found.");
                    return null;
                }

                // Match timestamps like: 2025-05-22 13:11:48.92
                Regex timestampRegex = new Regex(@"\d{4}\d{2}\d{2}_\d{2}\d{2}\d{2}");
                String firstTimestamp = null;
                String secondTimestamp = null;
                String lastTimestamp = null;

                foreach (string line in File.ReadLines(installLogFilePath))
                {
                    Match match = timestampRegex.Match(line);
                    if (match.Success)
                    {
                        if (firstTimestamp == null)
                        {
                            firstTimestamp = match.Value;
                            secondTimestamp = match.Value;
                            continue;
                        }
                        lastTimestamp = match.Value;
                        //string timeText = match.Value.Trim();
                        //if (DateTime.TryParseExact(timeText, "yyyy-MM-dd HH:mm:ss.ff", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime timestamp))
                        //{
                        //    if (firstTimestamp == null)
                        //        firstTimestamp = timestamp;

                        //    lastTimestamp = timestamp;
                        //}
                    }
                }

                if (firstTimestamp != null && lastTimestamp != null)
                {
                    //TimeSpan duration = lastTimestamp.Value - firstTimestamp.Value;
                    //string result = $"Duration: {duration.Hours:D2}:{duration.Minutes:D2}:{duration.Seconds:D2}";
                    //File.AppendAllText(outputPath, GetDuration(firstTimestamp.ToString(), lastTimestamp.ToString()) + Environment.NewLine);
                    //File.WriteAllText(outputPath, secondTimestamp.ToString()+ firstTimestamp.ToString());
                    //File.WriteAllText(outputPath, firstTimestamp.ToString());
                    string upgradeTime = GetDuration(firstTimestamp.ToString(), lastTimestamp.ToString());
                    return GetTimeByHours(upgradeTime);
                    //Console.WriteLine("Duration written to I:\\totalTime.txt");
                }
                else
                {
                    Console.WriteLine("No valid timestamps found.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return null;
            }
        }
        private static string GetTimeByHours(string secondsString)
        {
            if (!long.TryParse(secondsString, out long totalSeconds))
            {
                throw new ArgumentException("Input must be a valid number representing seconds.");
            }

            long hours = totalSeconds / 3600;
            long minutes = (totalSeconds % 3600) / 60;
            long seconds = totalSeconds % 60;

            return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
        }
        private static string GetDuration(string string1, string string2)
        {
            const string format = "yyyyMMdd_HHmmss";

            if (DateTime.TryParseExact(string1, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt1) &&
                DateTime.TryParseExact(string2, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt2))
            {
                return Math.Abs((dt2 - dt1).TotalSeconds).ToString();
            }
            else
            {
                throw new ArgumentException("One or both timestamps are not in the correct format.");
            }
        }
    }
}
