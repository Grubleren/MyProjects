// FFTC-Test.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "FFTC.h"
#include "math.h"


int _tmain(int argc, _TCHAR* argv[])
{
	double PI = 4 * atan(1.0);
	int M = 2;
	int N = 1 << M;
	Complex data[1024];
	int F = 1;
	for (int i = 0; i < N; i++)
	{
		data[i].re = sin(F * 2 * PI / N * i);
		data[i].im = 0;
	}
	data[0].im = 0.0;
	data[0].re = 0.21238183781990402;
	data[1].im = -0.0047158740910080007;
	data[1].re = 0.0032598801776640004;
	data[2].im = 0.0;
	data[2].re = 0.004522600562688;
	data[3].im = 0.0047158740910080007;
	data[3].re = 0.0032598801776640004;
	

	Complex* state = Init_Fft_JH(M);
	FftInv_JH(M, data, state);

	for (int i = 0; i < N; i++)
		printf("%f    %f\n", data[i].re, data[i].im);

	return 0;
}

