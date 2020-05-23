
#include "stdafx.h"
#include "mmdeviceapi.h"
#include "audioclient.h"
#include "PlayerWin32.h"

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
const IID IID_IAudioRenderClient = __uuidof(IAudioRenderClient);

static HRESULT hr;
static WAVEFORMATEX *pwfx = NULL;
static IMMDevice *pDevice = NULL;
static IAudioClient *pAudioClient = NULL;
static IMMDeviceEnumerator *pEnumerator = NULL;
static IAudioRenderClient *pRenderClient = NULL;

static bool running;
static bool terminated;
static MyAudioSource mySource;
static pMyAudioSource pMySource = &mySource;

DLLEXPORT bool DLLCALL InitPlayer(int nChannels, int fs, int internalBufLen, int externalBufLen)
{
	running = false;
	terminated = false;

	REFERENCE_TIME hnsRequestedDuration = (long long)REFTIMES_PER_SEC * internalBufLen / fs;
	WAVEFORMATEX wave;

	wave.wFormatTag = WAVE_FORMAT_PCM;
	wave.nSamplesPerSec = fs;
	wave.nChannels = nChannels;
	wave.nBlockAlign = 2 * wave.nChannels;
	wave.nAvgBytesPerSec = wave.nSamplesPerSec * wave.nBlockAlign;
	wave.wBitsPerSample = 8 * wave.nBlockAlign / wave.nChannels;
	wave.cbSize = 0;

	NewAudioSource(pMySource);

	pMySource->bufLen = externalBufLen * wave.nBlockAlign;
	pMySource->SetFormat(pMySource, wave);
	pMySource->Initialize(pMySource);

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

		pMySource->GetFormat(pMySource, pwfx);

	hr = pAudioClient->Initialize(AUDCLNT_SHAREMODE_EXCLUSIVE, 0, hnsRequestedDuration, 0, pwfx, NULL);
	EXIT_ON_ERROR(hr)

		return true;

Exit:
	CoTaskMemFree(pwfx);
	SAFE_RELEASE(pEnumerator)
		SAFE_RELEASE(pDevice)
		SAFE_RELEASE(pAudioClient)

		return hr == 0;
}

DWORD WINAPI StartPlayer(LPVOID lpParam)
{
	REFERENCE_TIME hnsActualDuration;
	UINT32 bufferFrameCount;
	UINT32 numFramesAvailable;
	UINT32 numFramesPadding;
	BYTE *pData;
	DWORD flags = 0;

	// Get the actual size of the allocated buffer.
	hr = pAudioClient->GetBufferSize(&bufferFrameCount);
	EXIT_ON_ERROR(hr)

		hr = pAudioClient->GetService(
		IID_IAudioRenderClient,
		(void**)&pRenderClient);
	EXIT_ON_ERROR(hr)

		// Grab the entire buffer for the initial fill operation.
		hr = pRenderClient->GetBuffer(bufferFrameCount, &pData);
	EXIT_ON_ERROR(hr)

		// Load the initial data into the shared buffer.
		hr = pMySource->LoadData(pMySource, bufferFrameCount, pData, &flags);
	EXIT_ON_ERROR(hr)

		hr = pRenderClient->ReleaseBuffer(bufferFrameCount, flags);
	EXIT_ON_ERROR(hr)

		// Calculate the actual duration of the allocated buffer.
		hnsActualDuration = (long long)REFTIMES_PER_SEC * bufferFrameCount / pMySource->wfx.nSamplesPerSec;

	hr = pAudioClient->Start();  // Start playing.
	EXIT_ON_ERROR(hr)

		// Each loop fills about half of the shared buffer.
		while (flags != AUDCLNT_BUFFERFLAGS_SILENT)
		{
			// Sleep for half the buffer duration.
			Sleep((DWORD)(hnsActualDuration / REFTIMES_PER_MILLISEC / 2));

			// See how much buffer space is available.
			hr = pAudioClient->GetCurrentPadding(&numFramesPadding);
			EXIT_ON_ERROR(hr)

				numFramesAvailable = bufferFrameCount - numFramesPadding;

			// Grab all the available space in the shared buffer.
			hr = pRenderClient->GetBuffer(numFramesAvailable, &pData);
			EXIT_ON_ERROR(hr)

				// Get next 1/2-second of data from the audio source.
				hr = pMySource->LoadData(pMySource, numFramesAvailable, pData, &flags);
			EXIT_ON_ERROR(hr)

				hr = pRenderClient->ReleaseBuffer(numFramesAvailable, flags);
			EXIT_ON_ERROR(hr)
		}

	// Wait for last data in buffer to play before stopping.
	Sleep((DWORD)(hnsActualDuration / REFTIMES_PER_MILLISEC / 2));

	hr = pAudioClient->Stop();  // Stop playing.
	EXIT_ON_ERROR(hr)

	Exit:
	CoTaskMemFree(pwfx);
	SAFE_RELEASE(pEnumerator)
		SAFE_RELEASE(pDevice)
		SAFE_RELEASE(pAudioClient)
		SAFE_RELEASE(pRenderClient)

		terminated = true;
	return hr;
}

DLLEXPORT bool DLLCALL Play(int nBuffer, byte* pBuffer)
{
	DWORD flags = 0;

	pMySource->AddData(pMySource, nBuffer, pBuffer, &flags);

	if (flags == 1)
	{
		if (!running)
		{
			running = true;
			CreateThread(NULL, 0, StartPlayer, NULL, 0, NULL);
		}

		do
		{
			Sleep(10);
			pMySource->AddData(pMySource, nBuffer, pBuffer, &flags);

		} while (flags == 1);
	}
	return true;

}

DLLEXPORT void DLLCALL StopPlayer()
{
	while (running && !terminated)
		Sleep(100);
	pMySource->Free(pMySource);
}
