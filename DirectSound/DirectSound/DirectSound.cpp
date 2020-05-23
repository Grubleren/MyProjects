// DirectSound.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "Dsound.h"
#include <stdexcept>
using namespace std;


void CopyBuffer(int* bufPos, int &bufId, int bufferLength, bool &ready, byte** pBuffer, byte* source, int len)
{
	int l = bufferLength - bufPos[bufId];

	if (len < l)
	{
		memcpy(pBuffer[bufId] + bufPos[bufId], source, len);
		bufPos[bufId] += len;
	}
	else if (len <= l + bufferLength)
	{
		memcpy(pBuffer[bufId] + bufPos[bufId], source, l);
		bufId = 1 - bufId;
		memcpy(pBuffer[bufId], source + l, len - l);
		bufPos[bufId] = len - l;
		ready = true;
	}
	else
		throw runtime_error("Buffer error");
}


int _tmain(int argc, _TCHAR* argv[])
{
	LPDIRECTSOUNDCAPTURE8 lplpDSC;

	HRESULT result = DirectSoundCaptureCreate8(NULL, &lplpDSC, NULL);

	int fs = 48000;

	WAVEFORMATEX wave;
	wave.wFormatTag = WAVE_FORMAT_PCM;
	wave.nChannels = 2;
	wave.nSamplesPerSec = fs;
	wave.nAvgBytesPerSec = fs * 2 * 2;
	wave.nBlockAlign = 4;
	wave.wBitsPerSample = 16;
	wave.cbSize = sizeof(WAVEFORMATEX);


	DSCBUFFERDESC DSCBufferDesc;
	DSCBufferDesc.dwBufferBytes = 48000 * wave.nBlockAlign ;
	DSCBufferDesc.dwFlags = 0;
	DSCBufferDesc.dwFXCount = 0;
	DSCBufferDesc.dwReserved = 0;
	DSCBufferDesc.dwSize = sizeof(DSCBUFFERDESC);
	DSCBufferDesc.lpDSCFXDesc = NULL;
	DSCBufferDesc.lpwfxFormat = &wave;

	LPDIRECTSOUNDCAPTUREBUFFER  pDSCBuffer;

	result = lplpDSC->CreateCaptureBuffer(&DSCBufferDesc, &pDSCBuffer, NULL);

	pDSCBuffer->Start(DSCBSTART_LOOPING);

	LPVOID  pvAudioPtr1;
	DWORD  dwAudioBytes1;
	LPVOID pvAudioPtr2;
	DWORD dwAudioBytes2;

	DWORD readPos;
	DWORD capturePos;

	DWORD offset = 0;
	int nBytes; 
	int bufferLength = 4800 * wave.nBlockAlign;

	byte** pBuffer = (byte**)malloc(4 * 2);
	pBuffer[0] = (byte*)malloc(bufferLength);
	pBuffer[1] = (byte*)malloc(bufferLength);
	byte* tBuffer = (byte*)malloc(bufferLength);

	int* bufferPos = (int*)malloc(4 * 2);
	bufferPos[0] = 0;
	bufferPos[1] = 0;

	int bufId = 0;
	bool ready = false;

	FILE* fp;

	fp = fopen("sound.raw", "wb");
	int count = 0;

	for (int i =0;i< 100;i++)
	{
		Sleep(50);
		result = pDSCBuffer->GetCurrentPosition(&capturePos, &readPos);
		nBytes = readPos - offset;
		if (nBytes < 0)
			nBytes += DSCBufferDesc.dwBufferBytes;

		result = pDSCBuffer->Lock(offset, nBytes, &pvAudioPtr1, &dwAudioBytes1, &pvAudioPtr2, &dwAudioBytes2, 0);
		memcpy(tBuffer, pvAudioPtr1, dwAudioBytes1);
		memcpy(tBuffer + dwAudioBytes1, pvAudioPtr2, dwAudioBytes2);
		CopyBuffer(bufferPos, bufId, bufferLength, ready, pBuffer, (byte*)tBuffer, dwAudioBytes1 + dwAudioBytes2);
		
		offset = readPos;
		result = pDSCBuffer->Unlock(pvAudioPtr1, dwAudioBytes1, pvAudioPtr2, dwAudioBytes2);

		if (ready)
		{
			printf("ready %d\n", count);
			ready = false;
			fwrite(pBuffer[1 - bufId], 1, bufferLength, fp);
			count++;
		}
	}

	fflush(fp);

	return 0;
}

