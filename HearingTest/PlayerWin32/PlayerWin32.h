#ifndef PLAYERWIN32_H
#define PLAYERWIN32_H

#include "mmsystem.h"
#include "stdlib.h"

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl

void CALLBACK waveOutProc(HWAVEOUT hwo, UINT uMsg, DWORD_PTR dwInstance, DWORD_PTR dwParam1, DWORD_PTR dwParam2);


#ifdef __cplusplus
extern "C" {
#endif
	DLLEXPORT void DLLCALL Start(PBYTE pBufferOut1, PBYTE pBufferOut2, UINT fs, UINT channels, UINT bufferLength);
	DLLEXPORT void DLLCALL PlayIt(int nBuffer);
	DLLEXPORT void DLLCALL Wait();
	DLLEXPORT void DLLCALL CloseIt();

#ifdef __cplusplus
}
#endif
#endif