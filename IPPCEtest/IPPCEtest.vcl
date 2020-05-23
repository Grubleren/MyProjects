<html>
<body>
<pre>
<h1>Build Log</h1>
<h3>
--------------------Configuration: IPPCEtest - Win32 (WCE ARM) Release--------------------
</h3>
<h3>Command Lines</h3>
Creating temporary file "C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP48.tmp" with contents
[
/nologo /W3 /D _WIN32_WCE=300 /D "WIN32_PLATFORM_PSPC" /D "ARM" /D "_ARM_" /D UNDER_CE=300 /D "UNICODE" /D "_UNICODE" /D "NDEBUG" /Fp"ARMRel/IPPCEtest.pch" /Yu"stdafx.h" /Fo"ARMRel/" /Oxs /MC /c 
"C:\My projects\IPPCEtest\IPPCEtest.cpp"
]
Creating command line "clarm.exe @C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP48.tmp" 
Creating temporary file "C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP49.tmp" with contents
[
commctrl.lib coredll.lib aygshell.lib ippSP_SA111WCE_r.lib /nologo /base:"0x00010000" /stack:0x10000,0x1000 /entry:"WinMainCRTStartup" /incremental:no /pdb:"ARMRel/IPPCEtest.pdb" /nodefaultlib:"libc.lib /nodefaultlib:libcd.lib /nodefaultlib:libcmt.lib /nodefaultlib:libcmtd.lib /nodefaultlib:msvcrt.lib /nodefaultlib:msvcrtd.lib /nodefaultlib:oldnames.lib" /out:"ARMRel/IPPCEtest.exe" /subsystem:windowsce,3.00 /align:"4096" /MACHINE:ARM 
".\ARMRel\IPPCEtest.obj"
".\ARMRel\StdAfx.obj"
".\ARMRel\IPPCEtest.res"
]
Creating command line "link.exe @C:\DOCUME~1\jhee\LOCALS~1\Temp\RSP49.tmp"
<h3>Output Window</h3>
Compiling...
IPPCEtest.cpp
Linking...



<h3>Results</h3>
IPPCEtest.exe - 0 error(s), 0 warning(s)
</pre>
</body>
</html>
