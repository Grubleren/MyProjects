#ifndef AUDIO_SOURCE_H
#define AUDIO_SOURCE_H

#include "stdafx.h"

typedef struct MyAudioSource
{
	HRESULT(*Initialize)(struct MyAudioSource* me);
	HRESULT(*Free)(struct MyAudioSource* me);
	HRESULT(*GetFormat)(struct MyAudioSource* me, WAVEFORMATEX* wfx);
	HRESULT(*SetFormat)(struct MyAudioSource* me, WAVEFORMATEX wfx);
	HRESULT(*LoadData)(struct MyAudioSource* me, UINT32 bufferCount, BYTE* pData, DWORD* flags);
	HRESULT(*AddData)(struct MyAudioSource* me, UINT32 bufferCount, BYTE* pData, DWORD* flags);

	WAVEFORMATEX wfx;
	int bufLen;
	BYTE* pBuffer;
	unsigned int writePos;
	unsigned int readPos;
	unsigned int availableForWrite;
	CRITICAL_SECTION criticalSection;

}*pMyAudioSource;

void NewAudioSource(pMyAudioSource me);

#endif // AUDIO_SOURCE_H
