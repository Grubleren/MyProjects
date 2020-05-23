#include "stdafx.h"
#include "WaveInOut.h"
#include "mmreg.h"


// Callback function from output. Is called when an output buffer has been processed.
// "dwInstance" contains a pointer to the "CWaveOut" instance that delivered the buffer
// while "dwParam1" is the wave header pointer
static void CALLBACK waveOutProc(HWAVEOUT hwo, UINT uMsg, DWORD dwInstance, DWORD dwParam1, DWORD dwParam2)
{
	if (uMsg == WOM_DONE)
	{
		((CWaveInOut*)dwInstance)->BufferFinished((WAVEHDR*)dwParam1);
	}
}

// Callback function from input. Is called when an input buffer has been processed.
// "dwInstance" contains a pointer to the "CWaveOut" instance that delivered the buffer
// while "dwParam1" is the wave header pointer
static void CALLBACK waveInProc(HWAVEIN hwi, UINT uMsg, DWORD dwInstance, DWORD dwParam1, DWORD dwParam2)
{
	if (uMsg == WIM_DATA)
	{
		((CWaveInOut*)dwInstance)->BufferFinished((WAVEHDR*)dwParam1);
	}
}

// ----------------------------------------------------------------------------------
// Query functions. 
int CWaveInOut::Query(bool output, long samplingFrequency, int channels, int bytesPerSample)
{
	return Query(output, samplingFrequency, channels, WAVE_MAPPER, bytesPerSample);
}

 int CWaveInOut::Query(bool output, long fs, int channels, unsigned int deviceId, int bytesPerSample)
{
	WAVEFORMATEX waveFormat;

	waveFormat.wFormatTag		= WAVE_FORMAT_EXTENSIBLE;
	waveFormat.nChannels		= channels;	
	waveFormat.nSamplesPerSec	= fs;
	waveFormat.nAvgBytesPerSec	= fs*bytesPerSample*channels; 
	waveFormat.nBlockAlign		= bytesPerSample*channels;
	waveFormat.wBitsPerSample	= bytesPerSample*8;
	waveFormat.cbSize = sizeof(WAVEFORMATEXTENSIBLE)-sizeof(WAVEFORMATEX);

	WAVEFORMATPCMEX waveformEx;
	waveformEx.Format = waveFormat;
	waveformEx.Samples.wValidBitsPerSample = bytesPerSample * 8;
	if (channels == 1)
		waveformEx.dwChannelMask = 4;
	else
		waveformEx.dwChannelMask = 3;

	waveformEx.SubFormat = KSDATAFORMAT_SUBTYPE_PCM;

	// Query 
	if (output)
		return waveOutOpen(	NULL, deviceId, &waveformEx.Format, 0, 0, WAVE_FORMAT_QUERY);
	else
		return waveInOpen(	NULL, deviceId, &waveformEx.Format, 0, 0, WAVE_FORMAT_QUERY);
}

// -----------------------------------------------------------------------------------------

CWaveInOut::CWaveInOut(bool isOutput)
{
	m_isOutput = isOutput;
	m_outHandle = NULL;
	m_inHandle = NULL;
	m_channels = 0;
	m_bytesPerSample = 0;
	m_pFreeList = NULL;
	m_pUsedList = NULL;
	m_samplesInUse = 0;
	m_headersInUse = 0;
	m_closing = false;
	m_waiting = false;
	InitializeCriticalSection(&m_mutex);
	m_event = CreateEvent(NULL, TRUE, FALSE, NULL);
	m_canClose = CreateEvent(NULL, TRUE, FALSE, NULL);
}

CWaveInOut::~CWaveInOut()
{
	// Stop playing/recording outside critical section to allow
	// the callback function to deliver unprocessed buffers through "BufferFinished()"
	Stop();

	EnterCriticalSection(&m_mutex);

	// set closing flag
	m_closing = true;

	// Close device handle
	if (m_isOutput)
		waveOutClose(m_outHandle);
	else
		waveInClose(m_inHandle);


	// If a thread is waiting in "Released()", we must wake it up and wait for it to
	// finish (wait outside critical section).
	if (m_waiting)
	{
		SetEvent(m_event);
		ResetEvent(m_canClose);
		LeaveCriticalSection(&m_mutex);

		WaitForSingleObject(m_canClose, 1000); // Only give thread 1000 ms to finish
		EnterCriticalSection(&m_mutex);
	}

	// release wave headers
	WAVEHDR* pTemp;

	while (m_pFreeList != NULL)
	{
		pTemp = m_pFreeList;
		m_pFreeList = (WAVEHDR*)(m_pFreeList->dwUser);
		delete pTemp;
	}

	while (m_pUsedList != NULL)
	{
		pTemp = m_pUsedList;
		m_pUsedList = (WAVEHDR*)(m_pUsedList->dwUser);
		delete pTemp;
	}

	LeaveCriticalSection(&m_mutex);

	CloseHandle(m_event);
	CloseHandle(m_canClose);
	DeleteCriticalSection(&m_mutex);
}

int CWaveInOut::Initialize(long samplingFrequency, int channels, int bytesPerSample)
{
	return Initialize(samplingFrequency, channels, WAVE_MAPPER, bytesPerSample);	
}

