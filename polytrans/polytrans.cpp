#include "stdio.h"
#include "math.h"

const NMax = 65536;
const SomeMore = 300;
const PolyTempMax = 256;

#define NUMBERTYPE long

NUMBERTYPE * Global = new NUMBERTYPE[4*NMax + SomeMore];

long CountAdd;
long CountMul;

// Standard circular convolution
void CircConv(long N, NUMBERTYPE *X, NUMBERTYPE *H, NUMBERTYPE *Y)
{
	long i, j;

	for (i = 0; i < N ;i++)
		Y[i] = 0;
	for (i = 0; i < N ;i++)
		for (j = 0; j < N ;j++)
			if (i + j < N)
				Y[i + j] += X[j] * H[i];
			else
				Y[i + j - N] += X[j] * H[i];
}

void WriteResult(long N, NUMBERTYPE *X)
{
	long i;

	for (i = 0; i < N; i++)
	{
		printf("%8d", X[i]);
		if ((i % 10) == 9)
			printf("\n");
	}
	printf("\n");
}

void ModuloPlusMinus(long N, long X)
{
	long i;
	NUMBERTYPE Temp;

	for (i = 0; i < N; i++)
	{
		Temp = Global[X + i];
		Global[X + i] = Temp - Global[X + i + N];
		Global[X + i + N] = Temp + Global[X + i + N];

		CountAdd += 2;
	}
}

void MulAddDiv(long N, long X1, long X2)
{
	long i;
	NUMBERTYPE Temp;

	for (i = 0; i < N; i++)
	{
		Temp = Global[X1 + i];
		Global[X1 + i] = (Temp + Global[X2 + i]) / 2;
		Global[X1 + i + N] = (-Temp + Global[X2 + i]) / 2;

		CountAdd += 2;
	}
}

void PermutePolySub(long N, long K, long X, NUMBERTYPE * Y, long Z)
{
	long i;
	long adr;
	long ex;

	for (i = 0; i < N; i++)
	{
		adr = (i + K + 2 * N * N) % N;
		ex = ((i + K + 2 * N * N) / N) % 2;
		if (ex == 0)
		{
			Global[Z + adr] = Global[X + i] - Y[i];

			CountAdd ++;
		}
		else
		{
			Global[Z + adr] = -Global[X + i] + Y[i];

			CountAdd ++;
		}
	}
}

void PolyAdd(long N, long X, NUMBERTYPE * Y, long Z)
{
	long i;

	for (i = 0; i < N; i++)
	{
		Global[Z + i] = Global[X + i] + Y[i];

		CountAdd ++;
	}
}

void PolySubPermute(long N, long K, long X, NUMBERTYPE * Y, long Z)
{
	long i;
	long adr;
	long ex;

	for (i = 0; i < N; i++)
	{
		adr = (i + K + 2 * N * N) % N;
		ex = ((i + K + 2 * N * N) / N) % 2;
		if (ex == 0)
		{
			Global[Z + adr] = Global[X + adr] - Y[i];

			CountAdd ++;
		}
		else
		{
			Global[Z + adr] = Global[X + adr] + Y[i];

			CountAdd ++;
		}
	}
}

void PolyAddPermute(long N, long K, long X, NUMBERTYPE * Y, long Z)
{
	long i;
	long adr;
	long ex;

	for (i = 0; i < N; i++)
	{
		adr = (i + K + 2 * N * N) % N;
		ex = ((i + K + 2 * N * N) / N) % 2;
		if (ex == 0)
		{
			Global[Z + adr] = Global[X + adr] + Y[i];

			CountAdd ++;
		}
		else
		{
			Global[Z + adr] = Global[X + adr] - Y[i];

			CountAdd ++;
		}
	}
}

void PolyTransNB(long N, long L2, long K, long X)
{
	long i;
	long M;
	long m1;
	long P;
	long p1;
	long Q;
	long q1;
	long adr;
	NUMBERTYPE *Temp = new NUMBERTYPE[PolyTempMax];;

	M = (long)floor(0.5 + log(N) / log(2));
	P = 1;
	Q = N / 2;
	for (m1 = 0; m1 < M; m1++)
	{
		for (p1 = 0; p1 < P; p1++)
			for (q1 = 0; q1 < Q; q1++)
			{
				adr = q1 + 2 * p1 * Q;
				for (i = 0; i < L2; i++)
					Temp[i] = Global[X + L2 * (adr +Q) + i];
				PermutePolySub(L2, P * q1 * K, X + L2 * adr, Temp, X + L2 * (adr + Q));
				PolyAdd(L2, X + L2 * adr, Temp, X + L2 * adr);
			}
		P *= 2;
		Q /= 2;
	}
	delete []Temp;
}

