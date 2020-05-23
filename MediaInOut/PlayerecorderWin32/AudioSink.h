#ifndef AUDIO_SINK_H
#define AUDIO_SINK_H

#include "stdafx.h"

typedef struct MyAudioSink
{
	HRESULT(*Initialize)(struct MyAudioSink* me);
	HRESULT(*Free)(struct MyAudioSink* me);
	HRESULT(*GetFormat)(struct MyAudioSink* me, WAVEFORMATEX* wfx);
	HRESULT(*SetFormat)(struct MyAudioSink* me, WAVEFORMATEX wfx);
	HRESULT(*CopyData)(struct MyAudioSink* me, UINT32 bufferCount, BYTE* pData, BOOL* bDone);
	HRESULT(*GetData)(struct MyAudioSink* me, UINT32 bufferCount, BYTE* pData, DWORD* flags);

	WAVEFORMATEX wfx;
	int bufLen;
	BYTE* pBuffer;
	unsigned int writePos;
	unsigned int readPos;
	unsigned int availableForWrite;
	CRITICAL_SECTION criticalSection;

}*pMyAudioSink;

void NewAudioSink(pMyAudioSink me);

#endif // AUDIO_SINK_H
