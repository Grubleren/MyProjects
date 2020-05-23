
#ifndef _dll_export
#define _dll_export

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL _cdecl

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT int DLLCALL RemezMain(double hz, int nfilt, int jtype, int nbands, int lgrid, double* edge, double* fx, double* wtx, LPSTR file_coef, LPSTR file_fft, LPSTR file_output, double** deviat);


#ifdef __cplusplus
}
#endif
#endif