int CWaveInOut::Initialize(long fs, int channels, unsigned int deviceId, int bytesPerSample)
{
	m_channels = channels;
	m_bytesPerSample = bytesPerSample;

		// Set wave format structure
	WAVEFORMATEX waveFormat;

	waveFormat.wFormatTag		= WAVE_FORMAT_PCM;
	waveFormat.nChannels		= channels;	
	waveFormat.nSamplesPerSec	= fs;
	waveFormat.nAvgBytesPerSec	= fs*bytesPerSample*channels; 
	waveFormat.nBlockAlign		= bytesPerSample*channels;
	waveFormat.wBitsPerSample	= bytesPerSample*8;
	waveFormat.cbSize			= 0;

	// Open 
	if (m_isOutput)
		return waveOutOpen(	&m_outHandle,
	 						deviceId,
							&waveFormat,
							(DWORD_PTR)waveOutProc,
							(DWORD_PTR)this,		
							CALLBACK_FUNCTION);
	else
		return waveInOpen(	&m_inHandle,
	 						deviceId,
							&waveFormat,
							(DWORD_PTR)waveInProc,
							(DWORD_PTR)this,		
							CALLBACK_FUNCTION);

}

// -------------------------------------------------------------------------------------

int CWaveInOut::NewBuffer(void* buffer, long samples)
{
	WAVEHDR* pHdr = NULL;

	EnterCriticalSection(&m_mutex);

	// Get header from Free list if possible
	if (m_pFreeList != NULL)
	{
		pHdr = m_pFreeList;
		m_pFreeList = (WAVEHDR*)(m_pFreeList->dwUser);
	}

	m_samplesInUse += samples;
	int returnCode = -m_samplesInUse;

	LeaveCriticalSection(&m_mutex);

	// Otherwise create a new header
	if (pHdr == NULL)
	{
		pHdr = new WAVEHDR;
		memset(pHdr, 0, sizeof(WAVEHDR));
		m_headersInUse++;
	}
	else
	{
		// Unprepare old buffer
		if (m_isOutput)
			waveOutUnprepareHeader(m_outHandle, pHdr, sizeof(WAVEHDR));
		else
			waveInUnprepareHeader(m_inHandle, pHdr, sizeof(WAVEHDR));
	}

	// Prepare header for new buffer
	pHdr->lpData = (LPSTR)buffer;
	pHdr->dwBufferLength = samples*m_channels*m_bytesPerSample;
	pHdr->dwFlags = 0;

	if (m_isOutput)
	{
		waveOutPrepareHeader(m_outHandle, pHdr, sizeof(WAVEHDR));

		// Send data to device
		int result = waveOutWrite(m_outHandle, pHdr, sizeof(WAVEHDR));
		if (result > 0)
			returnCode = result;
	}
	else
	{
		waveInPrepareHeader(m_inHandle, pHdr, sizeof(WAVEHDR));

		// Deliver buffer to device
		int result = waveInAddBuffer(m_inHandle, pHdr, sizeof(WAVEHDR));
		waveInStart(m_inHandle);
		if (result > 0)
			returnCode = result;
	}

	return returnCode;
}

// ------------------------------------------------------------------------------

int CWaveInOut::Stop()
{
	if (m_isOutput)
		return waveOutReset(m_outHandle);
	else
		return waveInReset(m_inHandle);
}

// ------------------------------------------------------------------------------

long CWaveInOut::Released(bool wait, long& received)
{
	WAVEHDR* pHdr;
	long free = 0;
	received = 0;

	// if closing, don't enter critical section
	if (m_closing)
	{
		return 0;
	}

	EnterCriticalSection(&m_mutex);

	// Prevent a second thread from entering
	if (m_closing || m_waiting)
	{
		LeaveCriticalSection(&m_mutex);

		return 0;
	}
	
	m_waiting = true;

	if (m_pUsedList == NULL && wait)
	{
		// if wait: leave critical section and wait for next used buffer
		ResetEvent(m_event);
		LeaveCriticalSection(&m_mutex);

		WaitForSingleObject(m_event, INFINITE);
		EnterCriticalSection(&m_mutex);
	}

	// Walk through list of used but not yet released buffers
	while (m_pUsedList != NULL)
	{
		// Remove from Used list
		pHdr = m_pUsedList;
		m_pUsedList = (WAVEHDR*)pHdr->dwUser;

		// Derive received and released number of samples
		if (!m_isOutput)
			received += pHdr->dwBytesRecorded/m_channels/m_bytesPerSample;

		free += pHdr->dwBufferLength/m_channels/m_bytesPerSample;

		// Insert in Free list
		pHdr->dwUser = (DWORD_PTR)m_pFreeList;
		m_pFreeList = pHdr;
	}

	// Notify desctructor thread if we are closing
	if (m_closing)
		SetEvent(m_canClose);

	m_waiting = false;

	LeaveCriticalSection(&m_mutex);

	return free;
}

void CWaveInOut::BufferFinished(WAVEHDR* pHdr)
{
	EnterCriticalSection(&m_mutex);

	// Insert buffer in Used list
	pHdr->dwUser = (DWORD_PTR)m_pUsedList;
	m_pUsedList = pHdr;

	m_samplesInUse -= pHdr->dwBufferLength/m_channels/m_bytesPerSample;

	// Notify possibly waiting thread
	if (m_waiting)
		SetEvent(m_event);

	LeaveCriticalSection(&m_mutex);
}
