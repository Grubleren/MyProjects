#include "stdio.h"
#include "complex.h"
#include "fft.h"
#include "math.h"

void GenerateSignal(bool *mls, double *signal, long P)
{
	short * mlsOutput = new short[P];
	FILE *fp;

	fp = fopen("c:/My Projects/mlspulse/output20.raw","rb");
	fseek(fp, (P+P/2)*2, 0);
	fread(mlsOutput, 2, P, fp);
	fclose(fp);

	for(int i = 0; i < P; i++)
	{
		signal[i] = mlsOutput[i];
	}

	delete []mlsOutput;

}

void GenerateMls(bool *mls, long P, long N)
{
	short * mlsSignal = new short[P];
	FILE *fp;

	fp = fopen("C:/My Projects/mlspulse/mls.raw","rb");
	fread(mlsSignal, 2, P, fp);
	fclose(fp);

	for(int i = 0; i < P; i++)
	{
		if (mlsSignal[i] == 32767)
			mls[i] = false;
		else
			mls[i] = true;
	}

	delete []mlsSignal;
}

void FastHadamard(double *x, long P1, long N)
{
    long i, i1, j, k, k1, k2;
    double temp;

    k1 = P1;

    for (k = 0; k < N; k++)
    {
        k2 = k1 >> 1;
        for (j = 0; j < k2; j++)
        {
            for (i = j; i < P1; i = i + k1)
            {
                i1 = i + k2;
                temp = x[i] + x[i1];
                x[i1] = x[i] - x[i1];
                x[i] = temp;
            }
        }
        k1 = k1 >> 1;
    }
}

void PermuteSignal(double *sig, double *perm, long *tagS, long P)
{
    long i;
    double dc = 0;

    for (i = 0; i < P; i++)
        dc += sig[i];

    perm[0] = 0;
    for (i = 0; i < P; i++)         // Just a permutation of the measured signal
        perm[tagS[i]] = sig[i];
}

void PermuteResponse(double *perm, double *resp, long *tagL, long P)
{
    long i;
    const double fact = 1 / double(P + 1);

   
    for (i = 0; i < P; i++)         // Just a permutation of the impulse response
    {
        resp[i] = perm[tagL[i]] * fact;
    }
    resp[P] = 0;
}

void GeneratetagL(bool *mls, long *tagL, long P, long N)
{
    long i, j;
    long *colSum = new long[P];
    long *index = new long[N];

    for (i = 0; i < P; i++)         // Run through all the columns in the autocorr matrix 
    {
        colSum[i] = 0;
        for (j = 0; j < N; j++)     // Find colSum as the value of the first N elements regarded as a binary number
        {
            colSum[i] += mls[(P + i - j) % P] << (N - 1 - j);
        }

        for ( j = 0; j < N; j++)    // Figure out if colSum is a 2^j number and store the column as the j'th index	
        {
            if (colSum[i] == (1 << j))
                index[j] = i;
        }
    }

    for (i = 0; i < P; i++)         // For each row in the L matrix
    {
        tagL[i] = 0;
        for ( j = 0; j < N; j++)    // Find the tagL as the value of the rows in the L matrix regarded as a binary number
        {
            tagL[i] += mls[(P + index[j] - i) % P] * (1 << j);
        }
    }

    delete []colSum;
    delete []index;
}

void GeneratetagS(bool *mls, long *tagS, long P, long N)
{
    long i, j;

    for (i = 0; i < P; i++)         // For each column in the S matrix
    {
        tagS[i] = 0;
        for (j = 0; j < N; j++)     // Find the tagS as the value of the columns in the S matrix regarded as a binary number
        {
            tagS[i] += mls[(P + i - j) % P] * (1 << (N - 1 - j)); 
        }
    }
}

void main()
{
    const long N = 18;
    const long P = (1 << N) - 1;

    bool *mls = new bool[P];
    long *tagL = new long[P];
    long *tagS = new long[P];

    double *signal = new double[P+1];

    double *perm = new double[P + 1];

    double *resp = new double[P + 1];

    GenerateMls(mls, P, N);                     // Generate the Maximum length sequence
    GeneratetagL(mls, tagL, P, N);              // Generate tagL for the L matrix
    GeneratetagS(mls, tagS, P, N);              // Generate tagS for the S matrix

    GenerateSignal(mls, signal, P);             // Do a simulated measurement and get the signal

    PermuteSignal(signal, perm, tagS, P);       // Permute the signal according to tagS
    FastHadamard(perm, P + 1, N);               // Do a Hadamard transform in place
    PermuteResponse(perm, resp, tagL, P);       // Permute the impulseresponse according to tagL

	complex * time = new complex[P+1];
	complex * spectrum = new complex[P+1];
	double * autoSpectrum = new double[P+1];

	int i;

	int P1 = 1<<10;

	for (i = 0; i < P1;i++)
	{
		time[i].real = resp[i + P/2 - P1/2];
		time[i].imag = 0;
	}

	//hanning(time, P1);

	fft(time, spectrum, P1);

	for (i = 0; i < P1;i++)
	{
		autoSpectrum[i] = 10 * log10(pow(spectrum[i].real, 2) + pow(spectrum[i].imag, 2));
	}

	double mean = 0;
	double meanSq = 0;
	int no = 200;

	for (i = 10; i < 10+no;i++)
	{
		mean += autoSpectrum[i];
		meanSq += pow(autoSpectrum[i], 2);
	}

	double sigma = sqrt((no*meanSq - pow(mean, 2)))/no;

	double * response = new double[500];
	for (i = 0; i < 500;i++)
	{
		response[i] = resp[i + P/2 - 100];
	}

	FILE *fp;

	fp = fopen("c:/My Projects/mlspulse/response.txt","w");
	for (i = 0; i < 511;i++)
		fprintf(fp, "%f\n", autoSpectrum[i]);
	fclose(fp);


    delete []mls;
    delete []tagL;
    delete []tagS;
    delete []signal;
    delete []perm;
    delete []resp;
}