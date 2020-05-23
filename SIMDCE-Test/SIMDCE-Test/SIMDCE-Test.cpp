#include "stdlib.h"
#include "SIMDCE-Test.h"

void vecmulClassic(int length, int* x, int* y, int* z)
{
	while (length > 0)
	{
		*z++ = ((long long)*x++ * *y++) >> 32;
		length--;
	}
}

