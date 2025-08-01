@echo off
setlocal

:: ===============================
::         MAIN ENTRY POINT
:: ===============================

:: ---------- Pre-Processing ----------
echo Starting Upgrade Process...

:: Record start time
for /f "tokens=1-4 delims=:.," %%a in ("%TIME%") do (
    set /a "startSeconds=%%a*3600 + %%b*60 + %%c"
)

call :WaitOrExit
call :NexusInstallation
call :InitialWait
call :SetPaths
call :CopyFolder
call :InitialWait
call :RunUIPrep
call :InitialWait
call :ExportConfig
call :InitialWait
call :ImportConfig
call :WaitOrExit
call :RunUIChecks
call :WaitOrExit

:: Record end time
for /f "tokens=1-4 delims=:.," %%a in ("%TIME%") do (
    set /a "endSeconds=%%a*3600 + %%b*60 + %%c"
)

:: Calculate and log duration
set /a duration=endSeconds - startSeconds
if %duration% lss 0 set /a duration+=86400
echo %duration% > I:\totalTime.txt

:: ---------- Post-Processing ----------
call :CopyEvidenceInReport
call :WaitOrExit
call :GenerateReport
call :InitialWait
call :PDFReport
call :InitialWait
call :ZipReports

echo.
echo All tasks completed. Press any key to exit.
pause
exit /b

:: ===============================
::            FUNCTIONS
:: ===============================

:SetPaths
    echo Setting paths...
    set "SOURCE=L:\UpgradeFiles"
    set "NEXUS_SOURCE_EXE=L:\exe"

    set "DEST=I:\UpgradeFiles"
    set "REPO_SS_SOURCE=I:\CTA\Reports\IAP\UWF\UpgradeCheckPOCR12Workflow\"
    set "INS_LOG_SOURCE=I:\Log\install.log"
    set "VER_CHECK_SOURCE=G:\Temp"
    set "REPO_DEST=I:\UpgradeFiles\Report"

    set "UIPath=I:\exe"

    set "NEXUS_MSI=I:\UpgradeFiles\Philips.Nexus.Scripts.msi"
    set "INSTALL_DIR=I:\Nexus"
    set "LOG_DIR=I:\LOGS\NexusLogs.txt"
    set "NEXUS_SYSTEM_EXE=I:\exe"
exit /b

:CopyFolder
    echo.
    echo Copying files from %SOURCE% to %DEST%...

    if not exist "%DEST%" (
        mkdir "%DEST%"
    )

    xcopy "%SOURCE%\*" "%DEST%\" /E /H /C /I /Y
    xcopy "%NEXUS_SOURCE_EXE%\*" "%NEXUS_SYSTEM_EXE%\" /E /H /C /I /Y

    echo Copy complete.
exit /b

:NexusInstallation
    echo.
    cd /d "%DEST%"
    echo Installing Nexus...
    call msiexec.exe /i "%NEXUS_MSI%" /qn
    echo Nexus installation complete.
exit /b

:InitialWait
    cd /d "%DEST%"
    echo.
    echo Waiting 30 seconds before proceeding. Press any key to cancel...
    timeout /t 30
    if errorlevel 1 (
        echo Operation cancelled during wait.
        exit /b
    )
exit /b

:WaitOrExit
    echo.
    echo Press any key within 30 seconds to exit, or wait to continue...
    timeout /t 30
    if errorlevel 1 (
        echo User chose to exit. Exiting...
        exit /b
    )
exit /b

:TakeCompleteInstallationScreenshot
    cd /d "%DEST%"
    echo.
    echo Taking installation screenshot...
    ScreenshotInstallationCompletion.exe
    echo Screenshot captured.
exit /b

:RunUpgradeTool
    cd /d "%DEST%"
    echo.
    echo Running UpgradeConfigCheck.exe...
    UpgradeConfigCheck.exe
    echo UpgradeConfigCheck.exe completed.
exit /b

