#include "fft.h"
#include "fft-support.h"
#include "fftbfp.h"
#include "stdlib.h"
#include "string.h"
//#include "stdio.h"

DLLEXPORT int* DLLCALL InitFft(int M, int N, int* W, int* delayLine, int numberOfAverages, int count, int blockExponent, int length, int autoSpectrumLength)
{
	int* state = (int*)malloc(9 * 4);
	state[0] = M;
	state[1] = N;
	state[2] = (int)W;
	state[3] = (int)delayLine;
	state[4] = numberOfAverages;
	state[5] = count;
	state[6] = blockExponent;
	state[7] = length;
	state[8] = autoSpectrumLength;

	TwidleFactors(N, (Complex*)W);

	return state;
}

DLLEXPORT void DLLCALL AutoSpectrum(jint* input, jlong* autoSpectrum, jint* state)
{

	int M =	state[0];
	int N = state[1];
	int* W = (int*)state[2];
	int* delayLine = (int*)state[3];
	int numberOfAverages = state[5];
	int count = state[6];
	int length = state[7];
	int autoSpectrumLength = state[8];

	Complex* Y = (Complex*)malloc(2 * N * 4);
	jint blockExponent;

	if (count != 0)
	{
		memcpy(delayLine + N / 2, input, N / 2 * 4);
		Hanning(M, N, (jint*)delayLine, Y, (Complex*)W);
		FFT(M, Y, (Complex*)W, &blockExponent);
		Averaging(M, autoSpectrumLength, numberOfAverages, count, blockExponent, Y, autoSpectrum);
		count++;
	}
	memcpy(delayLine, input + length - N / 2, N / 2 * 4);

	jint P = 2 * length / N - 1;
	
	for (jint i = 0; i < P; i++)
	{
		Hanning(M, N, input + N / 2 * i, Y, (Complex*)W);
		FFT(M, Y, (Complex*)W, &blockExponent);
		Averaging(M, autoSpectrumLength, numberOfAverages, count, blockExponent, Y, autoSpectrum);
		count++;
	}

	free(Y);

	state[5] = count;
}


DLLEXPORT void DLLCALL ResetFft(jlong* autoSpectrum, jint* state)
{
	int autoSpectrumLength = state[8];

	Reset(autoSpectrumLength, autoSpectrum);

	state[5] = 0;
}

