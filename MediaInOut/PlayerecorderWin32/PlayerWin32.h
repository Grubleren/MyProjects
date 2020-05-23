#ifndef PLAYERWIN32_H
#define PLAYERWIN32_H

#include "stdafx.h"
#include "AudioSource.h"

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl

DWORD WINAPI StartPlayer(LPVOID lpParam);

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT bool DLLCALL InitPlayer(int nChannels, int fs, int internalBufLen, int externalBufLen);
	DLLEXPORT void DLLCALL StopPlayer();
	DLLEXPORT bool DLLCALL Play(int nBuffer, byte* pBuffer);

#ifdef __cplusplus
}
#endif
#endif