:RunUIScript
    cd /d "%UIPath%"
    echo.
    echo Executing UI automation script...
    call "Philips.NxGen.Automation.Platform.Console.exe" ^
        --type fixture ^
        --list Philips.PmsMR.CTA.MR.Automation.TestSuites.SubSystemTests.TestCases.Analyse.Permeability.UpgradeCheckPOCR12Workflow ^
        --assembly Philips.PmsMR.CTA.MR.Automation.TestSuites.SubSystemTests.dll ^
        --enableVideoForTestCase ^
        --startApp true ^
        --startSim true ^
        --config MR ^
        --perfmon false ^
        --installEC false ^
        --deleteEC false
exit /b

:RunUIPrep
    cd /d "%UIPath%"
    echo.
    echo Executing UI automation script...
    call "Philips.NxGen.Automation.Platform.Console.exe" ^
        --type fixture ^
        --list Philips.PmsMR.CTA.MR.Automation.TestSuites.SubSystemTests.TestCases.Analyse.Permeability.UpgradeCheckPOCR12Workflow ^
        --assembly Philips.PmsMR.CTA.MR.Automation.TestSuites.SubSystemTests.dll ^
        --enableVideoForTestCase ^
        --startApp true ^
        --startSim true ^
        --config MR ^
        --perfmon false ^
        --installEC false ^
        --deleteEC false
exit /b

:RunUIChecks
    cd /d "%UIPath%"
    echo.
    echo Executing UI automation script...
    call "Philips.NxGen.Automation.Platform.Console.exe" ^
        --type fixture ^
        --list Philips.PmsMR.CTA.MR.Automation.TestSuites.SubSystemTests.TestCases.Analyse.Permeability.UpgradeCheckPOCR12Workflow ^
        --assembly Philips.PmsMR.CTA.MR.Automation.TestSuites.SubSystemTests.dll ^
        --enableVideoForTestCase ^
        --startApp true ^
        --startSim true ^
        --config MR ^
        --perfmon false ^
        --installEC false ^
        --deleteEC false
exit /b

:ImportConfig
	cd /d "C:\Program Files (x86)\PMS\Mipnet91"
	call philips.pmsmr.subsystemupgradeframework.consolerunner_csm.exe IMPORT "G:\Configuration"
exit /b

:ExportConfig
	cd /d "C:\Program Files (x86)\PMS\Mipnet91"	
	set "folderPath=G:\MyNewFolder"

	if not exist "%folderPath%" (
		mkdir "%folderPath%"
		echo Folder created at: %folderPath%
	) else (
		echo Folder already exists at: %folderPath%
	)
	call philips.pmsmr.subsystemupgradeframework.consolerunner_csm.exe IMPORT "%folderPath%"
exit /b

:GenerateReport
    cd /d "%DEST%"
    echo.
    echo Generating HTML report...
    ReportGenerator.exe
    echo HTML report generation complete.
exit /b

:PDFReport
    cd /d "%DEST%"
    echo.
    echo Generating PDF report...
    PDFConverter.exe
    echo PDF report generation complete.
exit /b

:VersionCheckReport
    echo.
    echo Running version check...
    call C:\nmr\systemcheck\about_win_cs.exe
    echo Version check report generated: G:\Temp\p_syck_report.html
exit /b

:CopyEvidenceInReport
    echo.
    echo Copying evidence files to report directory...

    xcopy "%REPO_SS_SOURCE%\*" "%REPO_DEST%\" /E /H /C /I /Y
    xcopy "%INS_LOG_SOURCE%" "%REPO_DEST%\" /E /H /C /I /Y

    for %%F in ("%VER_CHECK_SOURCE%\p_syck_version_report*.html") do (
        echo Copying %%F to %REPO_DEST%
        copy "%%F" "%REPO_DEST%"
        goto :EOF
    )

    echo No version report found.
exit /b

:ZipReports
    cd /d "%DEST%"
    echo.
    echo Zipping reports...
    ZipReports.exe
    echo Zipping complete.
exit /b
