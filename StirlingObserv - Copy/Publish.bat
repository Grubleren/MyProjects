@echo off
rem ------------------------------------------------------------------------------
rem 
rem  (C) Brüel & Kjær Sound And Vibration A/S
rem 
rem  Description  : Publishes 
rem  
rem ------------------------------------------------------------------------------

echo Press a key to publish the SystemInfo component, or Ctrl-C to cancel.
pause > NUL:

rem Set default directory to location of this batch file
cd %~d0%~p0

set DirFile="..\Publish"

if not exist %DirFile% mkdir %DirFile%

call :xcopym /y /r /f "Machine\bin\debug\Machine.exe" %DirFile%
call :xcopym /y /r /f "Machine\bin\debug\Machine.pdb" %DirFile%

call :xcopym /y /r /f "FftAdapter\bin\debug\FftAdapter.dll" %DirFile%
call :xcopym /y /r /f "FftAdapter\bin\debug\FftAdapter.pdb" %DirFile%

call :xcopym /y /r /f "Upsampling\bin\debug\Upsampling.dll" %DirFile%
call :xcopym /y /r /f "Upsampling\bin\debug\Upsampling.pdb" %DirFile%

call :xcopym /y /r /f "Upsampling441480\bin\debug\Upsampling441480.dll" %DirFile%
call :xcopym /y /r /f "Upsampling441480\bin\debug\Upsampling441480.pdb" %DirFile%

call :xcopym /y /r /f "FftAnalysis\bin\debug\FftAnalysis.dll" %DirFile%
call :xcopym /y /r /f "FftAnalysis\bin\debug\FftAnalysis.pdb" %DirFile%

call :xcopym /y /r /f "TsrAnalysis\bin\debug\TsrAnalysis.dll" %DirFile%
call :xcopym /y /r /f "TsrAnalysis\bin\debug\TsrAnalysis.pdb" %DirFile%

call :xcopym /y /r /f "CpbAnalysis\bin\debug\CpbAnalysis.dll" %DirFile%
call :xcopym /y /r /f "CpbAnalysis\bin\debug\CpbAnalysis.pdb" %DirFile%

call :xcopym /y /r /f "Statistics\bin\debug\Statistics.dll" %DirFile%
call :xcopym /y /r /f "Statistics\bin\debug\Statistics.pdb" %DirFile%

call :xcopym /y /r /f "Detector\bin\debug\Detector.dll" %DirFile%
call :xcopym /y /r /f "Detector\bin\debug\Detector.pdb" %DirFile%

call :xcopym /y /r /f "DetectorBank\bin\debug\DetectorBank.dll" %DirFile%
call :xcopym /y /r /f "DetectorBank\bin\debug\DetectorBank.pdb" %DirFile%

call :xcopym /y /r /f "BBDetector\bin\debug\BBDetector.dll" %DirFile%
call :xcopym /y /r /f "BBDetector\bin\debug\BBDetector.pdb" %DirFile%

call :xcopym /y /r /f  "Afilter\bin\debug\Afilter.dll" %DirFile%
call :xcopym /y /r /f  "Afilter\bin\debug\Afilter.pdb" %DirFile%

call :xcopym /y /r /f  "display\bin\debug\display.dll" %DirFile%
call :xcopym /y /r /f  "display\bin\debug\display.pdb" %DirFile%

call :xcopym /y /r /f "Measure\bin\debug\Measure.dll" %DirFile%
call :xcopym /y /r /f "Measure\bin\debug\Measure.pdb" %DirFile%

call :xcopym /y /r /f "SoundCard\bin\debug\SoundCard.dll" %DirFile%
call :xcopym /y /r /f "SoundCard\bin\debug\SoundCard.pdb" %DirFile%

call :xcopym /y /r /f "PlayBack\bin\debug\PlayBack.dll" %DirFile%
call :xcopym /y /r /f "PlayBack\bin\debug\PlayBack.pdb" %DirFile%

call :xcopym /y /r /f "Generator\bin\debug\Generator.dll" %DirFile%
call :xcopym /y /r /f "Generator\bin\debug\Generator.pdb" %DirFile%



goto :eof

:xcopym 
  xcopy %1 %2 %3 %4 %5
  IF ErrorLevel 1 GOTO :Err
  goto :eof   
        
:Err     
   pause