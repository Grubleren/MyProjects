#include "fft-support.h"
#include "math.h"

DLLEXPORT void TwidleFactors(jint N, Complex* W)
{
	const double pi = 4.0 * atan(1.0);

	for (jint i = 0; i < N / 2; i++)
	{
		W[i].re =  (jint)floor(0x7fffffff * cos(2 * pi / N * i) + 0.5);
		W[i].im = -(jint)floor(0x7fffffff * sin(2 * pi / N * i) + 0.5);
	}
} // TwidleFactors

inline unsigned int BitReverse(jint M, unsigned int num)
{
	unsigned int result = 0;

	for (jint i = 0; i < M; i++) 
	{
		result = (result << 1) + (num & 1);
		num = num >> 1;
	}
	return result;
} // BitReverse

DLLEXPORT void Hanning(jint M, jint N, jint* X, Complex* Y, Complex* W)
{
	for (jint i = 0; i < N / 2; i++)
	{
		Y[BitReverse(M, i)].re = ((jlong)X[i] *(0x40000000 - (W[i].re >> 1))) >> 31;
		Y[i].im = 0;
		Y[N - 1 - i].im = 0;
	}

	for (jint i = 0; i < N / 2 - 1; i++)
	{
		Y[BitReverse(M, N - 1 - i)].re = ((jlong)X[N - 1 - i] * (0x40000000 - (W[i].re >> 1))) >> 31;
	} 

	Y[BitReverse(M, N / 2)].re = X[N / 2];
} // Hanning

DLLEXPORT void Averaging(jint M, jint span, jint numberOfAverages, jint averagingCount, jint blockExponent, Complex* instSpectrum, jlong* average)
{
	if (numberOfAverages < 1)
		numberOfAverages = 1;
	float beta;
	if (averagingCount < numberOfAverages)
		beta = (float)(1.0 / (averagingCount + 1));
	else
		beta = (float)(2.0 / (numberOfAverages + 1));
	jint b = (jint)floor(0x40000 * beta + 0.5);
	jint a = 0x40000 - b;

//	printf("Single %d      %d     %d\n", blockExponent, instSpectrum[10].re, instSpectrum[10].im);

	for (jint i = 0; i < span; i++)
	{
		jlong power = ((jlong)instSpectrum[i].re * instSpectrum[i].re + (jlong)instSpectrum[i].im * instSpectrum[i].im);
		if (i == 0)
			power >>= 3 + M - blockExponent * 2 - 16;
		else
			power >>= 2 + M - blockExponent * 2 - 16;

		average[i] =  (a * average[i] + b * power) >> 18;
	}
} //Averaging

DLLEXPORT void Reset(jint span, jlong* average)
{
	for (jint i = 0; i < span; i++)
		average[i] = 0;

} //Reset
