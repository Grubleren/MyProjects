#ifndef _allocator
#define _allocator

#include "jni.h"
#include "dll_export.h"

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT jint* DLLCALL Allocate(jint length);

	DLLEXPORT void DLLCALL Free(int size, jint* data);

	DLLEXPORT void DLLCALL DeRefInt(int length, jint* dataIn, jint* dataOut);

	DLLEXPORT void DLLCALL DeRefLong(int length, jlong* dataIn, jlong* dataOut);

	DLLEXPORT void DLLCALL Copy(int length, jint* dataIn, jint* dataOut);

	DLLEXPORT void DLLCALL CopyBytes(int length, jbyte* dataIn, jbyte* dataOut);

#ifdef __cplusplus
}
#endif
#endif
