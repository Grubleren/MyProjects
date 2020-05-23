#include "stdafx.h"
#include "AudioSource.h"

HRESULT Initialize(pMyAudioSource me)
{
	me->pBuffer = (BYTE*)malloc(me->bufLen);
	me->readPos = 0;
	me->writePos = 0;
	me->availableForWrite = me->bufLen;
	InitializeCriticalSection(&me->criticalSection);
	return 0;
}

HRESULT Free(pMyAudioSource me)
{
	free(me->pBuffer);
	DeleteCriticalSection(&me->criticalSection);
	return 0;
}

HRESULT GetFormat(pMyAudioSource me, WAVEFORMATEX* wfx)
{
	memcpy(wfx, &me->wfx, sizeof(WAVEFORMATEX));
	return 0;
}

HRESULT SetFormat(pMyAudioSource me, WAVEFORMATEX wfx)
{
	me->wfx = wfx;
	return 0;
}

HRESULT LoadData(pMyAudioSource me, UINT32 bufferCount, BYTE* pData, DWORD* flags)
{
	EnterCriticalSection(&me->criticalSection);
	bufferCount *= me->wfx.nBlockAlign;

	*flags = 0;

	unsigned int availableForRead = me->bufLen - me->availableForWrite;

	if (availableForRead == 0)
	{
		*flags = AUDCLNT_BUFFERFLAGS_SILENT;
		LeaveCriticalSection(&me->criticalSection);
		return 0;
	}

	if (availableForRead < (int)bufferCount)
	{
		memset(pData, 0, bufferCount);
		bufferCount = availableForRead;
	}

	unsigned int size1 = me->bufLen - me->readPos;
	unsigned int size2;
	if (size1 >= bufferCount)
	{
		size1 = bufferCount;
		size2 = 0;
	}
	else
	{
		size2 = bufferCount - size1;
	}

	memcpy(pData, me->pBuffer + me->readPos, size1);
	memcpy(pData + size1, me->pBuffer, size2);

	me->readPos = (me->readPos + bufferCount) % me->bufLen;
	me->availableForWrite += bufferCount;
	LeaveCriticalSection(&me->criticalSection);

	return 0;
}

HRESULT AddData(pMyAudioSource me, UINT32 bufferCount, BYTE* pData, DWORD* flags)
{
	EnterCriticalSection(&me->criticalSection);
	*flags = 0;

	if (me->availableForWrite < (int)bufferCount)
	{
		*flags = 1;
		LeaveCriticalSection(&me->criticalSection);
		return 0;
	}

	unsigned int size1 = me->bufLen - me->writePos;
	unsigned int size2;
	if (size1 >= bufferCount)
	{
		size1 = bufferCount;
		size2 = 0;
	}
	else
	{
		size2 = bufferCount - size1;
	}

	memcpy(me->pBuffer + me->writePos, pData, size1);
	memcpy(me->pBuffer, pData + size1, size2);

	me->writePos = (me->writePos + bufferCount) % me->bufLen;
	me->availableForWrite -= bufferCount;
	LeaveCriticalSection(&me->criticalSection);

	return 0;
}


void NewAudioSource(pMyAudioSource me)
{
	me->Initialize = &Initialize;
	me->Free = &Free;
	me->GetFormat = &GetFormat;
	me->SetFormat = &SetFormat;
	me->LoadData = &LoadData;
	me->AddData = &AddData;
}