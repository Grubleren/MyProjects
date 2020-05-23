// FFTC.cpp : Defines the exported functions for the DLL application.
//

#include "stdafx.h"
#include "math.h"
#include "FFTC.h"
#include "stdlib.h"
#include "stdio.h"

int BitReverse(int M, int num)
{
	int result = 0;

	for (int i = 0; i < M; i++)
	{
		result = (result << 1) + (num & 1);
		num = num >> 1;
	}
	return result;
} // BitReverse

DLLEXPORT Complex* DLLCALL Init_Fft_JH(int M)
{
	double PI = 4 * atan(1.0);
	int N = 1 << M;
	Complex* W = (Complex*)malloc(N / 2 * 8 * 2);

	for (int i = 0; i < N / 2; i++)
	{
		W[i].re = cos(2 * PI / N * i);
		W[i].im = -sin(2 * PI / N * i);
	}

	return W;

} // Init


DLLEXPORT void DLLCALL Free_Fft_JH(Complex* W)
{
	free(W);
} // Init

DLLEXPORT void DLLCALL FftFwd_JH(int M, Complex* X, Complex* W)
{
	int N = 1 << M;
	Complex T;

	for (int i = 0; i < N; i++)
	{
		int j = BitReverse(M, i);
		if (i < j)
		{
			T = X[i];
			X[i] = X[j];
			X[j] = T;
		}
	}

	int l1;
	int l2 = 1;

	Complex w;

	int phi = 0;
	int dphi = N >> 1;

	for (int l = 0; l < M; l++)
	{
		l1 = l2;
		l2 <<= 1;
		phi = 0;
		for (int j = 0; j < l1; j++)
		{
			w = W[phi];
			for (int i = j; i < N; i += l2)
			{
				int i1 = i + l1;

				T.re = X[i1].re * w.re - X[i1].im * w.im;
				T.im = X[i1].re * w.im + X[i1].im * w.re;

				X[i1].re = X[i].re - T.re;
				X[i1].im = X[i].im - T.im;
				X[i].re += T.re;
				X[i].im += T.im;
			}
			phi += dphi;
		}
		dphi >>= 1;
	}
} // Fft

DLLEXPORT void DLLCALL FftInv_JH(int M, Complex* X, Complex* W)
{
	int N = 1 << M;
	Complex T;

	for (int i = 0; i < N; i++)
	{
		int j = BitReverse(M, i);
		if (i <= j)
		{
			T = X[i];
			X[i].re = X[j].re / N;
			X[i].im = X[j].im / N;
			X[j].re = T.re / N;
			X[j].im = T.im / N;
		}
	}

	int l1;
	int l2 = 1;

	Complex w;

	int phi = 0;
	int dphi = N >> 1;

	for (int l = 0; l < M; l++)
	{
		l1 = l2;
		l2 <<= 1;
		phi = 0;
		for (int j = 0; j < l1; j++)
		{
			w = W[phi];
			for (int i = j; i < N; i += l2)
			{
				int i1 = i + l1;

				T.re = X[i1].re * w.re + X[i1].im * w.im;
				T.im = -X[i1].re * w.im + X[i1].im * w.re;

				X[i1].re = X[i].re - T.re;
				X[i1].im = X[i].im - T.im;
				X[i].re += T.re;
				X[i].im += T.im;
			}
			phi += dphi;
		}
		dphi >>= 1;
	}
}