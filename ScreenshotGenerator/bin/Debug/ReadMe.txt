Instruction to use this Framework.

1. Clone this framework to your local machine.
2. Open the project in your preferred IDE (e.g., Visual Studio, IntelliJ, etc.).
3. Ensure you have the necessary dependencies installed as specified in the project documentation. (Specially Uglytoad.PdfPig))
4. Build the project to restore any missing packages and compile the code.
5. Open the file location of UpgradeFilesPrepare.bat
6. Run the UpgradeFilesPrepare.bat file to prepare the files for upgrade and it will create a folder "UpgradeFiles".
7. Create a exe folder out of Nexus and till the date it get merged, clone Upgrade_POC branch and build it.
8. Copy the Configuration folder along with UpgradeFiles and exe folder in the USB drive.
9. Inside UpgradeFiles please verify FileComparison.csv, FolderComparison.csv, and Parameters.ini file.
10. Edit UpgradeComparison.bat file SetPath Function SOURCE and NEXUS_SOURCE locations are correct or not.
11. Copy the bat file to I drive of the test system.
12. Open a command prompt in I drive and run the UpgradeComparison.bat file.
13. Check after 45 minutes the reports are generated inside I:\UpgradeFiles\ folder.
