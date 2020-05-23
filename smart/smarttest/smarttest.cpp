// smarttest.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"


#ifdef __cplusplus
extern "C" {
#endif

__declspec(dllimport) void FFT(int M, int* Y, int* W);

#ifdef __cplusplus
}
#endif


int _tmain(int argc, _TCHAR* argv[])
{
	int M = 10;
	int* Y = (int*)malloc(4000);
	int* W = (int*)malloc(4000);

	printf ("%d\n", M);

	FFT(M, Y, W);


	return 0;
}