void PolyTransBN(long N, long L2, long K, long X)
{
	long i;
	long M;
	long m1;
	long P;
	long p1;
	long Q;
	long q1;
	long adr;
	NUMBERTYPE *Temp = new NUMBERTYPE[PolyTempMax];;

	M = (long)floor(0.5 + log(N) / log(2));
	P = N / 2;
	Q = 1;
	for (m1 = 0; m1 < M; m1++)
	{
		for (p1 = 0; p1 < P; p1++)
			for (q1 = 0; q1 < Q; q1++)
			{
				adr = q1 + 2 * p1 * Q;
				for (i = 0; i < L2; i++)
					Temp[i] = Global[X + L2 * (adr + Q) + i];
				PolySubPermute(L2, P * q1 * K, X + L2 * adr, Temp, X + L2 * (adr + Q));
				PolyAddPermute(L2, P * q1 * K, X + L2 * adr, Temp, X + L2 * adr);
			}
		P /= 2;
		Q *= 2;
	}
	delete []Temp;
}

void NegaConvolution(long N, long X, long H, long Y)
{
	long i, k;
	long N2, N3, N4;
	long L1, L2;
	NUMBERTYPE Tp0, Tp1, Tp2;

	if (N == 2)
	{
		Tp0 = (Global[X] + Global[X + 1]) * Global[H];
		Tp1 = (Global[H] + Global[H + 1]) * Global[X + 1];
		Tp2 = (Global[H] - Global[H + 1]) * Global[X];

		CountAdd +=3;
		CountMul +=3;

		Global[X] = Tp0 - Tp1;
		Global[X+1] = Tp0 - Tp2;

		CountAdd +=2;
	}
	else
	{
		N2 = 2 * N;
		N3 = 3 * N;
		N4 = 4 * N;

		L2 = (long)floor(0.5 + sqrt(N));
		if (L2 * L2 != N)
			L2 = (long)floor(0.5 + sqrt(N2));
		L1 = N / L2;

		for (k = 0; k < L1; k++)
			for (i = 0; i < L2; i++)
			{
				Global[Y + L2 * k + i] = Global[X + L1 * i + k];
				Global[Y + N2 + L2 * k + i] = Global[H + L1 * i + k];
				Global[Y + N + L2 * k + i] = 0;
				Global[Y + N3 + L2 * k + i] = 0;
			}

		PolyTransNB(2 * L1, L2, L2 / L1, Y);
		PolyTransNB(2 * L1, L2, L2 / L1, Y + N2);

		for (k = 0; k < 2 * L1; k++)
			NegaConvolution(L2, Y + L2 * k, Y + N2 + L2 * k, Y + N4);

		PolyTransBN(2 * L1, L2, -(L2 / L1), Y);

		for (k = 0; k < L1; k++)
		{
			for (i = 1; i < L2; i++)
			{
				Global[X + L1 * i + k] = (Global[Y + L2 * k + i] + Global[Y + N + L2 * k + (i - 1)]) / (2 * L1);

				CountAdd++;
			}

			Global[X + k] = (Global[Y + L2 * k] - Global[Y + N + L2 * k + L2 - 1]) / (2 * L1);

			CountAdd++;
		}


	
	}

}

void CircConvolution(long N, long X, long H)
{
	long M;
	long N2;
	long X1, X2;
	NUMBERTYPE Tp0, Tp1, Tp2;

	N2 = 2 * N;
	M = N / 2;
	do
	{
		ModuloPlusMinus(M, X);
		ModuloPlusMinus(M, H);
		NegaConvolution(M, X, H, N2);
		X += M;
		H += M;
		M /= 2;
	} while (M != 1);

	Tp0 = (Global[X] + Global[X + 1]) * Global[H];
	Tp2 = (Global[H] - Global[H + 1]);
	Tp1 = Tp2 * Global[X + 1];
	Tp2 = Tp2 * Global[X];
	
	CountAdd +=2;
	CountMul +=3;

	Global[X] = Tp0 - Tp1;
	Global[X+1] = Tp0 - Tp2;

	CountAdd +=2;

	M = 2;
	X1 = X - M;
	X2 = X;
	do
	{
		MulAddDiv(M, X1, X2);
		X2 -= M;
		M *= 2;
		X1 -= M;
	} while (M != N);
	
}

void main()
{
	NUMBERTYPE * sequenceOne = new NUMBERTYPE[NMax];
	NUMBERTYPE * sequenceTwo = new NUMBERTYPE[NMax];
	NUMBERTYPE * resultFast = new NUMBERTYPE[NMax];
	NUMBERTYPE * resultSlow = new NUMBERTYPE[NMax];

	long N;
	long X,H;
	long i;

	do
	{
	printf("Length of sequence = \n");  // N must be >= 4 and power of 2
	scanf("%d", &N);

	X = 0;
	H = N;

	for (i = 0; i < N; i++)
	{
		sequenceOne[i] = i;			// just an example
		sequenceTwo[i] = i + 10;	// just an example
	}

	for (i = 0; i < N; i++)
	{
		Global[X + i] = sequenceOne[i];     // First part of Global must contain 1. sequence
		Global[H + i] = sequenceTwo[i];     // Second part of Global must contain 2. sequence
	}

	CountAdd = 0;
	CountMul = 0;

	// Fast convolution
	CircConvolution(N, X, H);
	WriteResult(N, Global);					// First part of Global contains the convolution
	printf("\n");

	// Standard convolution just for comparison
	CircConv(N, sequenceOne, sequenceTwo, resultSlow);
	WriteResult(N, resultSlow);

	printf("Additions: %d \n", CountAdd);
	printf("Multiplications: %d \n", CountMul);

	}while (true);

}