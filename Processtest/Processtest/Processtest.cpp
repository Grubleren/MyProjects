// Processtest.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "windows.h"


int _tmain(int argc, _TCHAR* argv[])
{
	while (true)
	{
		wchar_t*  s = new wchar_t[5];
		int data = 0x1234;
		int a = (int)&s;
		int d = (int)&data;
		s[0] = (a & 0x000000ff);
		s[1] = (a & 0x0000ff00) >> 8;
		s[2] = (a & 0x00ff0000) >> 16;
		s[3] = (a & 0xff000000) >> 24;
		s[4] = 0;

		OutputDebugString(s);

		Sleep(1000);

	}

	return 0;
}

