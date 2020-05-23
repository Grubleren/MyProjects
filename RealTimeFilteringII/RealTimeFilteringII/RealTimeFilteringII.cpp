#include "stdafx.h"
#include "ippImport.h"

extern _ippsFFTFree_C_64fc fpippsFFTFree_C_64fc;
extern _ippsFFTInitAlloc_C_64fc fpippsFFTInitAlloc_C_64fc;
extern _ippsFFTFwd_CToC_64fc_I fpippsFFTFwd_CToC_64fc_I;
extern _ippsFFTInv_CToC_64fc_I fpippsFFTInv_CToC_64fc_I;

LPDIRECTSOUNDCAPTURE8 pDSC;
LPDIRECTSOUNDCAPTUREBUFFER  pDSCBuffer;
DSCBUFFERDESC DSCBufferDesc;
LPDIRECTSOUND8 pDS;
LPDIRECTSOUNDBUFFER  pDSBuffer;
DSBUFFERDESC DSBufferDesc;
WAVEFORMATEX waveIn;
WAVEFORMATEX waveOut;

HANDLE thread;
HRESULT result;
IppStatus status;
int M;
int N;
double* h;
int L = 1000;

IppsFFTSpec_C_64fc* fftSpec;

double* pBuffer;
double* input;
short* output;
short* inp;
double* hBuf;

int nBuffer = 10;
int bufferLength;
int gap;
DWORD i0;
DWORD i1;
DWORD i2;
DWORD i3;
BOOL running;
BOOL stopped = TRUE;
int count;
short inOvl;
short outOvl;
short inOvl_1;
short outOvl_1;

DLLEXPORT BOOL DLLCALL Init(int L0, int P, double* h, int fs)
{
	L = L0;
	M = (int)(log((double)(P + L - 1)) / log(2.0)) + 1;
	N = 1 << M;

	hBuf = (double*)malloc(2 * N * 8);
	inp = (short*)malloc(L * 2);
	input = (double*)malloc(N * 8);
	output = (short*)malloc(L * 2);
	pBuffer = (double*)malloc(2 * N * 8);

	for (int i = 0; i < N; i++)
	{
		input[i] = 0;
	}
	for (int i = 0; i < 2 * N; i++)
	{
		hBuf[i] = 0;
	}
	for (int i = 0; i < P; i++)
	{
		hBuf[2 * i] = h[i];
	}

	status  = fpippsFFTInitAlloc_C_64fc(&fftSpec, M, IPP_FFT_DIV_INV_BY_N, ippAlgHintNone);
	if (status != ippStsNoErr)
		return TRUE;

	status = fpippsFFTFwd_CToC_64fc_I((Ipp64fc*)hBuf, fftSpec, NULL);
	if (status != ippStsNoErr)
		return TRUE;

	waveIn.wFormatTag = WAVE_FORMAT_PCM;
	waveIn.nSamplesPerSec = fs;
	waveIn.nChannels = 1;
	waveIn.nBlockAlign = 2 * waveIn.nChannels;
	waveIn.nAvgBytesPerSec = fs * waveIn.nBlockAlign;
	waveIn.wBitsPerSample = 8 * waveIn.nBlockAlign / waveIn.nChannels;
	waveIn.cbSize = sizeof(WAVEFORMATEX);

	bufferLength = L * waveIn.nBlockAlign;

	DSCBufferDesc.dwBufferBytes = bufferLength * nBuffer;
	DSCBufferDesc.dwFlags = 0;
	DSCBufferDesc.dwFXCount = 0;
	DSCBufferDesc.dwReserved = 0;
	DSCBufferDesc.dwSize = sizeof(DSCBUFFERDESC);
	DSCBufferDesc.lpDSCFXDesc = NULL;
	DSCBufferDesc.lpwfxFormat = &waveIn;

	waveOut.wFormatTag = WAVE_FORMAT_PCM;
	waveOut.nSamplesPerSec = fs;
	waveOut.nChannels = 1;
	waveOut.nBlockAlign = 2 * waveIn.nChannels;
	waveOut.nAvgBytesPerSec = fs * waveOut.nBlockAlign;
	waveOut.wBitsPerSample = 8 * waveOut.nBlockAlign / waveOut.nChannels;
	waveOut.cbSize = sizeof(WAVEFORMATEX);

	memset(&DSBufferDesc, 0, sizeof(DSBUFFERDESC));
	DSBufferDesc.dwBufferBytes = bufferLength * nBuffer;
	DSBufferDesc.dwFlags = DSBCAPS_GLOBALFOCUS;
	DSBufferDesc.dwSize = sizeof(DSBUFFERDESC);
	DSBufferDesc.guid3DAlgorithm = GUID_NULL;
	DSBufferDesc.lpwfxFormat = &waveOut;

	result = DirectSoundCaptureCreate8(NULL, &pDSC, NULL);
	if (result != S_OK)
		return TRUE;

	result = DirectSoundCreate8(NULL, &pDS, NULL);
	if (result != S_OK)
		return TRUE;

	result = pDSC->CreateCaptureBuffer(&DSCBufferDesc, &pDSCBuffer, NULL);
	if (result != S_OK)
		return TRUE;

	pDS->SetCooperativeLevel(GetDesktopWindow(), DSSCL_PRIORITY);

	result = pDS->CreateSoundBuffer(&DSBufferDesc, &pDSBuffer, NULL);
	if (result != S_OK)
		return TRUE;

	return FALSE;
}

DLLEXPORT void DLLCALL Free()
{
	stopped = TRUE;
	Stop();

	if (hBuf != NULL)
		delete(hBuf);

	if (inp != NULL)
		delete(inp);

	if (input != NULL)
		delete(input);

	if (output != NULL)
		delete(output);

	if (pBuffer != NULL)
		delete(pBuffer);

	if (fftSpec != 0)
		assert(fpippsFFTFree_C_64fc(fftSpec) == ippStsNoErr);
}

