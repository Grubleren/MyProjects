// DLLinjectionDLL.h

#include "stdafx.h"
#include <windows.h>

BOOL WINAPI DllMain(HINSTANCE hinstDLL, DWORD fdwReason, LPVOID lpvReserved)
{
	switch(fdwReason)
	{
		case DLL_PROCESS_ATTACH:
			MessageBox(0, L"Hello", L"yeah", MB_OK);
			break;
	}

	return 0;
}
