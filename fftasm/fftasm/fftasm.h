
#ifndef FFTASM_H
#define FFTASM_H

#define jint int
#define fp double


typedef struct Complex
{
	fp re;
	fp im;
} Complex;


#ifdef __cplusplus
extern "C" {
#endif

	__declspec(dllexport) void FFTASM(int M, Complex* Y, Complex* W);

#ifdef __cplusplus
}
#endif
#endif
