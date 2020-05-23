#ifndef __WAVEWIN32__
#define __WAVEWIN32__

#include "stdafx.h"

// Class representing a clients access to either sound card input or sound card output.
// The code is thread safe.
class CWaveInOut
{
public:
	// The static Query methods can be used to ask if a certain wave format is supported.
	// (sampling frequency, number of channels and possibly a device ID). The default
	// device ID "WAVE_MAPPER" is used in the first method overload to get the best suiting
	// device (probably the only existing). If the returned value is zero, the format is supported.
	// while 32 means format not supported. Other return codes are error codes.
	static int Query(bool forOutput, long samplingFrequency, int channels, int bytesPerSample);
	static int Query(bool forOutput, long samplingFrequency, int channels, unsigned int deviceId, int bytesPerSample);

	// To create an access object to the sound card. The "asOutput" parameter specifies 
	// whether play mode (true) or record mode (false) is wanted by this instance
	CWaveInOut(bool asOutput);
	~CWaveInOut();

	// Must be called after construction to specify the wave format before using other methods. 
	// Same parameters as the static Query methods.
	int Initialize(long samplingFrequency, int channels, int bytesPerSample);
	int Initialize(long samplingFrequency, int channels, unsigned int deviceId, int bytesPerSample);

	// Delivers a new buffer from the client. In play mode it contains the samples to be played.
	// In record mode, it is an empty buffer to be filled by the sound input. "NewBuffer" is
	// a non-blocking call.
	// 
	// Thís class maintains a list of ready buffers. Therefore, the client can supply more 
	// buffers through a number of "NewBuffer" calls without waiting for old buffers to finish.
	// Playing/recording starts after the first call to "NewBuffer". It continues as long as
	// the clients supplies new buffers in time. Otherwise playing/recording will stop until
	// "NewBuffer" is called. Playing/recording will then resume after a gap.
	// 
	// The function returns a positive return code in case of an error. If negative or zero, 
	// the returned number is minus the number of samples currently owned by the sound card
	int NewBuffer(void* buffer, long samples);

	// The client can call "Released" the get the buffers back that were delivered through 
	// "NewBuffer" and have been processed.
	//
	// "Released" returns the buffer space (in number of samples) that has been used and can
	// be returned to the client. In case of recording, "receivedSamples" is the number of samples
	// filled in the recording process. This is usually the same as the buffer space returned.
	//
	// The "wait" parameter specifies whether the call should block until a buffer is released
	// if none is available immediately. If "wait" is false, zero will be returned in this case.
	//
	// "Released" must only be called once at a time. A second call will return zero immediately.
	// Also, if the destructor has been called and closing is in progress, a "Released" call might
	// return zero.
	long Released(bool wait, long& receivedSamples);

	// By calling "Stop", playing/recording will stop and the queued buffers that has not
	// been processed will be returned unused in a "Released call.
	//
	// The call is non-blocking
	int Stop();


	// For internal use by callback function
	void BufferFinished(WAVEHDR* pHdr);

private:
	int DeliverBuffer(WAVEHDR* pHdr);

	HWAVEOUT m_outHandle;
	HWAVEIN m_inHandle;
	HANDLE m_event;
	HANDLE m_canClose;
	CRITICAL_SECTION m_mutex;
	WAVEHDR* m_pFreeList;		// List of free wave headers
	WAVEHDR* m_pUsedList;		// List of unreleased processed wave headers
	int m_channels;
	int m_bytesPerSample;
	int m_samplesInUse;		// Number of samples currently owned by SoundCard
	int m_headersInUse;			// Statistics only
	bool m_closing;				// flag to indicate closing (caused by destructor)
	bool m_waiting;				// flag to indicate that a "Released" call is waiting
	bool m_isOutput;

};

#endif