#include "stdafx.h"
#include "Filtering.h"
#include "filter.h"

PWAVEHDR pWaveHdrIn1;
PWAVEHDR pWaveHdrIn2;
PWAVEHDR pWaveHdrOut1;
PWAVEHDR pWaveHdrOut2;
PWAVEHDR pWaveHdrTmp;

PBYTE pBufferIn1;
PBYTE pBufferIn2;
PBYTE pBufferOut1;
PBYTE pBufferOut2;

HWAVEIN hwi;
HWAVEOUT hwo;

MMRESULT result;

int bufferLength = 2400;
short* inputBuffer;
short* outputBuffer;

DLLEXPORT void DLLCALL Start()
{
	WAVEFORMATEX waveform;

	waveform.wFormatTag = WAVE_FORMAT_PCM;
	waveform.nChannels = 1;
	waveform.nSamplesPerSec = 48000;
	waveform.nAvgBytesPerSec = 96000;
	waveform.nBlockAlign = 2;
	waveform.wBitsPerSample = 16;
	waveform.cbSize = 0;

	result = waveInOpen(&hwi, WAVE_MAPPER, &waveform, (DWORD_PTR)waveInProc, 0, CALLBACK_FUNCTION);

	pBufferIn1 = (PBYTE)malloc(bufferLength * 2);
	pBufferIn2 = (PBYTE)malloc(bufferLength * 2);

	pWaveHdrIn1 = (PWAVEHDR)malloc(sizeof (WAVEHDR));
	pWaveHdrIn2 = (PWAVEHDR)malloc(sizeof (WAVEHDR));


	pWaveHdrIn1->lpData = (LPSTR)pBufferIn1;
	pWaveHdrIn1->dwBufferLength = bufferLength * 2;
	pWaveHdrIn1->dwBytesRecorded = 0;
	pWaveHdrIn1->dwUser = 0;
	pWaveHdrIn1->dwFlags = 0;
	pWaveHdrIn1->dwLoops = 1;
	pWaveHdrIn1->lpNext = NULL;
	pWaveHdrIn1->reserved = 0;


	pWaveHdrIn2->lpData = (LPSTR)pBufferIn2;
	pWaveHdrIn2->dwBufferLength = bufferLength * 2;
	pWaveHdrIn2->dwBytesRecorded = 0;
	pWaveHdrIn2->dwUser = 0;
	pWaveHdrIn2->dwFlags = 0;
	pWaveHdrIn2->dwLoops = 1;
	pWaveHdrIn2->lpNext = NULL;
	pWaveHdrIn2->reserved = 0;

	result = waveInPrepareHeader(hwi, pWaveHdrIn1, sizeof (WAVEHDR));
	result = waveInPrepareHeader(hwi, pWaveHdrIn2, sizeof (WAVEHDR));

	result = waveInAddBuffer(hwi, pWaveHdrIn1, sizeof (WAVEHDR));
	result = waveInAddBuffer(hwi, pWaveHdrIn2, sizeof (WAVEHDR));


	result = waveOutOpen(&hwo, WAVE_MAPPER, &waveform, (DWORD_PTR)waveOutProc, 0, CALLBACK_FUNCTION);

	pBufferOut1 = (PBYTE)malloc(bufferLength * 2);
	pBufferOut2 = (PBYTE)malloc(bufferLength * 2);

	pWaveHdrOut1 = (PWAVEHDR)malloc(sizeof (WAVEHDR));
	pWaveHdrOut2 = (PWAVEHDR)malloc(sizeof (WAVEHDR));

	pWaveHdrOut1->lpData = (LPSTR)pBufferOut1;
	pWaveHdrOut1->dwBufferLength = bufferLength * 2;
	pWaveHdrOut1->dwBytesRecorded = 0;
	pWaveHdrOut1->dwUser = 0;
	pWaveHdrOut1->dwFlags = WHDR_BEGINLOOP | WHDR_ENDLOOP;
	pWaveHdrOut1->dwLoops = 1;
	pWaveHdrOut1->lpNext = NULL;
	pWaveHdrOut1->reserved = 0;

	pWaveHdrOut2->lpData = (LPSTR)pBufferOut2;
	pWaveHdrOut2->dwBufferLength = bufferLength * 2;
	pWaveHdrOut2->dwBytesRecorded = 0;
	pWaveHdrOut2->dwUser = 0;
	pWaveHdrOut2->dwFlags = WHDR_BEGINLOOP | WHDR_ENDLOOP;
	pWaveHdrOut2->dwLoops = 1;
	pWaveHdrOut2->lpNext = NULL;
	pWaveHdrOut2->reserved = 0;

	pWaveHdrTmp = pWaveHdrOut1;

	result = waveOutPrepareHeader(hwo, pWaveHdrOut1, sizeof (WAVEHDR));
	result = waveOutPrepareHeader(hwo, pWaveHdrOut2, sizeof (WAVEHDR));

	result = waveInStart(hwi);

}


void CALLBACK waveInProc(HWAVEIN hwi, UINT uMsg, DWORD_PTR dwInstance, DWORD_PTR dwParam1, DWORD_PTR dwParam2)
{
	switch (uMsg)
	{
	case MM_WIM_OPEN:		// Wave input opened
		break;
	case MM_WIM_DATA:		// Wave input data available

		inputBuffer = (short*)((PWAVEHDR)dwParam1)->lpData;
		outputBuffer = (short*)((PWAVEHDR)pWaveHdrTmp)->lpData;

		Filtering(inputBuffer, outputBuffer, bufferLength);

		result = waveInAddBuffer(hwi, (PWAVEHDR)dwParam1, sizeof (WAVEHDR));

		waveOutWrite(hwo, pWaveHdrTmp, sizeof (WAVEHDR));

		pWaveHdrTmp = pWaveHdrTmp == pWaveHdrOut1 ? pWaveHdrOut2 : pWaveHdrOut1;

		break;

	case MM_WIM_CLOSE:

		free(pBufferIn1);
		free(pBufferIn2);
		free(pBufferOut1);
		free(pBufferOut2);

		free(pWaveHdrIn1);
		free(pWaveHdrIn2);
		free(pWaveHdrOut1);
		free(pWaveHdrOut2);

		break;
	}
}

void CALLBACK waveOutProc(HWAVEOUT hwo, UINT uMsg, DWORD_PTR dwInstance, DWORD_PTR dwParam1, DWORD_PTR dwParam2)
{
	switch (uMsg)
	{
	case MM_WOM_OPEN:

		break;
	}
}

DLLEXPORT void DLLCALL Stop()
{
	waveInStop(hwi);
	waveInClose(hwi);

	waveOutClose(hwo);
}
