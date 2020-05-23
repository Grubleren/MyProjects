
cd "%~dp0"

set publishDir= ..\publish

xcopy /y /r /f WaveIO-Test\bin\Release\WaveIO-Test.dll %publishDir%
xcopy /y /r /f WaveIO-Test\bin\Release\WaveIO-Test.pdb %publishDir%

