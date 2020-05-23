#ifndef _Fft
#define _Fft

#include <jni.h>
#include "dll_export.h"

#ifdef __cplusplus
extern "C" {
#endif

#include "fft.h"
#include "fft-support.h"
#include "fftbfp.h"
#include "stdlib.h"
#include "string.h"
//#include "stdio.h"

DLLEXPORT int* DLLCALL InitFft(int M, int N, int* W, int* delayLine, int numberOfAverages, int count, int blockExponent, int length, int autoSpectrumLength);

DLLEXPORT void DLLCALL AutoSpectrum(jint* input, jlong* autoSpectrum, jint* state);

DLLEXPORT void DLLCALL ResetFft(jlong* autoSpectrum, jint* state);


#ifdef __cplusplus
}
#endif
#endif
