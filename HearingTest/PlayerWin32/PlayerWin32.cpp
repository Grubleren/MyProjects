// SoundCardWin32.cpp : Defines the exported functions for the DLL application.
//

#include "stdafx.h"
#include "PlayerWin32.h"
#include "mmreg.h"
#include "mmdeviceapi.h"
#include "Functiondiscoverykeys_devpkey.h"
#include "Audioclient.h"
#include "stdio.h"
#include "propkey.h"
#include "time.h"

PWAVEHDR pWaveHdrOut[2];

int nBuffer = 0;

HWAVEOUT hwo = NULL;

MMRESULT result;

HANDLE event;
double dt;


DLLEXPORT void DLLCALL Start(PBYTE pBufferOut0, PBYTE pBufferOut1, UINT fs, UINT channels, UINT bufferLength)
{

	WAVEFORMATEX wave;
	wave.wFormatTag = WAVE_FORMAT_PCM;
	wave.nChannels = channels;
	wave.nSamplesPerSec = fs;
	wave.nBlockAlign = 2 * channels;
	wave.nAvgBytesPerSec = fs* wave.nBlockAlign;
	wave.wBitsPerSample = 16;
	wave.cbSize = sizeof(WAVEFORMATEX);

	result = waveOutOpen(&hwo, WAVE_MAPPER, &wave, (DWORD_PTR)waveOutProc, 0, CALLBACK_FUNCTION);

	for (int i = 0; i < 2; i++)
	{
		pWaveHdrOut[i] = (PWAVEHDR)malloc(sizeof (WAVEHDR));
		pWaveHdrOut[i]->dwBufferLength = bufferLength * wave.nBlockAlign;
		pWaveHdrOut[i]->dwBytesRecorded = 0;
		pWaveHdrOut[i]->dwUser = 0;
		pWaveHdrOut[i]->dwFlags = 0;
		pWaveHdrOut[i]->dwLoops = 1;
		pWaveHdrOut[i]->lpNext = NULL;
		pWaveHdrOut[i]->reserved = 0;
	}

	pWaveHdrOut[0]->lpData = (LPSTR)pBufferOut0;
	pWaveHdrOut[1]->lpData = (LPSTR)pBufferOut1;

	result = waveOutPrepareHeader(hwo, pWaveHdrOut[0], sizeof (WAVEHDR));
	result = waveOutPrepareHeader(hwo, pWaveHdrOut[1], sizeof (WAVEHDR));

	event = CreateEvent(
		NULL,               // default security attributes
		FALSE,               // auto-reset event
		FALSE,              // initial state is nonsignaled
		TEXT("Event")  // object name
		);

}

DLLEXPORT void DLLCALL PlayIt(int nBuffer)
{
	result = waveOutWrite(hwo, pWaveHdrOut[nBuffer], sizeof (WAVEHDR));
}

DLLEXPORT void DLLCALL CloseIt()
{
	Wait();
	result = waveOutClose(hwo);
	Wait();
	CloseHandle(event);
}

DLLEXPORT void DLLCALL Wait()
{
	LARGE_INTEGER t1, t2, f;
	QueryPerformanceFrequency(&f);
	QueryPerformanceCounter(&t1);
	
	DWORD state = WaitForSingleObject(event, 1000);
	
	QueryPerformanceCounter(&t2);
	dt = (t2.QuadPart - t1.QuadPart) *1000.0/f.QuadPart;
}

void CALLBACK waveOutProc(HWAVEOUT hwo, UINT uMsg, DWORD_PTR dwInstance, DWORD_PTR dwParam1, DWORD_PTR dwParam2)
{
	switch (uMsg)
	{
	case MM_WOM_OPEN:		// Wave input opened
		break;
	case MM_WOM_DONE:		// Wave input data available

		SetEvent(event);
		break;

	case MM_WOM_CLOSE:

		free(pWaveHdrOut[0]);
		free(pWaveHdrOut[1]);
		hwo = NULL;

		SetEvent(event);

		break;
	}
}

