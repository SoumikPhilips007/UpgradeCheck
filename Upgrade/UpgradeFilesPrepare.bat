@echo off
setlocal

:: === CONFIGURE SOURCE AND DESTINATION FOLDERS ===
set "SOURCE1=Data\"
set "SOURCE2=GenerateValues\bin\Debug"
set "SOURCE3=PostProcessing\bin\Debug"
set "SOURCE4=ScreenshotGenerator\bin\Debug" 
set "SOURCE5=EvidenceGenerator\bin\Debug" 
set "SOURCE6=InitialScreenshot\bin\Debug" 
set "SOURCE7=Upgrade\bin\Debug"
set "SOURCE8=CreateFinalPDFReport\bin\Debug" 
set "DEST=UpgradeFiles"

:: === CREATE DESTINATION IF NOT EXISTS ===
if not exist "%DEST%" (
    mkdir "%DEST%"
)

:: === COPY FROM SOURCE 1 ===
echo Copying from %SOURCE1%
xcopy "%SOURCE1%\*" "%DEST%\" /E /H /Y /I

:: === COPY FROM SOURCE 2 ===
echo Copying from %SOURCE2%
xcopy "%SOURCE2%\*" "%DEST%\" /E /H /Y /I

:: === COPY FROM SOURCE 3 ===
echo Copying from %SOURCE3%
xcopy "%SOURCE3%\*" "%DEST%\" /E /H /Y /I

:: === COPY FROM SOURCE 4 ===
echo Copying from %SOURCE4%
xcopy "%SOURCE4%\*" "%DEST%\" /E /H /Y /I

:: === COPY FROM SOURCE 5 ===
echo Copying from %SOURCE5%
xcopy "%SOURCE5%\*" "%DEST%\" /E /H /Y /I

:: === COPY FROM SOURCE 6 ===
echo Copying from %SOURCE6%
xcopy "%SOURCE6%\*" "%DEST%\" /E /H /Y /I

:: === COPY FROM SOURCE 7 ===
echo Copying from %SOURCE7%
xcopy "%SOURCE7%\*" "%DEST%\" /E /H /Y /I

:: === COPY FROM SOURCE 8 ===
echo Copying from %SOURCE8%
xcopy "%SOURCE8%\*" "%DEST%\" /E /H /Y /I

echo Done copying all files and folders.
pause
endlocal
