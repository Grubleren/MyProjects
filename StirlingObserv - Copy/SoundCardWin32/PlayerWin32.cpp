
#include "stdafx.h"
#include "mmdeviceapi.h"
#include "audioclient.h"
#include "PlayerWin32.h"

static LPDIRECTSOUND8 pDS;
static LPDIRECTSOUNDBUFFER  pDSBuffer;
static DSBUFFERDESC DSBufferDesc;
static WAVEFORMATEX wavep;

static int playBufferLength;
static HRESULT result;
static int bufferAddr;
static int runNumber;

DLLEXPORT bool DLLCALL InitPlayer(int nChannels, int bufferLength, int fs)
{
	playBufferLength = bufferLength;

	result = DirectSoundCreate8(NULL, &pDS, NULL);

	wavep.wFormatTag = WAVE_FORMAT_PCM;
	wavep.nSamplesPerSec = fs;
	wavep.nChannels = nChannels;
	wavep.nBlockAlign = 2 * wavep.nChannels;
	wavep.nAvgBytesPerSec = wavep.nSamplesPerSec * wavep.nBlockAlign;
	wavep.wBitsPerSample = 8 * wavep.nBlockAlign / wavep.nChannels;
	wavep.cbSize = sizeof(WAVEFORMATEX);

	DSBufferDesc.dwBufferBytes = playBufferLength;
	DSBufferDesc.dwFlags = 0;
	DSBufferDesc.dwReserved = 0;
	DSBufferDesc.dwSize = sizeof(DSCBUFFERDESC);
	DSBufferDesc.lpwfxFormat = &wavep;
	DSBufferDesc.guid3DAlgorithm =  GUID_NULL;

	HWND hWnd = GetForegroundWindow();
	if (hWnd == NULL)
	{
		hWnd = GetDesktopWindow();
	}

	result = pDS->SetCooperativeLevel(hWnd, DSSCL_PRIORITY);

	result = pDS->CreateSoundBuffer(&DSBufferDesc, &pDSBuffer, NULL);
	runNumber = 0;
	return true;
}

DLLEXPORT int DLLCALL Play(int dataBufferLength, byte* pBuffer)
{
	VOID* p1;
	VOID* p2;
	DWORD p1Len;
	DWORD p2Len;

	DWORD pos1;
	DWORD pos2;

	if (runNumber == 0)
	{
		result = pDSBuffer->Lock(0, dataBufferLength, &p1, &p1Len, &p2, &p2Len, 0);

		if (p2Len == 0)
			memcpy(p1, pBuffer, p1Len);
		else
		{
			memcpy(p1, pBuffer, p1Len);
			memcpy(p2, pBuffer + p1Len, p2Len);
		}
		result = pDSBuffer->Unlock(p1, p1Len, p2, p2Len);

		result = pDSBuffer->Play(0, 0, DSBPLAY_LOOPING);
		bufferAddr = dataBufferLength;
		runNumber = 1;
	}
	else if (runNumber >= 1)
	{
		result = pDSBuffer->Lock(bufferAddr, dataBufferLength, &p1, &p1Len, &p2, &p2Len, 0);

		bufferAddr = dataBufferLength - bufferAddr;
		if (p2Len == 0)
			memcpy(p1, pBuffer, p1Len);
		else
		{
			memcpy(p1, pBuffer, p1Len);
			memcpy(p2, pBuffer + p1Len, p2Len);
		}
		result = pDSBuffer->Unlock(p1, p1Len, p2, p2Len);
		runNumber++;
		pos1 = bufferAddr;
		while (pos1 - bufferAddr < dataBufferLength)
		{
			pDSBuffer->GetCurrentPosition(&pos1, &pos2);
			Sleep(1);
		}

	}
	return runNumber-1;

}

DLLEXPORT bool DLLCALL StopPlaying()
{
	pDSBuffer->Stop();
	pDSBuffer->Release();
	pDS->Release();

	return true;
}