// dllInjCpp.cpp : Defines the exported functions for the DLL application.
//

#include "stdafx.h"
#include "windows.h"

extern "C"	
{
	__declspec(dllexport) void LoadDll();
}

void LoadDll()
{
	LoadLibraryW(L"dllInjCsharpdll.dll");
}