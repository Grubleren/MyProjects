#include <math.h>
#include "ipps.h"
#include "ippImport.h"
#include "filtering.h"

// Overlap-Add FFT FIR filtering
void Filtering(double filterSum, complex* filterSpectrum, short* inputBuffer, short* outputBuffer, int bufferLength, double* addBuffer, int addBufferLength, complex* signalSpectrum, int N, IppsFFTSpec_C_64fc* fftSpec)
{
	int i;
	int M = (int)floor(log(N)/log(2) + 0.5);
	double scale = 1 / filterSum/3;

	for (i = 0; i < N; i++)
	{
		signalSpectrum[i].re = 0;
		signalSpectrum[i].im = 0;
	}

	for (i = 0; i < bufferLength; i++)
	{
		signalSpectrum[i].re = inputBuffer[i];
	}

	fpippsFFTFwd_CToC_64fc_I((Ipp64fc*)signalSpectrum, fftSpec, NULL);


	for (i = 0; i < N; i++)
	{
		double temp = scale * (signalSpectrum[i].re * filterSpectrum[i].re - signalSpectrum[i].im * filterSpectrum[i].im);  
		signalSpectrum[i].im = scale * (signalSpectrum[i].re * filterSpectrum[i].im + signalSpectrum[i].im * filterSpectrum[i].re);  
		signalSpectrum[i].re = temp;
	}

	fpippsFFTInv_CToC_64fc_I((Ipp64fc*)signalSpectrum, fftSpec, NULL);

	for (i = 0; i < addBufferLength; i++)
		signalSpectrum[i].re += addBuffer[i];

	for (i = 0; i < bufferLength; i++)
	{
		outputBuffer[i] = (short)signalSpectrum[i].re;
	}

	for (i = 0; i < addBufferLength; i++)
		addBuffer[i] = signalSpectrum[N - addBufferLength + i].re;
}
