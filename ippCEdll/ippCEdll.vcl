<html>
<body>
<pre>
<h1>Build Log</h1>
<h3>
--------------------Configuration: ippCEdll - Win32 (WCE ARM) Release--------------------
</h3>
<h3>Command Lines</h3>
Creating temporary file "C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP151.tmp" with contents
[
/nologo /W3 /GX- /D _WIN32_WCE=300 /D "WIN32_PLATFORM_PSPC=310" /D "ARM" /D "_ARM_" /D UNDER_CE=300 /D "UNICODE" /D "_UNICODE" /D "NDEBUG" /D "_USRDLL" /D "IPPCEDLL_EXPORTS" /Fp"ARMRel/ippCEdll.pch" /Yu"stdafx.h" /Fo"ARMRel/" /Oxs /MC  /c 
"C:\My projects\ippCEdll\ippCEdll.cpp"
]
Creating command line "clarm.exe @C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP151.tmp" 
Creating temporary file "C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP152.tmp" with contents
[
/nologo /W3 /GX- /D _WIN32_WCE=300 /D "WIN32_PLATFORM_PSPC=310" /D "ARM" /D "_ARM_" /D UNDER_CE=300 /D "UNICODE" /D "_UNICODE" /D "NDEBUG" /D "_USRDLL" /D "IPPCEDLL_EXPORTS" /Fp"ARMRel/ippCEdll.pch" /Yc"stdafx.h" /Fo"ARMRel/" /Oxs /MC  /c 
"C:\My projects\ippCEdll\StdAfx.cpp"
]
Creating command line "clarm.exe @C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP152.tmp" 
Creating temporary file "C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP153.tmp" with contents
[
commctrl.lib coredll.lib   /nologo /base:"0x00100000" /stack:0x10000,0x1000 /entry:"_DllMainCRTStartup" /dll /incremental:no /pdb:"ARMRel/ippCEdll.pdb" /nodefaultlib:"libc.lib /nodefaultlib:libcd.lib /nodefaultlib:libcmt.lib /nodefaultlib:libcmtd.lib /nodefaultlib:msvcrt.lib /nodefaultlib:msvcrtd.lib /nodefaultlib:oldnames.lib" /out:"ARMRel/ippCEdll.dll" /implib:"ARMRel/ippCEdll.lib" /subsystem:windowsce,3.00 /align:"4096" /MACHINE:ARM   
".\ARMRel\StdAfx.obj"
".\ARMRel\ippCEdll.obj"
]
Creating command line "link.exe @C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP153.tmp"
<h3>Output Window</h3>
Compiling...
StdAfx.cpp
Compiling...
ippCEdll.cpp
Linking...
   Creating library ARMRel/ippCEdll.lib and object ARMRel/ippCEdll.exp



<h3>Results</h3>
ippCEdll.dll - 0 error(s), 0 warning(s)
</pre>
</body>
</html>
