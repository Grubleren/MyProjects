
#include "stdafx.h"
#include "mmdeviceapi.h"
#include "audioclient.h"
#include "RecorderWin32.h"

// REFERENCE_TIME time units per second and per millisecond
#define REFTIMES_PER_SEC  10000000
#define REFTIMES_PER_MILLISEC  10000

#define EXIT_ON_ERROR(hres)  \
              if (FAILED(hres)) { goto Exit; }
#define SAFE_RELEASE(punk)  \
              if ((punk) != NULL)  \
			  			                  { (punk)->Release(); (punk) = NULL; }

//static const CLSID CLSID_MMDeviceEnumerator = __uuidof(MMDeviceEnumerator);
//static const IID IID_IMMDeviceEnumerator = __uuidof(IMMDeviceEnumerator);
//static const IID IID_IAudioClient = __uuidof(IAudioClient);
static const IID IID_IAudioCaptureClient = __uuidof(IAudioCaptureClient);

static HRESULT hr;
static WAVEFORMATEX *pwfx = NULL;
static IMMDevice *pDevice = NULL;
static IAudioClient *pAudioClient = NULL;
static IMMDeviceEnumerator *pEnumerator = NULL;
static IAudioCaptureClient *pCaptureClient = NULL;

static bool running;
static bool terminated;
static MyAudioSink mySink;
static pMyAudioSink pMySink = &mySink;

DLLEXPORT bool DLLCALL InitRecorder(int nChannels, int fs, int internalBufLen, int externalBufLen)
{
	HRESULT hr;
	REFERENCE_TIME hnsRequestedDuration = (long long)REFTIMES_PER_SEC * internalBufLen / fs;

	WAVEFORMATEX wave;

	wave.wFormatTag = WAVE_FORMAT_PCM;
	wave.nSamplesPerSec = fs;
	wave.nChannels = nChannels;
	wave.nBlockAlign = 2 * wave.nChannels;
	wave.nAvgBytesPerSec = wave.nSamplesPerSec * wave.nBlockAlign;
	wave.wBitsPerSample = 8 * wave.nBlockAlign / wave.nChannels;
	wave.cbSize = 0;

	NewAudioSink(pMySink);

	pMySink->bufLen = externalBufLen * wave.nBlockAlign;
	pMySink->SetFormat(pMySink, wave);
	pMySink->Initialize(pMySink);

	hr = CoCreateInstance(
		CLSID_MMDeviceEnumerator, NULL,
		CLSCTX_ALL, IID_IMMDeviceEnumerator,
		(void**)&pEnumerator);
	EXIT_ON_ERROR(hr)

		hr = pEnumerator->GetDefaultAudioEndpoint(
		eCapture, eConsole, &pDevice);
	EXIT_ON_ERROR(hr)

		hr = pDevice->Activate(
		IID_IAudioClient, CLSCTX_ALL,
		NULL, (void**)&pAudioClient);
	EXIT_ON_ERROR(hr)

		hr = pAudioClient->GetMixFormat(&pwfx);
	EXIT_ON_ERROR(hr)

		pMySink->GetFormat(pMySink, pwfx);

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

DWORD WINAPI StartRecorder(LPVOID lpParam)
{
	REFERENCE_TIME hnsActualDuration;
	UINT32 numFramesAvailable;
	UINT32 bufferFrameCount;
	UINT32 packetLength = 0;
	BOOL bDone = FALSE;
	BYTE *pData;
	DWORD flags;
	IAudioCaptureClient *pCaptureClient = NULL;

		// Get the size of the allocated buffer.
		hr = pAudioClient->GetBufferSize(&bufferFrameCount);
	EXIT_ON_ERROR(hr)

		hr = pAudioClient->GetService(
		IID_IAudioCaptureClient,
		(void**)&pCaptureClient);
	EXIT_ON_ERROR(hr)
			
		// Calculate the actual duration of the allocated buffer.
		hnsActualDuration = (long long)REFTIMES_PER_SEC * bufferFrameCount / pwfx->nSamplesPerSec;

	hr = pAudioClient->Start();  // Start recording.
	EXIT_ON_ERROR(hr)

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
					hr = pMySink->CopyData(pMySink, numFramesAvailable, pData, &bDone);
					EXIT_ON_ERROR(hr)

						hr = pCaptureClient->ReleaseBuffer(numFramesAvailable);
					EXIT_ON_ERROR(hr)

						hr = pCaptureClient->GetNextPacketSize(&packetLength);
					EXIT_ON_ERROR(hr)
				}
		}

	hr = pAudioClient->Stop();  // Stop recording.
	EXIT_ON_ERROR(hr)

	Exit:
	CoTaskMemFree(pwfx);
	SAFE_RELEASE(pEnumerator)
		SAFE_RELEASE(pDevice)
		SAFE_RELEASE(pAudioClient)
		SAFE_RELEASE(pCaptureClient)

		return hr;
}

DLLEXPORT bool DLLCALL Record(int nBuffer, byte* pBuffer)
{
	DWORD flags = 0;

	pMySink->GetData(pMySink, nBuffer, pBuffer, &flags);

	if (flags == 1)
	{
		if (!running)
		{
			running = true;
			CreateThread(NULL, 0, StartRecorder, NULL, 0, NULL);
		}

		do
		{
			Sleep(10);
			pMySink->GetData(pMySink, nBuffer, pBuffer, &flags);

		} while (flags == 1);
	}
	return true;

}

DLLEXPORT void DLLCALL StopRecorder()
{
	while (running && !terminated)
		Sleep(100);
	pMySink->Free(pMySink);
}
