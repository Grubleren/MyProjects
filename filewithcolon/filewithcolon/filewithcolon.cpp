// filewithcolon.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"


int _tmain(int argc, _TCHAR* argv[])
{

	WIN32_FIND_DATA data, data1;
	WCHAR dir[260] = L"G:/PVRRECORD/";
	HANDLE h = FindFirstFile(L"G:/PVRRECORD/2013-0509-0827-HD DR1-Kyst til kyst - Thyborøn til Filsø*", &data);

	WCHAR* path = wcscat(dir, data.cFileName);
	h = FindFirstFile(path, &data1);
	FindNextFile(h, &data1);
	FindNextFile(h, &data1);


	//data.cAlternateFileName[0] = L'X';
	//data.cAlternateFileName[1] = L'\0';

	//h = FindFirstFile(L"G:/PVRRECORD/X", &data);

	return 0;
}

