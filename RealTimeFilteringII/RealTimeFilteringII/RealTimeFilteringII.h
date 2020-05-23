#ifndef REALTIEMFILTERING_H
#define REALTIEMFILTERING_H

#include "stdafx.h"

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl

#ifdef __cplusplus
extern "C" {
#endif

	void LoadIppDll();
	DWORD WINAPI Go(void* data);
	int AdjustPos(int i);
	int Wait();
	void Filter();
	DLLEXPORT BOOL DLLCALL Init(int L, int P, double* h, int fs);
	DLLEXPORT void DLLCALL Free();
	DLLEXPORT void DLLCALL Start();
	DLLEXPORT void DLLCALL Stop();
	DLLEXPORT void DLLCALL Status(int& gap, short& ovlIn, short& ovlOut);

#ifdef __cplusplus
}
#endif
#endif