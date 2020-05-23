#ifndef RECORDERWIN32_H
#define RECORDERWIN32_H

#include "stdafx.h"
#include "AudioSink.h"

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl

DWORD WINAPI StartRecorder(LPVOID lpParam);

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT bool DLLCALL InitRecorder(int nChannels, int fs, int internalBufLen, int externalBufLen);
	DLLEXPORT void DLLCALL StopRecorder();
	DLLEXPORT bool DLLCALL Record(int nBuffer, byte* pBuffer);

#ifdef __cplusplus
}
#endif
#endif