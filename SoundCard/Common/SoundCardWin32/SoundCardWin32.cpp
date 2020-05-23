// SoundCardWin32.cpp : Defines the entry point for the DLL application.
//

#include "stdafx.h"
#include "WaveInOut.h"
#include "SoundCardWin32.h"

// Standard dll stuff
BOOL APIENTRY DllMain( HANDLE hModule, 
                       DWORD  ul_reason_for_call, 
                       LPVOID lpReserved
					 )
{
	switch (ul_reason_for_call)
	{
	case DLL_PROCESS_ATTACH:
	case DLL_THREAD_ATTACH:
	case DLL_THREAD_DETACH:
	case DLL_PROCESS_DETACH:
		break;
	}
    return TRUE;
}

SOUNDCARDWIN32_API int Query (bool forOutput, long samplingFrequency, int channels, int bytesPerSample)
{
	return CWaveInOut::Query(forOutput, samplingFrequency, channels, bytesPerSample);
}

SOUNDCARDWIN32_API int QueryDevice (bool forOutput, long samplingFrequency, int channels, int deviceId, int bytesPerSample)
{
	return CWaveInOut::Query(forOutput, samplingFrequency, channels, deviceId, bytesPerSample);
}

// Create and initialize in the same call. Only return valid handle if succeeded
SOUNDCARDWIN32_API void* Open (bool asOutput, long samplingFrequency, int channels, int bytesPerSample)
{
	CWaveInOut* pReturn = new CWaveInOut(asOutput);

	if (pReturn->Initialize(samplingFrequency, channels, bytesPerSample) !=0)
	{
		delete pReturn;
		pReturn = NULL;
	}
	return (void*)pReturn;
}

SOUNDCARDWIN32_API void* OpenDevice (bool asOutput, long samplingFrequency, int channels, int deviceId)
{
	CWaveInOut* pReturn = new CWaveInOut(asOutput);

	if (pReturn->Initialize(samplingFrequency, channels, deviceId) !=0)
	{
		delete pReturn;
		pReturn = NULL;
	}
	return (void*)pReturn;
}

SOUNDCARDWIN32_API int NewBuffer (void* handle, short* buffer, long samples)
{
	return ((CWaveInOut*)handle)->NewBuffer(buffer, samples);
}

SOUNDCARDWIN32_API int Stop (void* handle)
{
	return ((CWaveInOut*)handle)->Stop();
}

SOUNDCARDWIN32_API long Released (void* handle, bool wait, long& received)
{
	if ( handle == NULL )
		return 0;
	return ((CWaveInOut*)handle)->Released(wait, received);
}

SOUNDCARDWIN32_API void Close(void* handle)
{
	delete (CWaveInOut*)handle;
}
