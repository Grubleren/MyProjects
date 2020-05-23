#ifndef _CPUTIME_
#define _CPUTIME_

#include "time.h"

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL _cdecl

#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT clock_t DLLCALL Clock();
	DLLEXPORT double DLLCALL CpuTime(clock_t end, clock_t start);
	
#ifdef __cplusplus
}
#endif
#endif