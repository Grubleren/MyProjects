// SIMS-test.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "stdlib.h"

void vecmulClassic(int length,int* x, int* y, int* z)
{
	for (int i = 0; i < length; i++)
		z[i] = ((long long)x[i] * y[i]) >> 32;
}

int _tmain(int argc, _TCHAR* argv[])
{
	int length = 10000;

	int* x = (int*)malloc(4 * length); 
	int* y = (int*)malloc(4 * length); 
	int* z = (int*)malloc(4 * length); 
	
	for (int i = 0; i < 100; i++)
		vecmulClassic(length, x, y, z);

	return 0;
}

