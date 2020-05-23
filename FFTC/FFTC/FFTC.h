// FFTC.cpp : Defines the exported functions for the DLL application.
//


#ifndef _dll_export
#define _dll_export

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl

struct Complex
{
	double re;
	double im;
};

extern "C"
{
	DLLEXPORT Complex* DLLCALL Init_Fft_JH(int M);

	DLLEXPORT void DLLCALL Free_Fft_JH(Complex* W);

	DLLEXPORT void DLLCALL FftFwd_JH(int M, Complex* X, Complex* W);

	DLLEXPORT void DLLCALL FftInv_JH(int M, Complex* X, Complex* W);

}

#endif