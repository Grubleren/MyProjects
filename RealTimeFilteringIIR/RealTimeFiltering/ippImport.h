#ifndef _IPPIMPORT_
#define _IPPIMPORT_

#include "windows.h"

HMODULE hIpps;
FARPROC fpippsFFTFree_C_64fc;
FARPROC fpippsFFTInitAlloc_C_64fc;
FARPROC fpippsFFTFwd_CToC_64fc_I;
FARPROC fpippsFFTInv_CToC_64fc_I;

#endif  // _IPPIMPORT_
