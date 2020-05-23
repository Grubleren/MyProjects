#ifndef _fftbfpsupport
#define _fftbfpsupport

#include "jni.h"
#include "dll_export.h"

typedef struct Complex
{
	jint re;
	jint im;
} Complex;

typedef struct ComplexLong
{
	jlong re;
	jlong im;
} ComplexLong;

typedef struct Complexd
{
	jdouble re;
	jdouble im;
} Complexd;

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT void TwidleFactors(jint, Complex*);
	DLLEXPORT void Hanning(jint, jint, jint*, Complex*, Complex*);
	DLLEXPORT void Averaging(jint, jint, jint, jint, jint, Complex*, jlong*);
	DLLEXPORT void Reset(jint, jlong*);

#ifdef __cplusplus
}
#endif
#endif