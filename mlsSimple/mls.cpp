#include "math.h"
#include "stdio.h"
#include "cmplx.h"
#include "fft.h"
#include "stdlib.h"

double random()
{
	double rd;
	rd = rand();

	return rd > 1024*16 ? 1 : -1;
}

void GenerateMls(complex *buf, long size)
{
	for (long i = 0; i < size; i++)
	{
		buf[i].real = random();
		buf[i].imag = 0;
	}
}

/*
void GenerateMls(complex *buf, long size)
{
	long M = (long)floor(log(size)/log(2) + 0.5);
	long offset = 1;

	buf[0].real = 1;
	buf[0].imag = 0;
	for (long i = 0; i < M; i++)
	{
		for (long j = 0; j < offset; j++)
		{
			buf[j + offset].real = -buf[j].real; 
			buf[j + offset].imag = buf[j].imag; 
		}
		offset *= 2;
	}
	
}
*/

void main()
{
	long N = 1024;
	complex *buf = new complex[N];

	GenerateMls(buf, N);
	fft(buf, N);
	for (long i = 0; i < N; i++)
	{
		buf[i].real = (pow(buf[i].real, 2) + pow(buf[i].imag, 2)) / N;
		buf[i].imag = 0;
	}

	fft(buf, N);
	FILE *fp = fopen("data", "w");
	for (i = 0; i < 256; i++)
		fprintf(fp, "%f\n", buf[i]);

}