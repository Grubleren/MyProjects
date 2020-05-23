#ifndef _upsampling
#define _upsampling

#include <jni.h>
#include "dll_export.h"

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT jint* DLLCALL Init(jint coefLength, jint downFactor, jint upFactor, jint* coefficients);

	DLLEXPORT void DLLCALL Resample(jint length, jint* input, jint* output, jint* state);

#ifdef __cplusplus
}
#endif
#endif
