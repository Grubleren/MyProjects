#ifndef PLAYERWIN32_H
#define PLAYERWIN32_H

#include "stdafx.h"
#include "AudioSource.h"

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT bool DLLCALL InitPlayer(int nChannels, int bufLen, int fs);
	DLLEXPORT int DLLCALL Play(int nBuffer, byte* pBuffer);
	DLLEXPORT bool DLLCALL StopPlaying();

#ifdef __cplusplus
}
#endif
#endif