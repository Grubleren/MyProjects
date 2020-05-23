
#include "stdafx.h"
#include "audioclient.h"
#include "mmdeviceapi.h"
#include "stdio.h"
#include "stdlib.h"
#include "mmreg.h"
#include "AudioRecordingFromNet.h"

FILE* fp;

typedef struct MyAudioSink
{
	HRESULT(*SetFormat)(WAVEFORMATEX *pwfx);
	HRESULT(*CopyData)(BYTE*	pData, UINT32 numFramesAvailable, BOOL *bDone);
}*pMyAudioSink;

struct MyAudioSink myAudio;
pMyAudioSink pMySink = &myAudio;

IMMDeviceEnumerator *pEnumerator = NULL;
IMMDevice *pDevice = NULL;
IAudioClient *pAudioClient = NULL;
IAudioCaptureClient *pCaptureClient = NULL;
REFERENCE_TIME hnsActualDuration;
WAVEFORMATEX *pwfx = NULL;
BOOL error;
BOOL bDone;
HANDLE thread;

//-----------------------------------------------------------
// Record an audio stream from the default audio capture
// device. The RecordAudioStream function allocates a shared
// buffer big enough to hold one second of PCM audio data.
// The function uses this buffer to stream data from the
// capture device. The main loop runs every 1/2 second.
//-----------------------------------------------------------

// REFERENCE_TIME time units per second and per millisecond
#define REFTIMES_PER_SEC  10000000
#define REFTIMES_PER_MILLISEC  10000

#define EXIT_ON_ERROR(hres)  \
              if (FAILED(hres)) { goto Exit; }
#define SAFE_RELEASE(punk)  \
              if ((punk) != NULL)  \
			  			  			  			                  { (punk)->Release(); (punk) = NULL; }

const CLSID CLSID_MMDeviceEnumerator = __uuidof(MMDeviceEnumerator);
const IID IID_IMMDeviceEnumerator = __uuidof(IMMDeviceEnumerator);
const IID IID_IAudioClient = __uuidof(IAudioClient);
const IID IID_IAudioCaptureClient = __uuidof(IAudioCaptureClient);

static int mx;
static int et;
static int etf;

HRESULT Initialize()
{
	HRESULT hr;
	REFERENCE_TIME hnsRequestedDuration = REFTIMES_PER_SEC;
	UINT32 bufferFrameCount;

	hr = CoInitialize(0);
	hr = CoCreateInstance(
		CLSID_MMDeviceEnumerator, NULL,
		CLSCTX_ALL, IID_IMMDeviceEnumerator,
		(void**)&pEnumerator);
	EXIT_ON_ERROR(hr)

		hr = pEnumerator->GetDefaultAudioEndpoint(
		eRender, eConsole, &pDevice);
	EXIT_ON_ERROR(hr)

		hr = pDevice->Activate(
		IID_IAudioClient, CLSCTX_ALL,
		NULL, (void**)&pAudioClient);
	EXIT_ON_ERROR(hr)

		hr = pAudioClient->GetMixFormat(&pwfx);
	EXIT_ON_ERROR(hr)

		pwfx->nSamplesPerSec = 48000;
	WORD bytesPerSample = 2;
	pwfx->nChannels = 2;
	pwfx->nBlockAlign = bytesPerSample *pwfx->nChannels;
	pwfx->nAvgBytesPerSec = pwfx->nSamplesPerSec* pwfx->nBlockAlign;
	pwfx->wBitsPerSample = 8 * bytesPerSample;
	pwfx->wFormatTag = WAVE_FORMAT_PCM;
	pwfx->cbSize = 0;

	hr = pAudioClient->Initialize(
		AUDCLNT_SHAREMODE_SHARED,
		AUDCLNT_STREAMFLAGS_LOOPBACK,
		hnsRequestedDuration,
		0,
		pwfx,
		NULL);
	EXIT_ON_ERROR(hr)

		// Get the size of the allocated buffer.
		hr = pAudioClient->GetBufferSize(&bufferFrameCount);
	EXIT_ON_ERROR(hr)

		hr = pAudioClient->GetService(
		IID_IAudioCaptureClient,
		(void**)&pCaptureClient);
	EXIT_ON_ERROR(hr)

		// Calculate the actual duration of the allocated buffer.
		hnsActualDuration = (REFERENCE_TIME)REFTIMES_PER_SEC *
		bufferFrameCount / pwfx->nSamplesPerSec;

	return hr;

Exit:
	Exit();

	return hr;
}

