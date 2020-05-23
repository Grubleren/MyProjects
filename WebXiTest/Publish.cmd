@echo off

rem
rem This batch file publishes a target (a binary file produced by Visual Studio)
rem to the appropriate publish directory.
rem It employs heuristics when determining whether the target file is built for
rem the PC platform or an embedded platform, and whether the target is built in
rem debug- or release configuration.
rem
rem It takes one parameter: the path to and name of the target file (without
rem file extension).
rem


rem Path to and name of the target file that must be published (without file extension)
set TARGET_NAME=%1

rem Optional path below the publish directory to store the target file
set PUBLISH_PATH=%2

call :determine_platform
call :determine_architecture
call :determine_configuration

rem Set current directory to the location of this batch file
cd %~d0%~p0

set ARCH_PATH=
if %ARCHITECTURE%==x64 (
    set ARCH_PATH=%ARCHITECTURE%\
)

set PUBLISH_DIR="..\..\..\Bilbo\Instrumentation\Instrumentation\Publish\%PLATFORM%\%ARCH_PATH%%CONFIGURATION%\%PUBLISH_PATH%\"

rem Copy target file (exe or dll)
if exist %TARGET_NAME%.exe (
    call :docopy %TARGET_NAME%.exe
) else (
    if exist %TARGET_NAME%.dll (
        call :docopy %TARGET_NAME%.dll
        rem Copy import library too, if it exists
        if exist %TARGET_NAME%.lib (
            call :docopy %TARGET_NAME%.lib
        )
 	rem Copy type library too, if it exists
        if exist %TARGET_NAME%.tlb (
            call :docopy %TARGET_NAME%.tlb
        )
    ) else (
        if exist %TARGET_NAME%.lib (
            call :docopy %TARGET_NAME%.lib
        ) else (
            goto :Err
        )
    )
)

rem Copy pdb file if it exists
if exist %TARGET_NAME%.pdb (
    call :docopy %TARGET_NAME%.pdb
) else (
    echo Warning -  pdb file not found for target %TARGET_NAME%
)

goto :eof


:docopy 
    if not exist %PUBLISH_DIR% mkdir %PUBLISH_DIR%
    xcopy /y /r /f %1 %PUBLISH_DIR%
    if ErrorLevel 1 goto :Err
    goto :eof   
        
:determine_platform 
    rem If the string "LanxiModule (ARMV4I)" appears in the target name/path,
    rem we assume that this target contains embedded code.

    echo %TARGET_NAME% | find /c /i "LanxiModule (ARMV4I)" > NUL

    if ErrorLevel 1 goto :not_lanxi
    set PLATFORM=Embedded
    goto :done_embedded

    :not_lanxi	
    echo %TARGET_NAME% | find /c /i "Type22x0 - Windows CE 7.0 (ARMV4I)" > NUL

    if ErrorLevel 1 goto :not_22x0G4
    set PLATFORM=Embedded
    goto :done_embedded

    :not_22x0G4	
    echo %TARGET_NAME% | find /c /i "Type22x0 - Windows CE 5.0 (ARMV4I)" > NUL

    if ErrorLevel 1 goto :not_embedded
    set PLATFORM=Embedded
    goto :done_embedded

    :not_embedded
    set PLATFORM=PC
    :done_embedded

    goto :eof   

:determine_architecture
    rem If the target is built for platform "PC", determine if
    rem it is for x86 or x64 and set ARCHITECTURE accordingly.

    if not %PLATFORM%==PC (
        set ARCHITECTURE=Unknown
        goto :eof
    )

    echo %TARGET_NAME% | find /c /i "x64" > NUL

    if not ErrorLevel 1 (
        set ARCHITECTURE=x64
        goto :eof
    )

    set ARCHITECTURE=x86
    goto :eof

:determine_configuration
    rem If the word \Release\ appears in the target name/path,
    rem we assume the build configuration to Release. If not,
    rem Debug configuration is assumed.

    echo %TARGET_NAME% | find /c /i "\Release\" > NUL

    if ErrorLevel 1 goto :not_release
    set CONFIGURATION=Release
    goto :done_release
    :not_release
    set CONFIGURATION=Debug
    :done_release

    goto :eof   
        
:Err     
    exit 1
