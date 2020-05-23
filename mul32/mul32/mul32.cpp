// mul32.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"


int _tmain(int argc, _TCHAR* argv[])
{
	int x = 1234567;
	int y = -1234567;

	int noBocks = 4000000 * 9 * 3;
	int length = 1000;

	int* prod = new int[length];

	printf("method 2\r\n");

	for (int j = 0; j < noBocks; j++)
	{
		for (int i = 0; i < length; i++)
		{
			prod[i] = (int)((x * (__int64)y) >> 32);
		}
	}

	printf("method 2\r\n");

	return 0;
}

