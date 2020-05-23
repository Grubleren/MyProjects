#include "stdio.h"
#include "math.h"

void GenerateMls(bool *mls, long L)
{
	const long maxNoTaps = 18;

	const bool tapsTab[16][18] =   {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 1,
									0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0,
									0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 1, 1, 0, 0,
									0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0,
									0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0,
									0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 1, 1, 0, 0, 0, 0, 0,
									0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 1, 1, 0, 0, 0, 0, 0, 0,
									0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 0, 1, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0};
	bool taps[maxNoTaps];

	long i, j;
	long M = (long)floor(log(L + 1) / log(2) + 0.5);
	bool *delayLine = new bool[maxNoTaps];
	long sum;

	for (i = 0; i < M; i++)
	{
		taps[i] = tapsTab[maxNoTaps - M][i];
		delayLine[i] = 1; 
	}

	for (i = 0; i < L; i++)
	{
		sum = 0;
		for (j = 0; j < M; j++)
		{
			sum += taps[j] * delayLine[j];
		}
		sum &= 1;

		mls[i] = delayLine[M - 1];

		for (j = M - 2; j >= 0; j--)
		{
			delayLine[j + 1] = delayLine[j];
		}
		delayLine[0] = *(bool*)&sum; 
	}

	delete []delayLine;
}
void main()
{

	const int N = 15;
	const int P = pow(2,N) - 1;
	bool *mls = new bool[P];
	short *mlsShort = new short[P];

	GenerateMls(mls, P);
	for (int i = 0; i < P; i++)
	{
		mlsShort[i] = 20000 * (mls[i] - 0.5);
	}

	FILE *fp;
	fp = fopen("15.raw", "wb");
	fwrite(mlsShort, 2, P, fp);
	fwrite(mlsShort, 2, P, fp);
	fclose(fp);

}