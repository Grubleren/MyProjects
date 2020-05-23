#ifndef _detectors
#define _detectors

#include <jni.h>
#include <dll_export.h>


#ifdef __cplusplus

extern "C" {
#endif

	DLLEXPORT void DLLCALL Square(jint noSquare, jint length, jint* input, jint* output);

	DLLEXPORT jint DLLCALL Peak(int length, jint* input, jint max);

	DLLEXPORT jint DLLCALL Leq(int length, jint* input);

	DLLEXPORT void DLLCALL Rms(jint noOutputs, jint length, jint* input, jint* rmsOutput, jint* state, int* output);

#ifdef __cplusplus
}
#endif
#endif