DLLEXPORT void DLLCALL Start()
{
	if (running || !stopped)
		return;

	thread = CreateThread(NULL, 0, Go, NULL, 0, NULL);
	running = TRUE;
	stopped = FALSE;
}

DLLEXPORT void DLLCALL Stop()
{
	running = FALSE;

	while (!stopped)
	{
		Sleep(10);
	}

	if (pDSBuffer != NULL)
		assert(pDSBuffer->Stop() == S_OK);

	if (pDSCBuffer != NULL)
		assert(pDSCBuffer->Stop() == S_OK);
}

DWORD WINAPI Go(void* data) {

	count = 0;
	gap = 0;

	assert(pDSBuffer->Play(0, 0, DSBPLAY_LOOPING) == S_OK);
	assert(pDSCBuffer->Start(DSCBSTART_LOOPING) == S_OK);

	Sleep(1000);

	while (running)
		Wait();

	stopped = true;

	return 0;
}

int AdjustPos(int i)
{
	if (i < 0)
		i += bufferLength*nBuffer;
	else if (i >= bufferLength*nBuffer)
		i -= bufferLength*nBuffer;
	return i;
}

int Wait()
{

	LPVOID pAudioPtr1;
	DWORD audioBytes1;
	LPVOID pAudioPtr2;
	DWORD audioBytes2;

	DWORD readPos;
	DWORD capturePos;

	DWORD writePos;
	DWORD playPos;

	Sleep(1);

	assert(pDSCBuffer->GetCurrentPosition(&capturePos, &readPos) == S_OK);
	assert(pDSBuffer->GetCurrentPosition(&playPos, &writePos) == S_OK);

	if (count == 0)
	{
		i0 = AdjustPos(readPos - bufferLength);
		i1 = AdjustPos(i0 + bufferLength);
		i2 = AdjustPos(writePos+ bufferLength);
		i3 = AdjustPos(i2 + bufferLength);
	}

	int diff = readPos - i0;
	diff = diff >= 0 ? diff : diff + DSCBufferDesc.dwBufferBytes;
	if (diff > (nBuffer - 2) * bufferLength)
		gap++;

	if (readPos < capturePos && (i0 < i1 && i1 <= readPos || i0 > capturePos && i0 < i1 || i0 > capturePos && i1 <= readPos) || capturePos < readPos && (i0 < i1 && i0 > capturePos && i1 <= readPos))
	{
		assert(pDSCBuffer->Lock(i0, bufferLength, &pAudioPtr1, &audioBytes1, &pAudioPtr2, &audioBytes2, 0) == S_OK);
		memcpy(inp, pAudioPtr1, audioBytes1);
		memcpy(inp + audioBytes1/2, pAudioPtr2, audioBytes2);
		assert(pDSCBuffer->Unlock(pAudioPtr1, audioBytes1, pAudioPtr2, audioBytes2) == S_OK);

		inOvl = 0;
		for (int i = 0; i < L; i++)
		{
			short absV = abs(inp[i]);
			if (absV > inOvl)
				inOvl = absV;
		}

		Filter();

		outOvl = 0;
		for (int i = 0; i < L; i++)
		{
			short absV = abs(output[0]);
			if (absV > outOvl)
				outOvl = absV;
		}

		assert(pDSBuffer->Lock(i2, bufferLength, &pAudioPtr1, &audioBytes1, &pAudioPtr2, &audioBytes2, 0) == S_OK);

		memcpy(pAudioPtr1, output, audioBytes1);
		memcpy(pAudioPtr2, output + audioBytes1/2, audioBytes2);

		assert(pDSBuffer->Unlock(pAudioPtr1, audioBytes1, pAudioPtr2, audioBytes2) == S_OK);

		i0 = AdjustPos(i0 + bufferLength);
		i1 = AdjustPos(i1 + bufferLength);
		i2 = AdjustPos(i2 + bufferLength);
		i3 = AdjustPos(i3 + bufferLength);
	}

	count++;

	return gap;
}

DLLEXPORT void DLLCALL Status(int& gapResult, short& ovlIn, short& ovlOut)
{
	ovlIn = inOvl;
	ovlOut = outOvl;
	gapResult = gap;
}

void Filter()
{
	for (int i = 0; i < N - L; i++)
		input[i] = input[i + L];

	for (int i = N - L; i < N; i++)
		input[i] = inp[i - N + L];

	for (int i = 0; i < N; i++)
	{
		pBuffer[2 * i] = input[i];
		pBuffer[2 * i + 1] = 0;
	}

	assert(fpippsFFTFwd_CToC_64fc_I((Ipp64fc*)pBuffer, fftSpec, NULL) == ippStsNoErr);
	for (int i = 0; i < N; i++)
	{
		double temp = pBuffer[2 * i] * hBuf[2 * i] - pBuffer[2 * i + 1] * hBuf[2 * i + 1];
		pBuffer[2 * i + 1] = pBuffer[2 * i] * hBuf[2 * i + 1] + pBuffer[2 * i + 1] * hBuf[2 * i];
		pBuffer[2 * i] = temp;
	}

	assert(fpippsFFTInv_CToC_64fc_I((Ipp64fc*)pBuffer, fftSpec, NULL) == ippStsNoErr);

	for (int i = 0; i < L; i++)
	{
		double v = pBuffer[2 * (i + N - L)];
		if (v > 32767)
			v = 32767;
		if (v < -32768)
			v = -32768;
		output[i] = (short)v;
	}
}
