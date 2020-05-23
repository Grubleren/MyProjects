// Win32testdll.cpp : Defines the exported functions for the DLL application.
//

#include "stdafx.h"
#include "stdio.h"
#include "win32testdll.h"


DLLEXPORT void DLLCALL TestDllMethod()
{
	printf("Dette er en test");
}