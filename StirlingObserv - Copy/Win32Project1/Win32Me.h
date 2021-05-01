#ifndef WIN32__
#define WIN32__


#include "Header.h"


#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT1 bool DLLCALL1 InitWin(int nChannels, int bufLen, int* fs);

#ifdef __cplusplus
}
#endif
#endif