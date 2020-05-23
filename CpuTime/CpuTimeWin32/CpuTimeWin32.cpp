
#include "stdafx.h"
#include "CpuTimeWin32.h"

DLLEXPORT clock_t DLLCALL Clock()
{
	return clock();
}

DLLEXPORT double DLLCALL CpuTime(clock_t end, clock_t start)
{
	return ((double)(end - start)) / CLOCKS_PER_SEC;
}

