using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerateValues
{
    public interface IManageINIFile
    {
        /// <summary>
        /// Creates an INI file if it does not exist, or updates it if it does.
        /// </summary>
        void CreateIniFileForUIChecks();

        /// <summary>
        /// Creates or updates a key-value pair in an INI file.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        void CreateOrUpdateIniFile(string filePath, string section, string key, string value);

        /// <summary>
        /// Retrieves the value of a specific key from a section in an INI file.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        string GetValueFromIni(string filePath, string section, string key);

        /// <summary>
        /// Creates an INI file if it does not exist, or updates it if it does.
        /// </summary>
        void CreateIniFileForReport();
    }
}
