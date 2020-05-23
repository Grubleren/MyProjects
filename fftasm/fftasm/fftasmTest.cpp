
#include "stdafx.h"
#include "math.h"
#include "stdlib.h"
#include "stdio.h"
#include "..\..\Header files\ipps.h"
#include "..\..\Header files\ipp.h"
#include "fftasm.h"
#include "fftasm8.h"

void TwidleFactors(jint N, Complex* W)
{
	const double pi = 4.0 * atan(1.0);
printf("%d\n", N);
	for (jint i = 0; i < N / 2; i++)
	{
		W[i].re =  cos(2 * pi / N * i);
		W[i].im = -sin(2 * pi / N * i);
	}
}

inline unsigned int BitReverse (jint M, unsigned int num)
{
	unsigned int result = 0;

	for (jint i = 0; i < M; i++) 
	{
		result = (result << 1) + (num & 1);
		num = num >> 1;
	}
	return result;
}

	__declspec(dllexport) void FFT(jint M, Complex* Y, Complex* W)
{
	jint N = 1 << M;
	jint N8 = N * 16 + (int)Y;
	Complex T;
	Complex w;
	jint l1;
	jint l2 = 16;

	jint phi = 0;
	jint dphi =  (N >> 1) * 16;

	for (jint l = 0; l < M; l++)
	{
		l1 = l2;
		l2 <<= 1;
		phi = 0;
		for (jint j = 0; j < l1; j += 16)
		{
			w.re = *(double*)((char*)W + phi);
			w.im = *(double*)((char*)W + phi + 8);
			int k = j + (int)Y;
			for (jint i = k; i < N8; i += l2)
			{
				jint i1 = i + l1;

				T.re = (*(double*)i1) * w.re - (*(double*)(i1 + 8)) * w.im;
				T.im = (*(double*)i1) * w.im + (*(double*)(i1 + 8)) * w.re;

				*(double*)i1 = *(double*)i - T.re;
				*(double*)(i1 + 8) = *(double*)(i + 8) - T.im;
				*(double*)i += T.re;
				*(double*)(i+8) += T.im;

			}
			phi += dphi;
		}
		dphi >>= 1;
	}
}

int _tmain(int argc, _TCHAR* argv[])
{
	int M = 3; 
	int N = (int)pow(2.0, M);

	Complex* X = (Complex*)_aligned_malloc(2 * N * 8, 16);
	Complex* Y = (Complex*)_aligned_malloc(2 * N * 8, 16);
	Complex* W = (Complex*)_aligned_malloc(2 * N * 8, 16);
	Complex* W8 = (Complex*)_aligned_malloc(2 * N * 8, 16);
	Complex* Z = (Complex*)_aligned_malloc(2 * N * 8, 16);

	TwidleFactors(N, W);

	printf("%d\n", M);

	for (int i = 0; i < N; i++)
	{
		X[i].re = cos(2*3.1415926536/N*(double)i*0);
		X[i].im = sin(2*3.1415926536/N*(double)i*0);
	}

	printf("Start\n");

	for (int i= 0; i< 100000; i++)
	{
		for(int j = 0; j < N; j++)
			Y[BitReverse(M, j)] = X[j];
	FFTASM(M, Y, W);
	}

	printf("End\n");

	IppsFFTSpec_C_64fc* ppFFTSpec;
	ippsFFTInitAlloc_C_64fc(&ppFFTSpec, M, IPP_FFT_DIV_INV_BY_N, ippAlgHintNone);

	printf("Start\n");

	for (int i= 0; i< 100000; i++){
		memcpy(Y, X, 2 * N * 8);
		ippsFFTFwd_CToC_64fc_I((Ipp64fc*)Y, ppFFTSpec, NULL);
	}

	printf("End\n");

	for(int j = 0; j < N; j++)
		Y[BitReverse(M, j)] = X[j];
	FFT(M, Y, W);

	//W8[0].re = W[1].re;
	//W8[0].im = -W[1].im;

	//memcpy(Y, X, 2 * N * 8);
	//FFTASM8(Y, W8);
	//for (int i = 1; i < N / 2; i++)
	//{
	//	double temp = Y[i].im;
	//	Y[i].im = Y[N-i].im;
	//	Y[N-i].im = temp;
	//}

	memcpy(Z, X, 2 * N * 8);
	ippsFFTFwd_CToC_64fc_I((Ipp64fc*)Z, ppFFTSpec, NULL);

	for (int k = 0; k < N;k++)
	{
		fp dre = abs(Y[k].re - Z[k].re);
		fp dim = abs(Y[k].im - Z[k].im);
		
		//if (dre > 1e-12 || dim > 1e-12)
		//	printf("%g          %g\n", dre, dim);

		printf("%g          %g          %g          %g\n", Y[k].re, Y[k].im,Z[k].re, Z[k].im);
	}

	ippsFFTFree_C_64fc(ppFFTSpec);

	_aligned_free(X);
	_aligned_free(Y);
	_aligned_free(Z);
	_aligned_free(W);

	return 0;
}

