
#ifndef _iirfilter
#define _iirfilter

#include "jni.h"
#include "dll_export.h"

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT jint* DLLCALL BiQuads(jint length, jint* biQuads);

	DLLEXPORT void DLLCALL Filter(jint length, jint* input, jint* output, jint* state);

#ifdef __cplusplus
}
#endif
#endif
