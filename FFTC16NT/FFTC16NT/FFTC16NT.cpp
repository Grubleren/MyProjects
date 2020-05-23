
// 16 bit integer FFT
// by Jens Hee
// 18. maj 2014

#include "stdafx.h"
#include "math.h"

typedef struct Complex
{
	short re;
	short im;
} Complex;

void TwidleFactors(int N, Complex* W)
{
	const double pi = 4.0 * atan(1.0);

	for (int i = 0; i < N / 2; i++)
	{
		W[i].re = (short)floor(32767 * cos(2 * pi / N * i) + 0.5);
		W[i].im = -(short)floor(32767 * sin(2 * pi / N * i) + 0.5);
	}
}

inline unsigned int BitReverse (int M, unsigned int num)
{
	unsigned int result = 0;

	for (int i = 0; i < M; i++) 
	{
		result = (result << 1) + (num & 1);
		num = num >> 1;
	}
	return result;
}

void FFT(int M, int N, Complex* X, Complex* Y, Complex* W, short* blockExponent)
{

	Complex T;
	Complex w;
	int l1;
	int l2 = 1;

	int phi = 0;
	int dphi =  N >> 1;

	unsigned short mre;
	unsigned short mim;

	for (int i = 0; i < N; i++)
		Y[BitReverse(M, i)] = X[i];

	*blockExponent = 0;

	bool scaling = false;

	for (int i = 0; i < N; i++)
	{
		mre = Y[i].re & 0xc000;
		mim = Y[i].im & 0xc000;
		if ((mre != 0x0000 && mre != 0xc000) || (mim != 0x0000 && mim != 0xc000))
		{
			scaling = true;
			break;
		}
	}

	for (int l = 0; l < M; l++)
	{
		if (scaling)
		{
			(*blockExponent)++;
			int shift = 1;
			if (l > 1)
			{
				(*blockExponent)++;
				shift = 2;
			}

			for (int i = 0; i < N; i++)
			{
				Y[i].re >>= shift;
				Y[i].im >>= shift;
			}
			scaling = false;
		}


		l2 <<= 1;
		l1 = l2 >> 1;
		phi = 0;
		for (int j = 0; j < l1; j++)
		{
			w = W[phi];
			for (int i = j; i < N; i += l2)
			{
				int i1 = i + l1;

				T.re = (short)((Y[i1].re * w.re - Y[i1].im * w.im) >> 15);
				T.im = (short)((Y[i1].re * w.im + Y[i1].im * w.re) >> 15);

				Y[i1].re = Y[i].re - T.re;
				Y[i1].im = Y[i].im - T.im;
				Y[i].re += T.re;
				Y[i].im += T.im;

				if (!scaling)
				{
				if ( l == 0)
				{
					mre = Y[i1].re & 0xc000;
					mim = Y[i1].im & 0xc000;
					if ((mre != 0x0000 && mre != 0xc000) || (mim != 0x0000 && mim != 0xc000))
						scaling = true;

					mre = Y[i].re & 0xc000;
					mim = Y[i].im & 0xc000;
					if ((mre != 0x0000 && mre != 0xc000) || (mim != 0x0000 && mim != 0xc000))
						scaling = true;
				}
				else
				{
					mre = Y[i1].re & 0xe000;
					mim = Y[i1].im & 0xe000;
					if ((mre != 0x0000 && mre != 0xe000) || (mim != 0x0000 && mim != 0xe000))
						scaling = true;

					mre = Y[i].re & 0xe000;
					mim = Y[i].im & 0xe000;
					if ((mre != 0x0000 && mre != 0xe000) || (mim != 0x0000 && mim != 0xe000))
						scaling = true;
				}
				}
			}
			phi += dphi;
		}
		dphi >>= 1;
	}
}

int _tmain(int argc, _TCHAR* argv[])
{
	const double pi = 4.0 * atan(1.0);

	int M = 10;
	int N = (int)pow(2.0, M);

	Complex* X = new Complex[2 * N];
	Complex* Y = new Complex[2 * N];
	short blockExponent;
	Complex* W = new Complex[N];

	TwidleFactors(N, W);
	int re;
	int im;
	int freq = 31;


	for (int i = 0; i < N; i++)
	{
		X[i].re = (short)floor((16383) * cos(freq*2 * pi / N * i) + 0.5);
		X[i].im = 0;
	}

	for (int k = 0; k < 1; k++)
		FFT(M, N, X, Y, W, &blockExponent);

	re = Y[freq].re * (1 << blockExponent) / N;
	im = Y[freq].im * (1 << blockExponent) / N;

	delete[] X;
	delete[] Y;
	delete[] W;

	return 0;
}