HRESULT StartRecording()
{
	HRESULT hr;

	hr = pAudioClient->Start();  // Start recording.
	EXIT_ON_ERROR(hr)

		return hr;

Exit:
	Exit();

	return hr;
}

HRESULT StopRecording()
{
	HRESULT hr;

	hr = pAudioClient->Stop();  // Start recording.
	EXIT_ON_ERROR(hr)

		return hr;

Exit:
	Exit();

	return hr;
}

DWORD WINAPI Record(LPVOID lpParam)
{
	HRESULT hr;
	UINT32 packetLength = 0;
	BYTE *pData;
	DWORD flags;
	UINT32 numFramesAvailable;

	// Each loop fills about half of the shared buffer.
	while (bDone == FALSE)
	{
		// Sleep for half the buffer duration.
		Sleep((DWORD)(hnsActualDuration / REFTIMES_PER_MILLISEC / 2));

		hr = pCaptureClient->GetNextPacketSize(&packetLength);
		EXIT_ON_ERROR(hr)

			while (packetLength != 0)
			{
				// Get the available data in the shared buffer.
				hr = pCaptureClient->GetBuffer(
					&pData,
					&numFramesAvailable,
					&flags, NULL, NULL);
				EXIT_ON_ERROR(hr)

					if (flags & AUDCLNT_BUFFERFLAGS_SILENT)
					{
						pData = NULL;  // Tell CopyData to write silence.
					}

				// Copy the available capture data to the audio sink.
				hr = pMySink->CopyData(
					pData, numFramesAvailable, &bDone);
				EXIT_ON_ERROR(hr)

					hr = pCaptureClient->ReleaseBuffer(numFramesAvailable);
				EXIT_ON_ERROR(hr)

					hr = pCaptureClient->GetNextPacketSize(&packetLength);
				EXIT_ON_ERROR(hr)
			}
	}


Exit:
	Exit();

	return hr;
}

void Exit()
{
	CoTaskMemFree(pwfx);
	SAFE_RELEASE(pEnumerator)
		SAFE_RELEASE(pDevice)
		SAFE_RELEASE(pAudioClient)
		SAFE_RELEASE(pCaptureClient)

		error = TRUE;
}

HRESULT SetFormat(WAVEFORMATEX *pwfx)
{
	return S_OK;
}

HRESULT CopyData(BYTE*	pData, UINT32 numFramesAvailable, BOOL *bDone)
{
	if (pData != NULL)
	{
		fwrite(pData, 1, numFramesAvailable * pwfx->nBlockAlign, fp);
		etf += numFramesAvailable;
		int s = etf / 48000;
		et += s;
		etf -= s * 48000;
		int max = MININT32;
		short* dat = (short*)pData;
		for (int i = 0; i < numFramesAvailable*pwfx->nChannels; i++)
		{
			if (abs(dat[i]) > max)
				max = abs(dat[i]);
		}
		mx = max;
	}

	return S_OK;
}

DLLEXPORT void DLLCALL Init(char* filename)
{
	error = FALSE;
	bDone = FALSE;

	pMySink->SetFormat = &SetFormat;
	pMySink->CopyData = &CopyData;

	fopen_s(&fp, filename, "ab");

	Initialize();
}

DLLEXPORT int DLLCALL Start()
{
	DWORD   dwThreadId;

	if (fp == NULL || error)
		return -1;

	StartRecording();

	thread = CreateThread(
		NULL,                   // default security attributes
		0,                      // use default stack size  
		Record,					// thread function name
		NULL,					// argument to thread function 
		0,                      // use default creation flags 
		&dwThreadId);			// returns the thread identifier 

	if (thread == NULL)
		return -1;

	return 0;
}

DLLEXPORT int DLLCALL Stop()
{
	if (error)
		return -1;

	StopRecording();
	bDone = TRUE;

	WaitForMultipleObjects(1, &thread, TRUE, INFINITE);

	fclose(fp);

	return 0;
}

DLLEXPORT void DLLCALL Status(int* elapsed, int* max)
{
	*elapsed = et;
	*max = mx;
}

