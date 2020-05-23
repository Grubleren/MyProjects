// mul32by32to32.cpp : Defines the entry point for the DLL application.
//

#include "stdafx.h"
extern "C"
{
   __declspec(dllexport) int mul32by32to32(short* x0, short* y0);
}

int mul32(int* x0, int* y0){

	__int64 p = ((__int64)*x0 * *y0);
	return *((int*)&p + 1);
}

int mul32by32to32(short* x0, short* y0){
	short* x1 = x0 + 1;
	short* y1 = y0 + 1;

	int p1 = *x0 * *y1;
	int p2 = *x1 * *y0;

	return *x1 * *y1 + *((short*)&p1 + 1) + *((short*)&p2 + 1);
}

int _tmain(int argc, _TCHAR* argv[])
{
	int x = 123456789;
	int y = 123456789;
	int z = mul32by32to32((short*)&x, (short*)&y);
	int zreal = mul32(&x, &y);
	return 0;
}

