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

call :xcopym /y /r /f "Machine\bin\release\Machine.exe" %DirFile%
call :xcopym /y /r /f "Machine\bin\release\Machine.pdb" %DirFile%

call :xcopym /y /r /f "Display\bin\release\Display.dll" %DirFile%
call :xcopym /y /r /f "Display\bin\release\Display.pdb" %DirFile%

call :xcopym /y /r /f "Adapter\bin\release\Adapter.dll" %DirFile%
call :xcopym /y /r /f "Adapter\bin\release\Adapter.pdb" %DirFile%

call :xcopym /y /r /f "Upsampling\bin\release\Upsampling.dll" %DirFile%
call :xcopym /y /r /f "Upsampling\bin\release\Upsampling.pdb" %DirFile%

call :xcopym /y /r /f "FftAnalysis\bin\release\FftAnalysis.dll" %DirFile%
call :xcopym /y /r /f "FftAnalysis\bin\release\FftAnalysis.pdb" %DirFile%

call :xcopym /y /r /f "CpbAnalysis\bin\release\CpbAnalysis.dll" %DirFile%
call :xcopym /y /r /f "CpbAnalysis\bin\release\CpbAnalysis.pdb" %DirFile%

call :xcopym /y /r /f "Detector\bin\release\Detector.dll" %DirFile%
call :xcopym /y /r /f "Detector\bin\release\Detector.pdb" %DirFile%

call :xcopym /y /r /f "DetectorBank\bin\release\DetectorBank.dll" %DirFile%
call :xcopym /y /r /f "DetectorBank\bin\release\DetectorBank.pdb" %DirFile%

call :xcopym /y /r /f "BBDetector\bin\release\BBDetector.dll" %DirFile%
call :xcopym /y /r /f "BBDetector\bin\release\BBDetector.pdb" %DirFile%

call :xcopym /y /r /f  "Afilter\bin\release\Afilter.dll" %DirFile%
call :xcopym /y /r /f  "Afilter\bin\release\Afilter.pdb" %DirFile%

call :xcopym /y /r /f "Measure\bin\release\Measure.dll" %DirFile%
call :xcopym /y /r /f "Measure\bin\release\Measure.pdb" %DirFile%

call :xcopym /y /r /f "SoundCard\bin\release\SoundCard.dll" %DirFile%
call :xcopym /y /r /f "SoundCard\bin\release\SoundCard.pdb" %DirFile%

call :xcopym /y /r /f "PlayBack\bin\release\PlayBack.dll" %DirFile%
call :xcopym /y /r /f "PlayBack\bin\release\PlayBack.pdb" %DirFile%

call :xcopym /y /r /f "Tcp\bin\release\Tcp.dll" %DirFile%
call :xcopym /y /r /f "Tcp\bin\release\Tcp.pdb" %DirFile%

call :xcopym /y /r /f "OutputAdapter\bin\release\OutputAdapter.dll" %DirFile%
call :xcopym /y /r /f "OutputAdapter\bin\release\OutputAdapter.pdb" %DirFile%

call :xcopym /y /r /f "CpbAdapter\bin\release\CpbAdapter.dll" %DirFile%
call :xcopym /y /r /f "CpbAdapter\bin\release\CpbAdapter.pdb" %DirFile%



call :xcopym /y /r /f "Machine\bin\debug\Machine.exe" %DirFile%
call :xcopym /y /r /f "Machine\bin\debug\Machine.pdb" %DirFile%

call :xcopym /y /r /f "Display\bin\debug\Display.dll" %DirFile%
call :xcopym /y /r /f "Display\bin\debug\Display.pdb" %DirFile%

call :xcopym /y /r /f "Adapter\bin\debug\Adapter.dll" %DirFile%
call :xcopym /y /r /f "Adapter\bin\debug\Adapter.pdb" %DirFile%

call :xcopym /y /r /f "Upsampling\bin\debug\Upsampling.dll" %DirFile%
call :xcopym /y /r /f "Upsampling\bin\debug\Upsampling.pdb" %DirFile%

call :xcopym /y /r /f "FftAnalysis\bin\debug\FftAnalysis.dll" %DirFile%
call :xcopym /y /r /f "FftAnalysis\bin\debug\FftAnalysis.pdb" %DirFile%

call :xcopym /y /r /f "CpbAnalysis\bin\debug\CpbAnalysis.dll" %DirFile%
call :xcopym /y /r /f "CpbAnalysis\bin\debug\CpbAnalysis.pdb" %DirFile%

call :xcopym /y /r /f "Detector\bin\debug\Detector.dll" %DirFile%
call :xcopym /y /r /f "Detector\bin\debug\Detector.pdb" %DirFile%

call :xcopym /y /r /f "DetectorBank\bin\debug\DetectorBank.dll" %DirFile%
call :xcopym /y /r /f "DetectorBank\bin\debug\DetectorBank.pdb" %DirFile%

call :xcopym /y /r /f "BBDetector\bin\debug\BBDetector.dll" %DirFile%
call :xcopym /y /r /f "BBDetector\bin\debug\BBDetector.pdb" %DirFile%

call :xcopym /y /r /f "Afilter\bin\debug\Afilter.dll" %DirFile%
call :xcopym /y /r /f  "Afilter\bin\debug\Afilter.pdb" %DirFile%

call :xcopym /y /r /f "Measure\bin\debug\Measure.dll" %DirFile%
call :xcopym /y /r /f "Measure\bin\debug\Measure.pdb" %DirFile%

call :xcopym /y /r /f "SoundCard\bin\debug\SoundCard.dll" %DirFile%
call :xcopym /y /r /f "SoundCard\bin\debug\SoundCard.pdb" %DirFile%

call :xcopym /y /r /f "PlayBack\bin\debug\PlayBack.dll" %DirFile%
call :xcopym /y /r /f "PlayBack\bin\debug\PlayBack.pdb" %DirFile%

call :xcopym /y /r /f "Tcp\bin\debug\Tcp.dll" %DirFile%
call :xcopym /y /r /f "Tcp\bin\debug\Tcp.pdb" %DirFile%

call :xcopym /y /r /f "OutputAdapter\bin\debug\OutputAdapter.dll" %DirFile%
call :xcopym /y /r /f "OutputAdapter\bin\debug\OutputAdapter.pdb" %DirFile%

call :xcopym /y /r /f "CpbAdapter\bin\debug\CpbAdapter.dll" %DirFile%
call :xcopym /y /r /f "CpbAdapter\bin\debug\CpbAdapter.pdb" %DirFile%


goto :eof

:xcopym 
  xcopy %1 %2 %3 %4 %5
  IF ErrorLevel 1 GOTO :Err
  goto :eof   
        
:Err     
   pause