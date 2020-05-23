
cd "%~dp0"

set publishDir= ..\publish

xcopy /y /r /f WaveIO\bin\Release\WaveIO.dll %publishDir%
xcopy /y /r /f WaveIO\bin\Release\WaveIO.pdb %publishDir%

