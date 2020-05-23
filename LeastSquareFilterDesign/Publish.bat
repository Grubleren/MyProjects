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

call :xcopym /y /r /f LeastSquare\bin\Release\LeastSquare.dll %DirFile%
call :xcopym /y /r /f LeastSquare\bin\Release\LeastSquare.pdb %DirFile%
call :xcopym /y /r /f LeastSquare-TestComplex\bin\Release\LeastSquare-TestComplex.exe %DirFile%
call :xcopym /y /r /f LeastSquare-TestComplex\bin\Release\LeastSquare-TestComplex.pdb %DirFile%
call :xcopym /y /r /f LeastSquare-TestFir\bin\Release\LeastSquare-TestFir.exe %DirFile%
call :xcopym /y /r /f LeastSquare-TestFir\bin\Release\LeastSquare-TestFir.pdb %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirComplex\bin\Release\LeastSquare-TestIirComplex.exe %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirComplex\bin\Release\LeastSquare-TestIirComplex.pdb %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirPower\bin\Release\LeastSquare-TestIirPower.exe %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirPower\bin\Release\LeastSquare-TestIirPower.pdb %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirPZ\bin\Release\LeastSquare-TestIirPZ.exe %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirPZ\bin\Release\LeastSquare-TestIirPZ.pdb %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirPZII\bin\Release\LeastSquare-TestIirPZII.exe %DirFile%
call :xcopym /y /r /f LeastSquare-TestIirPZII\bin\Release\LeastSquare-TestIirPZII.pdb %DirFile%
call :xcopym /y /r /f LeastSquare-TestReal\bin\Release\LeastSquare-TestReal.exe %DirFile%
call :xcopym /y /r /f LeastSquare-TestReal\bin\Release\LeastSquare-TestReal.pdb %DirFile%

goto :eof

:xcopym 
  xcopy %1 %2 %3 %4 %5
  IF ErrorLevel 1 GOTO :Err
  goto :eof   
        
:Err     
   pause

