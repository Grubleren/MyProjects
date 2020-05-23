#ifndef _AUDREC_
#define _AUDREC_

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL _cdecl

#ifdef __cplusplus
extern "C" {
#endif

	HRESULT Initialize();
	HRESULT StartRecording();
	HRESULT StopRecording();
	DWORD WINAPI Record(LPVOID lpParam);
	void Exit();
	HRESULT SetFormat(WAVEFORMATEX *pwfx);
	HRESULT CopyData(BYTE*	pData, UINT32 numFramesAvailable, BOOL *bDone);


	DLLEXPORT void DLLCALL Init(char* filename);
	DLLEXPORT int DLLCALL Start();
	DLLEXPORT int DLLCALL Stop();
	DLLEXPORT void DLLCALL Status(int* elapsed, int* max);


#ifdef __cplusplus
}
#endif

#endif