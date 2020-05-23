// DLLinjection.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include <windows.h>
#include <stdio.h>
#include <tlhelp32.h>
#include <shlwapi.h>

#define PROCESS_NAME L"WindowsFormsApplication5"
#define DLL_NAME "C:\\My Projects\\DLLinjection\\Debug\\DLLinjectionDLL.dll"


//I could just use PROCESS_ALL_ACCESS but it's always best to use the absolute bare minimum of priveleges, so that your code works in as 
//many circumstances as possible.
#define CREATE_THREAD_ACCESS (PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ)

unsigned long GetTargetProcessIdFromProcname()
{
	PROCESSENTRY32 pe;
	HANDLE thSnapshot;
	BOOL retval, ProcFound = false;

	thSnapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);

	if(thSnapshot == INVALID_HANDLE_VALUE)
	{
		MessageBox(NULL, L"Error: unable to create toolhelp snapshot", L"Loader", NULL);
		return false;
	}

	pe.dwSize = sizeof(PROCESSENTRY32);

	retval = Process32First(thSnapshot, &pe);

	while(retval)
	{
		if(StrStrI(pe.szExeFile, PROCESS_NAME) )
		{
			ProcFound = true;
			break;
		}

		retval    = Process32Next(thSnapshot,&pe);
		pe.dwSize = sizeof(PROCESSENTRY32);
	}

	if (ProcFound)
		return pe.th32ProcessID;
	else
		return 0;
}

bool InjectDLL()
{
	LPVOID RemoteString, LoadLibraryA;

	DWORD ProcessID = GetTargetProcessIdFromProcname();
	if (!ProcessID)
		return false;

	HANDLE Process = OpenProcess(CREATE_THREAD_ACCESS, FALSE, ProcessID);
	if (!Process)
		return false;

	LoadLibraryA = (LPVOID)GetProcAddress(GetModuleHandle(L"kernel32.dll"), "LoadLibraryA");
	if (!LoadLibraryA)
		return false;

	RemoteString = (LPVOID)VirtualAllocEx(Process, NULL, strlen(DLL_NAME), MEM_RESERVE|MEM_COMMIT, PAGE_READWRITE);
	if (!RemoteString)
		return false;

	BOOL b = WriteProcessMemory(Process, (LPVOID)RemoteString, DLL_NAME, strlen(DLL_NAME), NULL);
	if (!b)
		return false;

	HANDLE h = CreateRemoteThread(Process, NULL, NULL, (LPTHREAD_START_ROUTINE)LoadLibraryA, (LPVOID)RemoteString, NULL, NULL);   
	if (!h)
		return false;

	CloseHandle(Process);

	return true;
}

int _tmain(int argc, _TCHAR* argv[])
{
	if (!InjectDLL())
		MessageBox(0, L"Could not inject", L"Sorry", MB_OK);

	return 0;
}

