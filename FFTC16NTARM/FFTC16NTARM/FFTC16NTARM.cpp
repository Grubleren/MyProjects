
#include "stdafx.h"
#include <math.h>

struct Complex
{
    short Re;
    short Im;
};

static unsigned BitReverse (int M, unsigned num)
{
    unsigned result = 0;

    for (int i = 0; i < M; i++) 
    {
        result = (result << 1) + (num & 1);
        num = num >> 1;
    }
    return result;
}

static void FFT (int M, int N, Complex *Data, Complex *Spectrum, Complex *W, short* blockExponent)
{
    Complex m, fp, fq, Wnum;
    int p, q, Pof2, KStep, JLimit;

	for (int i = 0; i < N; i++)
        Spectrum[BitReverse(M, i)] = Data[i];

    Pof2 = M;
    KStep = 1;
	*blockExponent = 0;
    for (int L = 1; L <= M; ++L) 
    {
		bool found = false;
		for (int i = 0; i < N; i++)
		{
			Complex maskedSpectrum;
			maskedSpectrum.Re = Spectrum[i].Re & 0xc000;
			maskedSpectrum.Im = Spectrum[i].Im & 0xc000;

			if (maskedSpectrum.Re == 0x8000 || maskedSpectrum.Re == 0x4000 || maskedSpectrum.Im == 0x8000 || maskedSpectrum.Im == 0x4000)
			{
				(*blockExponent)++;
				found = true;
				break;
			}
		}

		if (found)
		{
			for (int i = 0; i < N; i++)
			{
				Spectrum[i].Re >>= 1;
				Spectrum[i].Im >>= 1;
			}
		}

        JLimit = KStep-1;
        KStep <<= 1;
        --Pof2;
        for (int J = 0; J <= JLimit; J++) 
        {
            Wnum = W[(J << Pof2) & (N-1)];
            for (int K = 0; K <= N-KStep; K += KStep) 
            {
                p = J+K;
                q = p + JLimit + 1;
                fq = Spectrum[q];
                fp = Spectrum[p];
                m.Re = (short)((fq.Re * Wnum.Re - fq.Im * Wnum.Im) >> 14);
                m.Im = (short)((fq.Re * Wnum.Im + fq.Im * Wnum.Re) >> 14);
                Spectrum[q].Re = fp.Re - m.Re;
                Spectrum[q].Im = fp.Im - m.Im;
                Spectrum[p].Re = fp.Re + m.Re;
                Spectrum[p].Im = fp.Im + m.Im;
            }
        }
    }
}

int _tmain(int argc, char **argv) 
{
	const double pi = 4.0 * atan(1.0);

	int M = 19;
	int N = (int)pow(2.0, M);
	short blockExponent;

	Complex* Data = new Complex[N]; 

	Complex* Spectrum = new Complex[N];

	Complex* W = new Complex[N]; 

	for (int i = 0; i < N; i++)
	{
		W[i].Re = (short)(16384 * cos(2 * pi / N * i));
		W[i].Im = (short)(16384 * -sin(2 * pi / N * i));
	}

	for (int i = 0; i < N; i++)
	{
		Data[i].Re = (short)(32000 * cos(2 * pi / N * i));
		Data[i].Im = 0;
	}

	FFT(M, N, Data, Spectrum, W, &blockExponent);

	delete[] Data;
	delete[] Spectrum;
	delete[] W;
}