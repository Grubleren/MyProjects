// The following ifdef block is the standard way of creating macros which make exporting 
// from a DLL simpler. All files within this DLL are compiled with the SOUNDCARDWIN32_EXPORTS
// symbol defined on the command line. this symbol should not be defined on any project
// that uses this DLL. This way any other project whose source files include this file see 
// SOUNDCARDWIN32_API functions as being imported from a DLL, whereas this DLL sees symbols
// defined with this macro as being exported.
#ifdef SOUNDCARDWIN32_EXPORTS
#define SOUNDCARDWIN32_API __declspec(dllexport)
#else
#define SOUNDCARDWIN32_API __declspec(dllimport)
#endif

#ifdef __cplusplus
extern "C" {
#endif

// Non object oriented API to "CWaveInOut" class. Intended to be used by P/Invoke from .NET

// Query for support of sampling rate, number of channels and deviceID
SOUNDCARDWIN32_API int Query (bool forOutput, long samplingFrequency, int channels, int bytesPerSample);
SOUNDCARDWIN32_API int QueryDevice (bool forOuput, long samplingFrequency, int channels, int deviceId, int bytesPerSample);

// Create an instance of "CWaveInOut" and return a handle
SOUNDCARDWIN32_API void* Open (bool asOutput, long samplingFrequency, int channels, int bytesPerSample);
SOUNDCARDWIN32_API void* OpenDevice (bool asOutput, long samplingFrequency, int channels, int deviceId, int bytesPerSample);

// Call methods in CWaveInOut using handle
SOUNDCARDWIN32_API int NewBuffer (void* handle, short* buffer, long samples);
SOUNDCARDWIN32_API int Stop (void* handle);
SOUNDCARDWIN32_API long Released (void* handle, bool wait, long& receivedSamples);

// Destroy object identified by handle
SOUNDCARDWIN32_API void Close(void* handle);

#ifdef __cplusplus
}
#endif
